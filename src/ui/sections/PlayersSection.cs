using AmongUs.Data;
using AmongUs.GameOptions;
using SuperSkidMenu.assets;
using SuperSkidMenu.modules;
using SuperSkidMenu.network;
using InnerNet;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class PlayersSection : Section
	{
		public PlayersSection() : base("Players", "Inspect players and run targeted actions.") { }

		public override bool UseScrollView
		{
			get { return false; }
		}

		public static Vector2 PlayerPaneSize
		{
			get { return new Vector2(152 * MainUI.scale, MainUI.ContentSize.y); }
		}

		public static Vector2 PlayerPanePosition
		{
			get { return new Vector2(MainUI.ContentPosition.x, MainUI.ContentPosition.y); }
		}

		public static Vector2 PlayerButtonSize
		{
			get { return new Vector2(PlayerPaneSize.x, (Styles.liteMode ? 24 : 27) * MainUI.scale); }
		}

		public static Vector2 PlayerOptionsSize
		{
			get { return new Vector2(MainUI.ContentSize.x - PlayerPaneSize.x, MainUI.ContentSize.y); }
		}

		public static Vector2 PlayerOptionsPosition
		{
			get { return new Vector2(PlayerPaneSize.x, 0f); }
		}

		public static Vector2 PlayerColorBoxSize
		{
			get
			{
				float scale = MainUI.scale;
				float size = Mathf.Min(16f * scale, PlayerButtonSize.y - 8f * scale);
				return new Vector2(Mathf.Max(6f, size), Mathf.Max(6f, size));
			}
		}

		public static PlayerControl selectedPlayer;
		private Vector2 subsectionScrollVector;

		private Controls.PlayerColors selectedColor = Controls.PlayerColors.Red;
		private int selectedVent = 0;
		private uint selectedLevel = 200;

		public override void HandleSubsectionMove(int offset)
		{
			if(PlayerControl.AllPlayerControls.Count == 0) return;

			int currentPlayer = PlayerControl.AllPlayerControls.IndexOf(selectedPlayer);
			int newPosition = Math.Clamp(currentPlayer + offset, 0, PlayerControl.AllPlayerControls.Count - 1);

			selectedPlayer = PlayerControl.AllPlayerControls[newPosition];
		}

		public override void Render()
		{
			if(PlayerControl.AllPlayerControls.Count == 0)
			{
				GUILayout.Label("There are currently no online players.", Styles.LabelMuted);
				return;
			}

			GUI.Box(new Rect(0, 0, PlayerPaneSize.x, PlayerPaneSize.y), "", Styles.MainBox);

			for(byte i = 0; i < PlayerControl.AllPlayerControls.Count; i++)
			{
				PlayerControl player = PlayerControl.AllPlayerControls[i];
				// Wait for player data to fully load
				if(player.Data == null) continue;

				RenderPlayerSelection(i, player);

				if(player == selectedPlayer)
				{
					GUILayout.BeginArea(new Rect(PlayerPaneSize.x, 0, PlayerOptionsSize.x, PlayerOptionsSize.y));
					subsectionScrollVector = GUILayout.BeginScrollView(subsectionScrollVector);

					RenderPlayerControls(player);

					GUILayout.EndScrollView();
					GUILayout.EndArea();
				}
			}
		}

		private void RenderPlayerSelection(byte position, PlayerControl player)
		{
			Rect playerInfo = new Rect(0, position * PlayerButtonSize.y, PlayerButtonSize.x, PlayerButtonSize.y);

			string playerName = player.Data.PlayerName;
			if(player.OwnerId == AmongUsClient.Instance.HostId)
			{
				// Color only the host's name via rich text; never mutate the shared cached GUIStyle
				playerName = $"<color=#FFD700>{playerName}</color>";
			}
			playerName += $"\n<color=\"{GetRoleColor(player.Data.RoleType)}\">{player.Data.RoleType}</color>";

			GUIStyle style = player == selectedPlayer ? Styles.PlayerBoxActive : Styles.PlayerBox;

			if(GUI.Button(playerInfo, playerName, style))
			{
				selectedPlayer = player;
			}

			Vector2 colorSize = PlayerColorBoxSize;
			float colorX = 6f * MainUI.scale;
			float colorY = position * PlayerButtonSize.y + (PlayerButtonSize.y - colorSize.y) * 0.5f;
			Rect playerColor = new Rect(colorX, colorY, colorSize.x, colorSize.y);
			Controls.DrawCrewmateColorBox(playerColor, player.Data);
		}

		private string GetRoleColor(RoleTypes role)
		{
			return RoleManager.IsImpostorRole(role) ? "red" : "#8afcfc";
		}

		private void RenderPlayerControls(PlayerControl target)
		{
			if(target == null || target.Data == null)
			{
				GUILayout.Label("Specified target is not valid.");
				return;
			}

			bool hasAnticheat = Utilities.IsAnticheatPresent();

			// If we want to get a player's name, we have to use NetworkedPlayerInfo::PlayerName instead of PlayerControl::name to avoid
			// getting the incorrect name if the player is shapeshifted to another player
			string playerInfo =
				$"Name: {target.Data.PlayerName} ({Utilities.GetPlayerColor(target.Data)})" +
				$"\nRole: {target.Data.RoleType}" +
				$"\nState: " + (target.Data.IsDead ? "Dead" : "Alive");

			ClientData clientData = AmongUsClient.Instance.GetClientFromCharacter(target);
			if(clientData != null)
			{
				PlatformSpecificData platform = clientData.PlatformData;

				bool streamerMode = DataManager.Settings.Gameplay.StreamerMode;

				playerInfo +=
					$"\nFriendcode: " + (streamerMode ? "REDACTED" : target.Data.FriendCode) +
					$"\nPUID: " + (streamerMode ? "REDACTED" : target.Data.Puid) +
					$"\nLevel: {target.Data.PlayerLevel + 1}" +
					$"\nDevice: {GameAssets.GetPlatformName(platform.Platform)}" +
					(target.OwnerId == AmongUsClient.Instance.HostId ? "\nHost: true" : "");
			}

			GUILayout.Label(playerInfo);

			Controls.PlayerSpecificToggle("Spectate", ModuleManager.spectatePlayer, target);
			Controls.PlayerSpecificToggle("Pet Player", SuperSkidMenuPlugin.routines.petPlayer, target);
			Controls.PlayerSpecificToggle("Follow", SuperSkidMenuPlugin.routines.playerFollower, target);
			Controls.PlayerSpecificToggle("Place in Jail", SuperSkidMenuPlugin.routines.jailPlayer, target);
			Controls.PlayerSpecificToggle("Spam Teleports", SuperSkidMenuPlugin.routines.teleportSpammer, target);

			if(!hasAnticheat)
			{
				Controls.PlayerSpecificToggle("Spam Zipline", SuperSkidMenuPlugin.routines.ziplineSpammer, target);
			}

			Controls.PlayerSpecificToggle("Whisper", ModuleManager.whisper, target);

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Teleport"))
			{
				// We do not want to use PlayerControl::GetTruePosition() here as it would teleport us to the player's feet
				Teleporter.TeleportTo(target.transform.position);
			}

			if(!hasAnticheat && GUILayout.Button("Teleport to Me"))
			{
				Teleporter.TeleportPlayerTo(target, PlayerControl.LocalPlayer.transform.position);
			}
			GUILayout.EndHorizontal();

			if(!hasAnticheat && GUILayout.Button("Teleport All To"))
			{
				Teleporter.TeleportAllTo(target.transform.position);
			}

			if(GUILayout.Button("Murder"))
			{
				AttemptMurder(target);
			}

			if(GUILayout.Button("Copy Avatar"))
			{
				Utilities.CopyPlayer(target);
			}

			if(GUILayout.Button("Report Body"))
			{
				Utilities.AttemptStartMeeting(PlayerControl.LocalPlayer, target.Data);
			}

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Votekick"))
			{
				VoteBanSystem.Instance.CmdAddVote(target.OwnerId);

				SuperSkidMenuPlugin.notifications.Send("Votekick Player", $"{target.Data.PlayerName} has been votekicked. ({Utilities.GetVotekickCount(VoteBanSystem.Instance, target.OwnerId)}/3)");
			}

			if(GUILayout.Button("Kick Player"))
			{
				Utilities.KickPlayer(target);
			}
			GUILayout.EndHorizontal();

			SortedList<int, string> vents = MapAssets.GetVents();

			GUILayout.Label($"Teleport player to vent: {vents.GetValueOrDefault(selectedVent, "N/A")}");
			selectedVent = Controls.HorizontalVentSlider(vents, selectedVent);
			if(GUILayout.Button("Teleport"))
			{
				Teleporter.TeleportToVent(target, selectedVent);
			}

			Controls.Subheader("Host Only Features" + (AmongUsClient.Instance.AmHost ? "" : "\n(Using these will get you kicked!)"));

			Controls.PlayerSpecificToggle("Auto Report Bodies As", ModuleManager.autoReportBodies, target);
			Controls.PlayerSpecificToggle("Disco Mode", SuperSkidMenuPlugin.routines.discoHost, target);
			Controls.PlayerSpecificToggle("Infinite Role Cooldown", SuperSkidMenuPlugin.routines.infiniteRoleCooldown, target);
			Controls.PlayerSpecificToggle("Vote Immune", ModuleManager.voteImmune, target);
			Controls.PlayerSpecificToggle("Spam Votes As", SuperSkidMenuPlugin.routines.voteSpammer, target);

			if(GUILayout.Button("Revive Player"))
			{
				Utilities.RevivePlayer(target);
			}

			if(GUILayout.Button("Give Noclip"))
			{
				Utilities.GiveNoclip(target);
			}

			if(GUILayout.Button("Force Meeting As"))
			{
				Utilities.AttemptStartMeeting(target, null);
			}

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Force All Votes To"))
			{
				ForceAllVotesTo(target);
			}

			if(GUILayout.Button("Eject"))
			{
				EjectPlayer(target);
			}
			GUILayout.EndHorizontal();

			if(GUILayout.Button("Frame Shapeshift"))
			{
				PlayerControl randomPl = Utilities.GetRandomPlayer(false, false, false, false);
				Utilities.ShapeshiftPlayer(target, randomPl);
			}

			if(GUILayout.Button("Frame for Killing All"))
			{
				AttemptFrameForKillingAll(target);
			}

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Flood Player with Tasks"))
			{
				byte[] tasks = new byte[255];

				for(byte i = 0; i < 255; i++)
				{
					tasks[i] = i;
				}

				AssignTasks(target, tasks);
			}

			if(GUILayout.Button("Clear Tasks"))
			{
				AssignTasks(target, Array.Empty<byte>());
			}
			GUILayout.EndHorizontal();

			Controls.Subheader("Game Options Modifier");

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Blind"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetFloat(FloatOptionNames.CrewLightMod, -1.0f);
				gameOptions.SetFloat(FloatOptionNames.ImpostorLightMod, -1.0f);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}

			if(GUILayout.Button("Fullbright"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetFloat(FloatOptionNames.CrewLightMod, 1000f);
				gameOptions.SetFloat(FloatOptionNames.ImpostorLightMod, 1000f);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Slow Speed"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, 0.1f);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}

			if(GUILayout.Button("Super Speed"))
			{
				// The vanilla anticheat prevents us from being able to exceed speeds greater than 3.0f
				float maxSpeed = Utilities.IsAnticheatPresent() ? 3.0f : 5.0f;

				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, maxSpeed);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}
			GUILayout.EndHorizontal();

			if(GUILayout.Button("Freeze"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, 0.1e-10f);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}

			/*
			// The problem with changing the TaskBarMode is that if we remove the task bar, we are not able to bring it back
			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Hide Task Bar"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetInt(Int32OptionNames.TaskBarMode, (int)TaskBarMode.Invisible);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}

			if(GUILayout.Button("Show Task Bar"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				gameOptions.SetInt(Int32OptionNames.TaskBarMode, (int)TaskBarMode.Normal);

				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}
			GUILayout.EndHorizontal();
			*/

			if(GUILayout.Button("Reset to Defaults"))
			{
				IGameOptions gameOptions = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				GameOptions.SendGameOptionsToClient(gameOptions, target.OwnerId);
			}

			Controls.Subheader("Color & Level");
			GUILayout.Label($"Change color to: {selectedColor}");
			selectedColor = Controls.HorizontalColorSlider(selectedColor);

			if(GUILayout.Button("Set Color"))
			{
				target.RpcSetColor((byte)selectedColor);
			}

			// In SpooferSection we also have buttons such as -100 and +100 for more granular control over the player's level
			// but looking back I really do not like that code and would rather not duplicate it...
			GUILayout.Label($"Change level to: {selectedLevel}");
			selectedLevel = (uint)GUILayout.HorizontalSlider(selectedLevel, 0, 200);

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Funny Level"))
			{
				selectedLevel = 69420;
			}

			if(GUILayout.Button("Set Level"))
			{
				Utilities.SetPlayerLevel(target, selectedLevel - 1);
			}
			GUILayout.EndHorizontal();
		}

		private void AssignTasks(PlayerControl target, byte[] tasks)
		{
			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				SuperSkidMenuPlugin.notifications.Send("Assign Tasks", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			target.Data.RpcSetTasks(tasks);

			SuperSkidMenuPlugin.notifications.Send("Assign Tasks", $"Assigned {target.Data.PlayerName} {tasks.Length} tasks.", 5f);
		}

		private void AttemptMurder(PlayerControl target)
		{
			bool hasAnticheat = Utilities.IsAnticheatPresent();

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				SuperSkidMenuPlugin.notifications.Send("Murder Player", $"You can only kill players once the game has started.");
				return;
			}

			if(AmongUsClient.Instance.AmHost)
			{
				SuperSkidMenuPlugin.Log.LogInfo($"Attempting to murder {target.Data.PlayerName}, we are the host so we can use the MurderPlayer RPC");
				PlayerControl.LocalPlayer.RpcMurderPlayer(target, true);
				SuperSkidMenuPlugin.notifications.Send("Murder Player", $"Killed {target.Data.PlayerName}.", 5);
				return;
			}

			if(!hasAnticheat)
			{
				SuperSkidMenuPlugin.Log.LogInfo($"Attempting to murder {target.Data.PlayerName}, we are are in a host-authoritative lobby so we can use the MurderPlayer RPC");
				PlayerControl.LocalPlayer.RpcMurderPlayer(target, true);
				SuperSkidMenuPlugin.notifications.Send("Murder Player", $"Killed {target.Data.PlayerName}.", 5);
				return;
			}

			SuperSkidMenuPlugin.Log.LogInfo($"Attempting to kill {target.Data.PlayerName}, we are not the host so we have to use the CheckMurder RPC");

			// The CheckMurder RPC handler will not authorize kills if you are not the imposter, or you are inside a meeting
			// There are more checks, but I do not think it is worth adding them all here
			if(!RoleManager.IsImpostorRole(PlayerControl.LocalPlayer.Data.RoleType))
			{
				SuperSkidMenuPlugin.notifications.Send("Murder Player", "You can only murder players when you are an Impostor, unless you are the host of the lobby.");
				return;
			}

			if(MeetingHud.Instance != null)
			{
				SuperSkidMenuPlugin.notifications.Send("Murder Player", "You can only murder players outside of meetings, unless you are the host of the lobby.");
				return;
			}

			SuperSkidMenuPlugin.notifications.Send("Murder Player", $"Attempted to kill {target.Data.PlayerName}.", 5);
			PlayerControl.LocalPlayer.CmdCheckMurder(target);
		}

		private void ForceAllVotesTo(PlayerControl player)
		{
			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				SuperSkidMenuPlugin.notifications.Send("Force Votes", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(MeetingHud.Instance == null)
			{
				SuperSkidMenuPlugin.notifications.Send("Force Votes", "This option can only be used when there is an active meeting.");
				return;
			}

			MeetingHud.VoterState[] array = new MeetingHud.VoterState[PlayerControl.AllPlayerControls.Count];

			for(int i = 0; i < array.Length; i++)
			{
				MeetingHud.VoterState state = array[i];

				state.VoterId = (byte)i;
				state.VotedForId = player.PlayerId;

				array[i] = state;
			}

			BatchedMessage batch = new BatchedMessage();
			batch.QueueVotingComplete(array, player.Data, false, false, 0);
			batch.FinishBatch();
		}

		private void EjectPlayer(PlayerControl player)
		{
			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				SuperSkidMenuPlugin.notifications.Send("Eject Player", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			BatchedMessage batch = new BatchedMessage();

			if(MeetingHud.Instance == null)
			{
				MeetingHud.Instance = UnityEngine.Object.Instantiate<MeetingHud>(HudManager.Instance.MeetingPrefab);
				batch.QueueSpawn(MeetingHud.Instance, -2, SpawnFlags.None);
			}

			MeetingHud.VoterState[] votes = Array.Empty<MeetingHud.VoterState>();

			batch.QueueVotingComplete(votes, player.Data, false, false, 0);
			// If we created a MeetingHud object then it will be destroyed by the RpcClose function
			batch.QueueCloseMeeting();
			batch.FinishBatch();
		}

		private void AttemptFrameForKillingAll(PlayerControl target)
		{
			SuperSkidMenuPlugin.Log.LogInfo($"Attempting to frame {target.Data.PlayerName} for killing all players...");

			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				SuperSkidMenuPlugin.notifications.Send("Framer", "You must be the host of the lobby in order to use this option.");
				return;
			}

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				SuperSkidMenuPlugin.notifications.Send("Framer", "The game must have started for this option for this option to work.");
				return;
			}

			if(target != PlayerControl.LocalPlayer)
			{
				// On official servers, we are not able to send MurderPlayer RPCs with other player net IDs
				// so we need to shapeshift into our desired player and kill everyone ourselves
				Utilities.ShapeshiftPlayer(PlayerControl.LocalPlayer, target, false);
			}

			BatchedMessage batch = new BatchedMessage();
			int packingLimit = AmongUsClient.Instance.GetMaxMessagePackingLimit();

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if(player == target) continue;

				if(batch.msgCount >= packingLimit)
				{
					batch.FinishBatch();
					batch = new BatchedMessage();
				}

				batch.QueueMurderPlayer(target, player, MurderResultFlags.Succeeded);
			}

			batch.FinishBatch();
			SuperSkidMenuPlugin.notifications.Send("Framer", $"Framed {target.Data.PlayerName} for killing all players!");
		}
	}
}