using PalladiumMenu.modules;
using PalladiumMenu.network;
using InnerNet;
using System.Collections.Generic;
using UnityEngine;

namespace PalladiumMenu.routines
{
	// Spawns networked copies of the local player. The clones are real PlayerControl net objects owned by the host,
	// so every client in the lobby receives and renders them. They use the local player's PlayerId, which means
	// clients resolve their NetworkedPlayerInfo to ours and show our name, color and cosmetics.
	//
	// Clones are cleared automatically when the game starts, ends, or when we disconnect.
	public class PlayerClonesRoutine : Routine
	{
		public const int MaxClones = 50;
		public const int MaxTextClones = 300;

		private const string DISPLAY_NAME = "Self Clones";
		// Spawning too fast can trip anticheat ratelimits or flood clients with spawn messages
		private const float SPAWN_DELAY = 0.14f;
		private const float CLONE_SPACING = 0.85f;
		private const float TEXT_TOP_OFFSET = -0.95f;
		private const float TEXT_BLOCK_CENTER_OFFSET = -0.65f;
		// Vanilla lobbies only allow around 12 packed game data messages per packet. Going over that limit
		// disconnects us, so despawns are sent in small chunks instead of all at once.
		private const int MAX_DESPAWNS_PER_CHUNK = 8;

		// Persisted in the Palladium Menu config
		public int SpawnCount { get; set; } = 10;

		private readonly List<PlayerControl> clones = new List<PlayerControl>();
		private readonly Queue<Vector2> pendingPositions = new Queue<Vector2>();
		private bool removingClones = false;
		private float nextActionTime = 0f;

		public PlayerClonesRoutine() : base("SelfClones") { }

		public int GetCloneCount()
		{
			return clones.Count;
		}

		public int GetPendingCount()
		{
			return pendingPositions.Count;
		}

		public bool IsRemovingClones()
		{
			return removingClones && clones.Count > 0;
		}

		public override void Run()
		{
			AmongUsClient client = AmongUsClient.Instance;

			// Old clones are removed gradually before a new batch starts spawning
			if(removingClones && clones.Count > 0)
			{
				if(Time.unscaledTime < nextActionTime) return;
				nextActionTime = Time.unscaledTime + SPAWN_DELAY;

				DespawnCloneChunk();

				if(clones.Count == 0)
				{
					removingClones = false;
					if(pendingPositions.Count == 0)
					{
						Enabled = false;
					}
				}
				return;
			}

			if(pendingPositions.Count == 0) return;

			if(client == null || !client.AmHost || PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null)
			{
				Enabled = false; // OnDisable cleans up synchronously
				return;
			}

			if(Time.unscaledTime < nextActionTime) return;
			nextActionTime = Time.unscaledTime + SPAWN_DELAY;

			Vector2 position = pendingPositions.Dequeue();
			SpawnClone(position);

			if(pendingPositions.Count == 0)
			{
				int count = clones.Count;
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, $"Spawned {count} clone{(count == 1 ? "" : "s")}.", 5);
			}
		}

		private bool CanSpawnClones()
		{
			AmongUsClient client = AmongUsClient.Instance;
			if(PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null)
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "You must be inside of a lobby or game in order for this feature to work.", 10);
				return false;
			}

			if(client == null || (client.GameState != InnerNetClient.GameStates.Joined && client.GameState != InnerNetClient.GameStates.Started))
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "Clones can only be spawned in a lobby or during a game.", 10);
				return false;
			}

			if(!client.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "You must be the host of the lobby in order to spawn clones.", 10);
				return false;
			}

			if(client.PlayerPrefab == null)
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "The player prefab is not available right now.", 10);
				return false;
			}

			return true;
		}

		public void SpawnClones(int count)
		{
			if(!CanSpawnClones()) return;

			count = Mathf.Clamp(count, 1, MaxClones);
			Vector2 origin = new Vector2(PlayerControl.LocalPlayer.transform.position.x, PlayerControl.LocalPlayer.transform.position.y);
			QueueSpawnPositions(BuildGridPositions(origin, count), $"Queued {count} clone{(count == 1 ? "" : "s")}.");
		}

		public void SpawnText(string text)
		{
			if(!CanSpawnClones()) return;

			string normalizedText = CloneTextFont.NormalizeText(text);
			if(string.IsNullOrEmpty(normalizedText))
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "Enter some supported text to spawn from clones.", 10);
				return;
			}

			if(!CloneTextFont.TryBuildLayout(normalizedText, out List<Vector2> cells, out int lineCount, out _, out float blockHeight))
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "The text is too long. Use fewer words or a shorter message.", 10);
				return;
			}

			if(cells.Count == 0)
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, "The text contains no characters that can be drawn.", 10);
				return;
			}

			if(cells.Count > MaxTextClones)
			{
				PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, $"That text needs {cells.Count} clones, but the limit is {MaxTextClones}. Use a shorter message.", 10);
				return;
			}

			// Single-line text is placed below the player like before. Multi-line text is centered vertically
			// around a point slightly below the player so wrapped lines stay on screen.
			float originY = PlayerControl.LocalPlayer.transform.position.y
				+ (lineCount == 1 ? TEXT_TOP_OFFSET : TEXT_BLOCK_CENTER_OFFSET + blockHeight * 0.5f);
			Vector2 origin = new Vector2(PlayerControl.LocalPlayer.transform.position.x, originY);

			Vector2[] positions = new Vector2[cells.Count];
			for(int i = 0; i < cells.Count; i++)
			{
				positions[i] = origin + cells[i];
			}

			string lineSuffix = lineCount > 1 ? $" in {lineCount} lines" : "";
			QueueSpawnPositions(positions, $"Queued {cells.Count} clone{(cells.Count == 1 ? "" : "s")} for text{lineSuffix}.");
		}

		private void QueueSpawnPositions(Vector2[] positions, string notification)
		{
			// Replace any existing clone army. If there are old clones, they are despawned over the next few
			// ticks by Run() before the new batch starts spawning, so we never flood the server with despawns.
			pendingPositions.Clear();
			foreach(Vector2 position in positions)
			{
				pendingPositions.Enqueue(position);
			}

			if(clones.Count > 0) removingClones = true;

			nextActionTime = 0f;
			if(!Enabled) Enabled = true;

			PalladiumMenuPlugin.notifications.Send(DISPLAY_NAME, notification, 5);
		}

		public void ClearClones()
		{
			pendingPositions.Clear();

			if(clones.Count > 0)
			{
				removingClones = true;
				nextActionTime = 0f;
				if(!Enabled) Enabled = true;
			}
			else
			{
				removingClones = false;
				if(Enabled) Enabled = false;
			}
		}

		private bool SpawnClone(Vector2 position)
		{
			AmongUsClient client = AmongUsClient.Instance;
			PlayerControl source = PlayerControl.LocalPlayer;
			if(client == null || source == null || client.PlayerPrefab == null) return false;

			PlayerControl prefab = client.PlayerPrefab;
			Vector3 spawnPosition = new Vector3(position.x, position.y, source.transform.position.z);

			// Instantiate the prefab while it is inactive so Awake/Start don't run before we mark the clone as a
			// non-player. Otherwise the clone would be added to PlayerControl.AllPlayerControls and treated like
			// a real player by the game.
			bool prefabWasActive = prefab.gameObject.activeSelf;
			prefab.gameObject.SetActive(false);

			PlayerControl clone;
			try
			{
				clone = Object.Instantiate<PlayerControl>(prefab);
				clone.PlayerId = source.PlayerId;
				clone.isNew = false;
				// The first bool written by PlayerControl.Serialize is !hasBeenSerialized, which receiving
				// clients read as isNew. If it is false, remote clones run PlayerPhysics.CoSpawnPlayer in the
				// lobby, which walks them to a lobby spawn slot and ruins the formation. Marking the clone as
				// already serialized makes remote clients read isNew=false too.
				clone.hasBeenSerialized = true;
				clone.notRealPlayer = true;
				clone.DespawnOnDestroy = false;
				clone.transform.position = spawnPosition;
				clone.gameObject.SetActive(true);
			}
			finally
			{
				prefab.gameObject.SetActive(prefabWasActive);
			}

			if(clone == null) return false;

			// Make sure the serialized initial position for CustomNetworkTransform is the formation position
			if(clone.NetTransform != null && clone.NetTransform.body != null)
			{
				clone.NetTransform.body.position = position;
				clone.NetTransform.body.velocity = Vector2.zero;
			}
			clone.transform.position = spawnPosition;

			// Owning the clones through the host and using SpawnFlags.None skips the "Double spawn character"
			// check on receiving clients (which is only run for SpawnFlags.IsClientCharacter) and keeps our real
			// character registered in ClientData.
			BatchedMessage batch = new BatchedMessage();
			batch.QueueSpawn(clone, (int)OwnerIds.Host, SpawnFlags.None);
			batch.FinishBatch();

			clone.transform.position = spawnPosition;
			FreezeClone(clone);
			clones.Add(clone);
			return true;
		}

		private static void FreezeClone(PlayerControl clone)
		{
			// Freezing the clone keeps it in place locally. Remote clients still have their PlayerPhysics and
			// CustomNetworkTransform enabled, so the clone remains visible and renders normally.
			if(clone.Collider != null) clone.Collider.enabled = false;
			if(clone.MyPhysics != null) clone.MyPhysics.enabled = false;
			if(clone.NetTransform != null) clone.NetTransform.enabled = false;
		}

		private static Vector2[] BuildGridPositions(Vector2 origin, int count)
		{
			int columns = Mathf.CeilToInt(Mathf.Sqrt(count));
			Vector2[] positions = new Vector2[count];

			for(int i = 0; i < count; i++)
			{
				int row = i / columns;
				int column = i % columns;

				// Center the grid horizontally and place the rows below the player, like a clone army
				float x = (column - (columns - 1) * 0.5f) * CLONE_SPACING;
				float y = -0.95f - row * CLONE_SPACING;

				positions[i] = origin + new Vector2(x, y);
			}

			return positions;
		}

		private static int GetDespawnChunkSize(AmongUsClient client)
		{
			int packingLimit = client != null ? client.GetMaxMessagePackingLimit() : 12;
			// Leave a small margin below the packed message limit
			return Mathf.Max(1, Mathf.Min(MAX_DESPAWNS_PER_CHUNK, packingLimit - 2));
		}

		private void DespawnCloneChunk()
		{
			if(clones.Count == 0) return;

			AmongUsClient client = AmongUsClient.Instance;
			bool canSendDespawn = client != null && client.AmConnected && PlayerControl.LocalPlayer != null
				&& client.GameState != InnerNetClient.GameStates.NotJoined;

			int count = Mathf.Min(GetDespawnChunkSize(client), clones.Count);

			if(!canSendDespawn)
			{
				// We cannot tell other clients about the despawn, so just remove the clones locally
				for(int i = 0; i < count && clones.Count > 0; i++)
				{
					PlayerControl clone = clones[clones.Count - 1];
					clones.RemoveAt(clones.Count - 1);
					if(clone != null) Object.Destroy(clone.gameObject);
				}
				return;
			}

			try
			{
				BatchedMessage batch = new BatchedMessage();
				for(int i = 0; i < count && clones.Count > 0; i++)
				{
					PlayerControl clone = clones[clones.Count - 1];
					clones.RemoveAt(clones.Count - 1);
					if(clone == null) continue;

					// The vanilla anticheat flags despawns of PlayerControl net objects, so despawn
					// PlayerPhysics instead. All three net objects are on the same GameObject, so
					// despawning one removes the whole clone on every client.
					if(clone.MyPhysics != null)
					{
						batch.QueueDespawn(clone.MyPhysics);

						// QueueDespawn only removes PlayerPhysics from the local net object collection,
						// so unregister the other net objects sharing this GameObject as well.
						client.RemoveNetObject(clone);
						if(clone.NetTransform != null) client.RemoveNetObject(clone.NetTransform);
					}
					else
					{
						Object.Destroy(clone.gameObject);
					}
				}
				batch.FinishBatch();
			}
			catch(System.Exception e)
			{
				PalladiumMenuPlugin.Log.LogWarning($"Failed to despawn clone chunk cleanly: {e}");
			}
		}

		private void ClearAllClonesImmediate()
		{
			pendingPositions.Clear();
			removingClones = false;
			if(clones.Count == 0) return;

			AmongUsClient client = AmongUsClient.Instance;
			bool canSendDespawn = client != null && client.AmConnected && PlayerControl.LocalPlayer != null
				&& client.GameState != InnerNetClient.GameStates.NotJoined;

			if(canSendDespawn)
			{
				try
				{
					// Send despawns in several safe chunks instead of one oversized packet
					while(clones.Count > 0)
					{
						DespawnCloneChunk();
					}
				}
				catch(System.Exception e)
				{
					PalladiumMenuPlugin.Log.LogWarning($"Failed to despawn clones cleanly: {e}");
				}
			}

			// Clean up any objects that are still alive locally (for example if sending despawns failed)
			foreach(PlayerControl clone in clones)
			{
				if(clone != null) Object.Destroy(clone.gameObject);
			}
			clones.Clear();
		}

		private void OnGameStart()
		{
			// Don't carry clones spawned in the lobby into the next round. This must happen immediately,
			// because the round transition is already in progress.
			if(Enabled) Enabled = false;
		}

		protected override void OnEnable()
		{
			if(pendingPositions.Count == 0 && clones.Count == 0 && !removingClones)
			{
				// Loading a config can try to enable routines when they have nothing to do
				_enabled = false;
				return;
			}

			EventCoordinator.OnGameStart += OnGameStart;
		}

		protected override void OnDisable()
		{
			EventCoordinator.OnGameStart -= OnGameStart;
			ClearAllClonesImmediate();
		}
	}
}
