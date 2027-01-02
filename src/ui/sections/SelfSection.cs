using AmongUs.Data;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Hazel;
using PalladiumMenu.assets;
using PalladiumMenu.modules;
using PalladiumMenu.network;
using InnerNet;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PalladiumMenu.ui.sections
{
	internal class SelfSection : Section
	{
		public SelfSection() : base("Self", "Local player controls, tasks and avatar tools.") { }

		public override void Render()
		{
			if(PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null)
			{
				GUILayout.Label("You are not currently in a game, these options will not work.", Styles.LabelMuted);
			}
			else
			{
				GUILayout.Label($"Current Role: {PlayerControl.LocalPlayer.Data.RoleType}", Styles.LabelAccent);
			}

			Controls.Subheader("Player");
			Controls.FeatureToggle(ModuleManager.alwaysShowTaskAnimations, "Always Show Task Animations");
			Controls.FeatureToggle(ModuleManager.immortality, "Become Immortal");
			Controls.FeatureToggle(ModuleManager.noLadderCooldown, "No Ladder Cooldown");
			Controls.FeatureToggle(ModuleManager.noZiplineCooldown, "No Zipline Cooldown");
			Controls.FeatureToggle(ModuleManager.unlimitedMeetings, "Unlimited Meetings");
			Controls.FeatureToggle(ModuleManager.updateStatsFreeplay, "Update Stats in Freeplay");

			GUILayout.BeginHorizontal();
			if(Controls.PrimaryButton("Call Meeting"))
			{
				Utilities.AttemptStartMeeting(PlayerControl.LocalPlayer, null);
			}

			if(GUILayout.Button("Complete All Tasks"))
			{
				PlayerControl.LocalPlayer.StartCoroutine(CompleteAllTasks().WrapToIl2Cpp());
			}
			GUILayout.EndHorizontal();

			Controls.Subheader("Task Animations");
			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Start Medbay Scan"))
			{
				SetScanner(true);
			}

			if(GUILayout.Button("Finish Medbay Scan"))
			{
				SetScanner(false);
			}
			GUILayout.EndHorizontal();

			Dictionary<string, TaskTypes> animations = MapAssets.GetAnimations();
			Controls.DrawButtonCell(animations, PlayAnimation, 2);

			Controls.Subheader("Avatar Controls");
			if(GUILayout.Button("Randomize Avatar"))
			{
				if(AmongUsClient.Instance.AmConnected)
				{
					Utilities.RandomizePlayer(true);

					PalladiumMenuPlugin.notifications.Send("Player Randomizer", "Your avatar has been randomized for this game.", 5);
				}
				else
				{
					Utilities.RandomizePlayer();

					PalladiumMenuPlugin.notifications.Send("Player Randomizer", "Your name and avatar has been randomized.", 5);
				}
			}

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Randomize Color"))
			{
				PlayerControl.LocalPlayer.CmdCheckColor((byte)Utilities.GetRandomUnusedColor());
			}

			if(GUILayout.Button("Restore Avatar"))
			{
				PlayerControl.LocalPlayer.CmdCheckColor(DataManager.Player.Customization.Color);
				PlayerControl.LocalPlayer.RpcSetHat(DataManager.Player.Customization.Hat);
				PlayerControl.LocalPlayer.RpcSetVisor(DataManager.Player.Customization.Visor);
				PlayerControl.LocalPlayer.RpcSetSkin(DataManager.Player.Customization.Skin);
				PlayerControl.LocalPlayer.RpcSetPet(DataManager.Player.Customization.Pet);
			}
			GUILayout.EndHorizontal();
		}

		private IEnumerator CompleteAllTasks()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				PalladiumMenuPlugin.notifications.Send("Task Finisher", "This option can only be used inside of a game.");
				yield break;
			}

			Il2CppSystem.Collections.Generic.List<PlayerTask> allTasks = PlayerControl.LocalPlayer.myTasks;

			PalladiumMenuPlugin.Log.LogInfo("Completing all tasks...");
			foreach(PlayerTask task in allTasks)
			{
				if(task.IsComplete)
				{
					PalladiumMenuPlugin.Log.LogInfo($"Task {task.Id} has already been completed, skipping");
					continue;
				}

				PalladiumMenuPlugin.Log.LogInfo($"Sent CompleteTask RPC for task {task.Id}");
				PlayerControl.LocalPlayer.RpcCompleteTask(task.Id);

				// If we want to complete more than six tasks then a delay needs to be implemented
				// otherwise the vanilla anticheat will kick us for violating ratelimits
				yield return Effects.Wait(0.05f);
			}

			PalladiumMenuPlugin.notifications.Send("Task Finisher", "All your tasks have been finished.", 5);
		}

		private void SetScanner(bool scanning)
		{
			if(PlayerControl.LocalPlayer == null)
			{
				PalladiumMenuPlugin.notifications.Send("Set Scanner", "This option can only be used inside of a game.");
				return;
			}

			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				PalladiumMenuPlugin.notifications.Send("Set Scanner", "The game must has started in order for this feature to work.");
				return;
			}

			bool isDead = PlayerControl.LocalPlayer.Data.IsDead;
			if(hasAnticheat && isDead)
			{
				PalladiumMenuPlugin.notifications.Send("Set Scanner", "You cannot start the medbay animation while dead.");
			}

			BatchedMessage batch = new BatchedMessage();

			// The SetScanner RPC handler has a check to prevent the scanner animation from playing if the player is dead
			// If we are in a host-authoritative lobby, then temporarily revive ourselves so we can play the animation
			if(!hasAnticheat && isDead)
			{
				PlayerControl.LocalPlayer.Data.IsDead = false;
				batch.QueueDataFlag(PlayerControl.LocalPlayer.Data);

				batch.QueueSetScanner(PlayerControl.LocalPlayer, scanning);

				PlayerControl.LocalPlayer.Data.IsDead = true;
				batch.QueueDataFlag(PlayerControl.LocalPlayer.Data);
			}
			else
			{
				batch.QueueSetScanner(PlayerControl.LocalPlayer, scanning);
			}

			batch.FinishBatch();
		}

		private void PlayAnimation(TaskTypes task)
		{
			if(PlayerControl.LocalPlayer == null)
			{
				PalladiumMenuPlugin.notifications.Send("Play Animation", "This option can only be used inside of a game.");
				return;
			}

			if(ShipStatus.Instance == null)
			{
				PalladiumMenuPlugin.notifications.Send("Play Animation", "There must be an instance of ShipStatus for this feature to work.");
				return;
			}

			if(Utilities.IsAnticheatPresent() && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				PalladiumMenuPlugin.notifications.Send("Play Animation", "The game must has started in order for this feature to work.");
				return;
			}

			BatchedMessage batch = new BatchedMessage(SendOption.None);
			batch.QueuePlayAnimation(PlayerControl.LocalPlayer, task);
			batch.FinishBatch();
		}
	}
}