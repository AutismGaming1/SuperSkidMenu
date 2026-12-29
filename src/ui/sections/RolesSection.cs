using AmongUs.GameOptions;
using SuperSkidMenu.modules;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class RolesSection : Section
	{
		public RolesSection() : base("Roles", "Role-specific tweaks and role assignment.") { }

		private RoleTypes selectedRole = RoleTypes.Crewmate;

		public override void Render()
		{
			Controls.Subheader("Crewmate & Impostor Abilities");
			Controls.FeatureToggle(ModuleManager.ventAsCrewmate, "Vent As Crewmate");
			Controls.FeatureToggle(ModuleManager.moveInVents, "Move In Vents");

			ModuleManager.unlockSabotageButton.SabotageAsCrewmate = Controls.Toggle(ModuleManager.unlockSabotageButton.SabotageAsCrewmate, "Sabotage As Crewmate");
			ModuleManager.unlockSabotageButton.SabotageInVents = Controls.Toggle(ModuleManager.unlockSabotageButton.SabotageInVents, "Allow Sabotaging In Vents As Imposter");
			Controls.FeatureToggle(ModuleManager.noSabotageCooldown, "No Sabotage Cooldown");

			Controls.Subheader("Shapeshifter & Phantom");
			Controls.FeatureToggle(ModuleManager.noPhantomAnimation, "No Phantom Animation");
			Controls.FeatureToggle(ModuleManager.noShapeshiftAnimation, "No Shapeshift Animation");
			Controls.FeatureToggle(ModuleManager.fakeShapeshiftBubble, "Fake Shapeshift Bubble");

			Controls.Subheader("No Kill Checks");
			Controls.FeatureToggle(ModuleManager.noKillChecks, "Enabled");
			ModuleManager.noKillChecks.KillOtherImpostors = Controls.Toggle(ModuleManager.noKillChecks.KillOtherImpostors, "Kill Other Impostors");
			ModuleManager.noKillChecks.KillAsPhantom = Controls.Toggle(ModuleManager.noKillChecks.KillAsPhantom, "Kill While Vanished");
			ModuleManager.noKillChecks.KillVentedPlayers = Controls.Toggle(ModuleManager.noKillChecks.KillVentedPlayers, "Kill Players In Vents (Host-only)");
			ModuleManager.noKillChecks.KillGhosts = Controls.Toggle(ModuleManager.noKillChecks.KillGhosts, "Kill Ghosts (Host-only)");
			ModuleManager.noKillChecks.NoKillCooldown = Controls.Toggle(ModuleManager.noKillChecks.NoKillCooldown, "No Kill Cooldown (Host-only)");

			Controls.Subheader("Change Local Role");
			GUILayout.Label($"Role to apply: {selectedRole}");
			GUILayout.BeginHorizontal();
			selectedRole = Controls.HorizontalRoleSlider(selectedRole);

			if(Controls.PrimaryButton("Apply Role" + (AmongUsClient.Instance.AmHost ? "" : " (Local)")))
			{
				UpdateRole(selectedRole);
			}

			GUILayout.EndHorizontal();
		}

		public static void UpdateRole(RoleTypes role)
		{
			SuperSkidMenuPlugin.Log.LogInfo($"Updating role to {role}");

			bool isGhost = RoleManager.IsGhostRole(role);

			// When a player turns into the ghost, the PlayerControl::CoSetRole function hides the report button. This function then calls the RoleManager::SetRole function we call here
			// This means when we are changing between normal or ghost roles, the report button will not properly be added/removed, so we have to reimplement it here
			// We also cannot use PlayerControl::CoSetRole directly as it prevents in-game roles being overriden by non-ghosts ones (we could just patch it and disable overriding, however a blackout occurs when the game starts)
			HudManager.Instance.ReportButton.gameObject.SetActive(!isGhost);

			RoleManager.Instance.SetRole(PlayerControl.LocalPlayer, role);

			if(AmongUsClient.Instance.AmHost)
			{
				SuperSkidMenuPlugin.Log.LogInfo("Since we are host, we can send the SetRole RPC to sync the new role to the server");
				PlayerControl.LocalPlayer.RpcSetRole(role, true);
			}

			SuperSkidMenuPlugin.notifications.Send("Update Role", $"Your role has been updated to {role}.");
		}
	}
}
