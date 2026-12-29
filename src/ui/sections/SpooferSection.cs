using SuperSkidMenu.assets;
using SuperSkidMenu.modules;
using System;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class SpooferSection : Section
	{
		public SpooferSection() : base("Spoofer", "Spoof game version, level and platform.") { }

		public override void Render()
		{
			Controls.Subheader("Version Spoofer");
			Controls.FeatureToggle(ModuleManager.spoofVersion, "Enable Version Spoofing");

			GUILayout.Label($"Spoofed Version: {GameAssets.BroadcastVersions[ModuleManager.spoofVersion.SpoofedVersion]} ({ModuleManager.spoofVersion.SpoofedVersion})");
			ModuleManager.spoofVersion.SpoofedVersion = Controls.HorizontalListSlider(GameAssets.BroadcastVersions, ModuleManager.spoofVersion.SpoofedVersion);

			ModuleManager.spoofVersion.UseModdedProtocol = Controls.Toggle(ModuleManager.spoofVersion.UseModdedProtocol, "Use Modded Protocol");

			GUILayout.Label($"Spoof Mod Registration: {GameAssets.ModRegistrationGuids[CurrentModRegistration.ModRegistrationGuidString]}");
			CurrentModRegistration.ModRegistrationGuidString = Controls.HorizontalListSlider(GameAssets.ModRegistrationGuids, CurrentModRegistration.ModRegistrationGuidString);

			Controls.Subheader("Level Spoofer");
			Controls.FeatureToggle(ModuleManager.spoofLevel, "Enabled");

			GUILayout.Label($"Spoofed Level: {ModuleManager.spoofLevel.SpoofedLevel}");
			ModuleManager.spoofLevel.SpoofedLevel = (uint)GUILayout.HorizontalSlider(ModuleManager.spoofLevel.SpoofedLevel, 1, 200);

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("-100"))
			{
				ClampSelectedLevel(ModuleManager.spoofLevel.SpoofedLevel - 100);
			}

			if(GUILayout.Button("-10"))
			{
				ClampSelectedLevel(ModuleManager.spoofLevel.SpoofedLevel - 10);
			}

			if(GUILayout.Button("+10"))
			{
				ClampSelectedLevel(ModuleManager.spoofLevel.SpoofedLevel + 10);
			}

			if(GUILayout.Button("+100"))
			{
				ClampSelectedLevel(ModuleManager.spoofLevel.SpoofedLevel + 100);
			}
			GUILayout.EndHorizontal();

			if(Controls.PrimaryButton("Send Level Update"))
			{
				PlayerControl.LocalPlayer.RpcSetLevel(ModuleManager.spoofLevel.SpoofedLevel - 1);
				SuperSkidMenuPlugin.notifications.Send("Level Updater", $"Your level has been changed to {ModuleManager.spoofLevel.SpoofedLevel}", 5);
			}

			Controls.Subheader("Platform Spoofer");
			GUILayout.Label($"Spoofed Platform: {GameAssets.GetPlatformName(ModuleManager.spoofDevice.SpoofedPlatform)}");
			ModuleManager.spoofDevice.SpoofedPlatform = (Platforms)Controls.HorizontalListSlider(GameAssets.PlayerPlatforms, (int)ModuleManager.spoofDevice.SpoofedPlatform);

			GUILayout.Label("Spoofed Platform Name:");
			ModuleManager.spoofDevice.CustomPlatformName = Controls.TextInput("SpoofDevicePlatformName", ModuleManager.spoofDevice.CustomPlatformName, 32);
			GUILayout.Label("Click to edit. Leave blank for the built-in name.", Styles.LabelMuted);
		}

		private void ClampSelectedLevel(uint newLevel)
		{
			// Do we really need to have an upper bounds on the level value?
			// I doubt anyone will press the +100 that much anyway
			uint maxLevel = Utilities.IsAnticheatPresent() ? 100001 : uint.MaxValue - 1;

			ModuleManager.spoofLevel.SpoofedLevel = Math.Clamp(newLevel, 0, maxLevel);
		}
	}
}
