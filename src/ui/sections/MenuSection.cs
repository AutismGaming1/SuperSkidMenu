using System;
using System.Diagnostics;
using UnityEngine;

namespace PalladiumMenu.ui.sections
{
	internal class MenuSection : Section
	{
		public MenuSection() : base("Menu", "Appearance, configs and plugin controls.") { }

		private byte configIndex = 0;

		public override void Render()
		{
			Controls.BeginCard("Appearance", "Tune the look of Palladium Menu. Theme changes apply immediately.");
			bool lite = Controls.Toggle(Styles.liteMode, "Lite GUI (flat, cached, for weaker PCs)");
			if(lite != Styles.liteMode)
			{
				Styles.SetLiteMode(lite);
			}

			PalladiumMenuPlugin.notifications.DisableNotifications = Controls.Toggle(PalladiumMenuPlugin.notifications.DisableNotifications, "Disable Notifications");

			GUILayout.Label($"Accent Color: {Styles.primaryColor}");
			Styles.primaryColor = (Styles.UIColors)GUILayout.HorizontalSlider((float)Styles.primaryColor, 0, Styles.ColorValues.Count - 1);

			GUILayout.Label($"Window Opacity: {Styles.menuOpacity * 100:F0}%");
			Styles.menuOpacity = (float)Math.Round(GUILayout.HorizontalSlider(Styles.menuOpacity, 0.35f, 1f), 2);

			GUILayout.Label($"UI Scale: {MainUI.scale:F2}x");
			MainUI.scale = (float)Math.Round(GUILayout.HorizontalSlider(MainUI.scale, 0.5f, 2.0f), 2);

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("Apply Changes"))
			{
				Styles.ClearCache();
			}

			if(GUILayout.Button("Eject Menu"))
			{
				PalladiumMenuPlugin.Eject();
				return;
			}
			GUILayout.EndHorizontal();
			Controls.EndCard();

			Controls.BeginCard("Configs", $"Current config: {PalladiumMenuPlugin.config.currentConfig}");
			configIndex = (byte)Math.Clamp((int)configIndex, 0, Math.Max(0, PalladiumMenuPlugin.config.configList.Count - 1));

			GUILayout.Label($"Selected Config: {PalladiumMenuPlugin.config.configList[configIndex]}");
			configIndex = (byte)GUILayout.HorizontalSlider(configIndex, 0, PalladiumMenuPlugin.config.configList.Count - 1);

			GUILayout.BeginHorizontal();
			if(Controls.PrimaryButton("Save"))
			{
				PalladiumMenuPlugin.config.SaveConfig(PalladiumMenuPlugin.config.configList[configIndex]);
			}

			if(GUILayout.Button("Load"))
			{
				PalladiumMenuPlugin.config.LoadConfig(PalladiumMenuPlugin.config.configList[configIndex]);
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("New Config"))
			{
				string configName = PalladiumMenuPlugin.config.GetUnusedConfigName();
				// I doubt anyone will actually have 255 configs with the pattern of "PalladiumMenu [1-255]", but just in case...
				if(configName == null)
				{
					PalladiumMenuPlugin.notifications.Send("Config", "Failed to find an unused config name.");
					return;
				}

				PalladiumMenuPlugin.config.CreateNewConfig(configName);
			}

			if(GUILayout.Button("Open Config Folder"))
			{
				if(MainUI.MobilePlatform)
				{
					PalladiumMenuPlugin.notifications.Send("Config", $"Configs are stored in {PalladiumMenuPlugin.config.CONFIG_PATH}");
				}
				else
				{
					Process.Start("explorer.exe", PalladiumMenuPlugin.config.CONFIG_PATH);
				}
			}
			GUILayout.EndHorizontal();
			Controls.EndCard();
		}
	}
}
