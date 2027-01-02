using AmongUs.GameOptions;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Hazel;
using PalladiumMenu.modules;
using PalladiumMenu.network;
using InnerNet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PalladiumMenu.ui.sections
{
	internal class HostSection : Section
	{
		public HostSection() : base("Host", "Host-only lobby controls, including networked self clones.") { }

		private byte selectedMap = 0;
		private Controls.PlayerColors selectedColor = 0;
		private string cloneText = "";

		public static readonly Queue<InnerNetObject> lobbyList = new Queue<InnerNetObject>();
		public static readonly Queue<InnerNetObject> shipList = new Queue<InnerNetObject>();

		public override void Render()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				GUILayout.Label("You are not currently in a game, these options will not work.", Styles.LabelMuted);
			}
			else if(!AmongUsClient.Instance.AmHost)
			{
				GUILayout.Label("You are not the host of the current lobby. Using these options will either do nothing or get you banned by the anticheat.", Styles.LabelMuted);
			}

			bool hasAnticheat = Utilities.IsAnticheatPresent();

			RenderSelfClonesCard();

			Controls.Subheader("Lobby Controls");
			Controls.FeatureToggle(ModuleManager.banMidGame, "Be able to ban players mid-game");
			Controls.FeatureToggle(ModuleManager.extendLobbyTimer, "Extend Lobby Timer");

			Controls.FeatureToggle(ModuleManager.flipSkeld, "Use Flipped Skeld Map");

			Controls.FeatureToggle(ModuleManager.disableGameEnd, "Disable Game End");
			Controls.FeatureToggle(ModuleManager.disableSporeTriggers, "Disable Spore Triggers");
			Controls.FeatureToggle(ModuleManager.disableVentClean, "Disable Vent Clean");

			if(!hasAnticheat)
			{
				Controls.FeatureToggle(ModuleManager.disableZipline, "Disable Ziplines");
			}

			Controls.FeatureToggle(ModuleManager.blockLowLevels, $"Kick players with less than {ModuleManager.blockLowLevels.MinLevel} levels");
			ModuleManager.blockLowLevels.MinLevel = (uint)GUILayout.HorizontalSlider(ModuleManager.blockLowLevels.MinLevel, 0, 100);

			if(GUILayout.Button("Force Start Game"))
			{
				ForceStartGame();
			}

			if(GUILayout.Button("Revive"))
			{
				Utilities.RevivePlayer(PlayerControl.LocalPlayer);
			}

			if(GUILayout.Button("Kill Everyone"))
			{
				KillAllPlayers();
			}

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Force Crewmate Victory"))
			{
				GameOverReason reason = GameManager.Instance.IsNormal() ? GameOverReason.CrewmatesByTask : GameOverReason.HideAndSeek_CrewmatesByTimer;

				EndGame(reason, false);
				PalladiumMenuPlugin.notifications.Send("Game Finished", "You ended the game with a crewmate victory.", 5);
			}

			if(GUILayout.Button("Force Imposter Victory"))
			{
				GameOverReason reason = GameManager.Instance.IsNormal() ? GameOverReason.ImpostorsByKill : GameOverReason.HideAndSeek_ImpostorsByKills;

				EndGame(reason, false);
				PalladiumMenuPlugin.notifications.Send("Game Finished", "You ended the game with an imposter victory.", 5);
			}
			GUILayout.EndHorizontal();

			if(GUILayout.Button("Temp Ban All Players"))
			{
				ModuleManager.tempBanAll.Enabled = true;
			}

			Controls.Subheader("Map Spawner");

			GUILayout.Label($"Selected map: {(MapNames)selectedMap}");
			selectedMap = (byte)GUILayout.HorizontalSlider(selectedMap, 0, 5);

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Despawn Map"))
			{
				DespawnMap();
			}

			if(GUILayout.Button("Spawn Map"))
			{
				AmongUsClient.Instance.StartCoroutine(SpawnMap(selectedMap).WrapToIl2Cpp());
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Despawn Lobby"))
			{
				DespawnLobby();
			}

			if(GUILayout.Button("Spawn Lobby"))
			{
				SpawnLobby();
			}
			GUILayout.EndHorizontal();

			Controls.Subheader("Assign roles for next round");
			Controls.FeatureToggle(ModuleManager.assignRoles, "Enabled");
			GUILayout.Label($"Role to assign: {ModuleManager.assignRoles.AssignedRole}");
			ModuleManager.assignRoles.AssignedRole = Controls.HorizontalRoleSlider(ModuleManager.assignRoles.AssignedRole);

			Controls.Subheader("Meeting Controls");
			Controls.FeatureToggle(ModuleManager.disableMeetings, "Disable Meetings");
			Controls.FeatureToggle(PalladiumMenuPlugin.routines.reportBodySpam, "Spam Report Bodies");
			Controls.PlayerSpecificToggle("Vote Immune", ModuleManager.voteImmune, PlayerControl.LocalPlayer);
			Controls.GlobalPlayerSpecificToggle("Spam Votes", PalladiumMenuPlugin.routines.voteSpammer);

			if(GUILayout.Button("Close Meeting"))
			{
				CloseMeeting();
			}

			Controls.Subheader("Shapeshift Controls");
			if(GUILayout.Button("Shapeshift Everyone Into Me"))
			{
				ShapeshiftAll(PlayerControl.LocalPlayer);
			}

			if(GUILayout.Button("Shapeshift Everyone Into Random"))
			{
				PlayerControl target = Utilities.GetRandomPlayer(false, false, false, false);
				ShapeshiftAll(target);
			}

			if(GUILayout.Button("Revert All Shapeshifts"))
			{
				RevertAllShapeshift();
			}

			Controls.Subheader("Color Controls");

			GUILayout.Label($"Change everyone's color to: {selectedColor}");
			selectedColor = Controls.HorizontalColorSlider(selectedColor);

			if(GUILayout.Button("Change Colors"))
			{
				BatchedMessage batch = new BatchedMessage();

				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					batch.QueueSetColor(player, (byte)selectedColor);
				}

				batch.FinishBatch();
			}

			Controls.GlobalPlayerSpecificToggle("Disco Party", PalladiumMenuPlugin.routines.discoHost);

			GUILayout.Label($"Color randomization delay: {PalladiumMenuPlugin.routines.discoHost.RandomizationDelay:F2}s");
			PalladiumMenuPlugin.routines.discoHost.RandomizationDelay = GUILayout.HorizontalSlider(PalladiumMenuPlugin.routines.discoHost.RandomizationDelay, 0.1f, 2.0f);
		}

		private void RenderSelfClonesCard()
		{
			Controls.BeginCard("Self Clones", "Spawn networked copies of yourself that every player in the lobby can see. Grid and text formations are host-only and are cleared when the round starts.");

			if(PlayerControl.LocalPlayer != null && AmongUsClient.Instance != null && !AmongUsClient.Instance.AmHost)
			{
				GUILayout.Label("You must be the host of the lobby to spawn clones.", Styles.LabelMuted);
			}

			GUILayout.Label($"Clones to spawn: {PalladiumMenuPlugin.routines.playerClones.SpawnCount}");
			PalladiumMenuPlugin.routines.playerClones.SpawnCount = Mathf.RoundToInt(GUILayout.HorizontalSlider(PalladiumMenuPlugin.routines.playerClones.SpawnCount, 1, PalladiumMenu.routines.PlayerClonesRoutine.MaxClones));

			int activeClones = PalladiumMenuPlugin.routines.playerClones.GetCloneCount();
			int pendingClones = PalladiumMenuPlugin.routines.playerClones.GetPendingCount();
			string cloneStatus = $"Active clones: {activeClones}";
			if(pendingClones > 0)
			{
				cloneStatus += PalladiumMenuPlugin.routines.playerClones.IsRemovingClones()
					? $" (clearing old clones, then spawning {pendingClones})"
					: $" (spawning {pendingClones} more...)";
			}
			else if(PalladiumMenuPlugin.routines.playerClones.IsRemovingClones())
			{
				cloneStatus += " (clearing...)";
			}
			GUILayout.Label(cloneStatus, activeClones > 0 || pendingClones > 0 ? Styles.LabelAccent : Styles.LabelMuted);

			GUILayout.BeginHorizontal();
			if(Controls.PrimaryButton("Spawn Clones"))
			{
				PalladiumMenuPlugin.routines.playerClones.SpawnClones(PalladiumMenuPlugin.routines.playerClones.SpawnCount);
			}

			if(GUILayout.Button("Clear Clones"))
			{
				PalladiumMenuPlugin.routines.playerClones.ClearClones();
			}
			GUILayout.EndHorizontal();

			GUILayout.Space(4 * MainUI.scale);
			GUILayout.Label("Text from clones (supports Cyrillic and Latin):");
			GUILayout.BeginHorizontal();
			cloneText = Controls.TextInput("selfCloneText", cloneText, 24);
			if(Controls.PrimaryButton("Spawn Text", GUILayout.Width(112 * MainUI.scale)))
			{
				PalladiumMenuPlugin.routines.playerClones.SpawnText(cloneText);
			}
			GUILayout.EndHorizontal();

			Controls.EndCard();
		}

		private void ForceStartGame()
		{
			// Local lobbies are the only lobbies where we can start the game without host
			if(AmongUsClient.Instance.NetworkMode != NetworkModes.LocalGame && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Start Game", "This feature can only be used if you are the host of the lobby.");
				return;
			}

			// The vanilla anticheat prevents players from sending a ClientReady message more than once
			// If we attempt to start the game twice, then all players will send another ClientReady message, and the entire lobby will be kicked
			if(AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Started && Utilities.IsAnticheatPresent())
			{
				PalladiumMenuPlugin.notifications.Send("Start Game", "The game has already been started.");
				return;
			}

			AmongUsClient.Instance.StartGame();

			// PlayerControl::RpcSetRole has checks against playing the intro cutscene in Freeplay
			// To avoid a blackscreen in Freeplay, we force the intro cutscene to start
			if(AmongUsClient.Instance.NetworkMode == NetworkModes.FreePlay)
			{
				HudManager.Instance.StartCoroutine(HudManager.Instance.CoShowIntro());
			}
		}

		private void EndGame(GameOverReason reason, bool showAds = false)
		{
			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("End Game", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				PalladiumMenuPlugin.notifications.Send("End Game", "The game must have started in order for this feature to work.");
				return;
			}

			MessageWriter writer = AmongUsClient.Instance.StartEndGame();
			writer.Write((byte)reason);
			writer.Write(showAds);
			AmongUsClient.Instance.FinishEndGame(writer);
		}

		private static void KillAllPlayers()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				PalladiumMenuPlugin.notifications.Send("Murder Player", "This option can only be used inside of a game.");
				return;
			}

			bool hasAnticheat = Utilities.IsAnticheatPresent();

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				PalladiumMenuPlugin.notifications.Send("Murder Player", "This feature can only be used once the game has started.");
				return;
			}

			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Murder Player", "This feature can only be used if you are the host of the lobby.");
				return;
			}

			// On +25 modded protocol lobbies, we are able to send SetColor RPCs as non-host
			// however we are still affected by message packing limits
			int packingLimit = AmongUsClient.Instance.GetMaxMessagePackingLimit();
			BatchedMessage batch = new BatchedMessage();

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if(batch.msgCount >= packingLimit)
				{
					batch.FinishBatch();
					batch = new BatchedMessage();
				}

				batch.QueueMurderPlayer(PlayerControl.LocalPlayer, player, MurderResultFlags.Succeeded);
			}

			batch.FinishBatch();
		}

		private static void SpawnLobby()
		{
			PalladiumMenuPlugin.Log.LogInfo($"Attempting to spawn lobby");

			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Spawn Lobby", "This feature can only be used if you are the host of the lobby.");
				return;
			}

			InnerNetObject lobbyPrefab = AmongUsClient.Instance.NonAddressableSpawnableObjects.First((obj) => obj.SpawnId == (uint)SpawnType.LobbyBehavior);
			if(lobbyPrefab == null)
			{
				PalladiumMenuPlugin.Log.LogError($"Failed to find LobbyBehavior prefab in NonAddressableSpawnableObjects");
				return;
			}

			LobbyBehaviour lobby = UnityEngine.Object.Instantiate(lobbyPrefab).Cast<LobbyBehaviour>();

			BatchedMessage batch = new BatchedMessage();
			batch.QueueSpawn(lobby, -2, SpawnFlags.None);
			batch.FinishBatch();

			PalladiumMenuPlugin.notifications.Send("Spawn Lobby", "A new instance of the lobby has been spawned.", 5);
		}

		private static void DespawnLobby()
		{
			PalladiumMenuPlugin.Log.LogInfo($"Attempting to despawn lobby");

			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Despawn Lobby", "This feature can only be used if you are the host of the lobby.");
				return;
			}

			if(lobbyList.Count == 0)
			{
				PalladiumMenuPlugin.notifications.Send("Despawn Lobby", "The lobby map has already been despawned.", 10);
				return;
			}

			InnerNetObject lobby = lobbyList.Dequeue();
			lobby.Despawn();

			PalladiumMenuPlugin.notifications.Send("Despawn Lobby", "The lobby map has been despawned.", 5);
		}

		public static IEnumerator SpawnMap(byte mapId)
		{
			PalladiumMenuPlugin.Log.LogInfo($"Attempting to spawn in map id {mapId}");

			// The Utilities::IsAnticheatPresent function does not work perfectly here
			// We are able to spawn in any maps we want without host in local, or even skeld.net lobbies
			// however +25 modded protocol lobbies, while having much of their anticheat checks disabled, still has checks against non-hosts sending spawn messages
			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Spawn Map", "This feature can only be used if you are the host of the lobby.");
				yield break;
			}

			AsyncOperationHandle<GameObject> asyncHandle = AmongUsClient.Instance.ShipPrefabs[mapId].InstantiateAsync(null, false);
			yield return asyncHandle;

			ShipStatus ship = asyncHandle.Result.GetComponent<ShipStatus>();

			BatchedMessage batch = new BatchedMessage();
			batch.QueueSpawn(ship, -2, SpawnFlags.None);
			batch.FinishBatch();

			PalladiumMenuPlugin.notifications.Send("Spawn Map", $"{(MapNames)mapId} has been spawned.", 5);
		}

		private static void DespawnMap()
		{
			PalladiumMenuPlugin.Log.LogInfo($"Attempting to despawn map");

			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Despawn Map", "This feature can only be used if you are the host of the lobby.");
				return;
			}

			if(shipList.Count == 0)
			{
				PalladiumMenuPlugin.notifications.Send("Despawn Map", "The current map has already been despawned.", 10);
				return;
			}

			InnerNetObject ship = shipList.Dequeue();
			ship.Despawn();

			PalladiumMenuPlugin.notifications.Send("Despawn Map", "The current map has been despawned.", 5);
		}

		private void CloseMeeting()
		{
			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Close Meeting", "This feature can only be used if you are the host of the lobby.");
				return;
			}

			if(MeetingHud.Instance == null)
			{
				PalladiumMenuPlugin.notifications.Send("Close Meeting", "This option can only be during a meeting.");
				return;
			}

			BatchedMessage batch = new BatchedMessage();
			batch.QueueVotingComplete(Array.Empty<MeetingHud.VoterState>(), null, false, false, 0);
			batch.QueueCloseMeeting();
			batch.FinishBatch();
		}

		private static void ShapeshiftAll(PlayerControl target, bool shouldAnimate = true)
		{
			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Shapeshift Player", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				PalladiumMenuPlugin.notifications.Send("Shapeshift Player", "The game must have started for this option to work.");
				return;
			}

			if(hasAnticheat && ModuleManager.npiShim.Enabled)
			{
				PalladiumMenuPlugin.notifications.Send("Shapeshift Player", "This feature is unavailable.");
				return;
			}

			int packingLimit = AmongUsClient.Instance.GetMaxMessagePackingLimit();

			BatchedMessage batch = new BatchedMessage();

			foreach(PlayerControl victim in PlayerControl.AllPlayerControls)
			{
				if((victim == target && victim.shapeshiftTargetPlayerId == -1) || victim.shapeshiftTargetPlayerId == target.PlayerId) continue;

				bool useBypass = hasAnticheat && victim.Data.RoleType != RoleTypes.Shapeshifter;
				if(batch.msgCount + (useBypass ? 3 : 1) > packingLimit)
				{
					batch.FinishBatch();
					batch = new BatchedMessage();
				}

				if(useBypass)
				{
					RoleTypes currentRole = victim.Data.RoleType;

					batch.QueueSetRole(victim, RoleTypes.Shapeshifter, true);
					batch.QueueShapeshift(victim, target, shouldAnimate);
					batch.QueueSetRole(victim, currentRole, true);
				}
				else
				{
					batch.QueueShapeshift(victim, target, shouldAnimate);
				}
			}

			batch.FinishBatch();
		}

		private static void RevertAllShapeshift(bool shouldAnimate = true)
		{
			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				PalladiumMenuPlugin.notifications.Send("Shapeshift Player", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				PalladiumMenuPlugin.notifications.Send("Shapeshift Player", "The game must have started for this option to work.");
				return;
			}

			if(hasAnticheat && ModuleManager.npiShim.Enabled)
			{
				PalladiumMenuPlugin.notifications.Send("Shapeshift Player", "This feature is unavailable.");
				return;
			}

			int packingLimit = AmongUsClient.Instance.GetMaxMessagePackingLimit();

			BatchedMessage batch = new BatchedMessage();

			foreach(PlayerControl victim in PlayerControl.AllPlayerControls)
			{
				if(victim.shapeshiftTargetPlayerId == -1) continue;

				bool useBypass = hasAnticheat && victim.Data.RoleType != RoleTypes.Shapeshifter;
				if(batch.msgCount + (useBypass ? 3 : 1) > packingLimit)
				{
					batch.FinishBatch();
					batch = new BatchedMessage();
				}

				if(useBypass)
				{
					RoleTypes currentRole = victim.Data.RoleType;

					batch.QueueSetRole(victim, RoleTypes.Shapeshifter, true);
					batch.QueueShapeshift(victim, victim, shouldAnimate);
					batch.QueueSetRole(victim, currentRole, true);
				}
				else
				{
					batch.QueueShapeshift(victim, victim, shouldAnimate);
				}
			}

			batch.FinishBatch();
		}
	}
}