using System;
using System.Diagnostics;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class MenuSection : Section
	{
		public MenuSection() : base("Menu", "Appearance, configs and plugin controls.") { }

		private byte configIndex = 0;

		public override void Render()
		{
			Controls.BeginCard("Appearance", "Tune the look of SuperSkidMenu. Theme changes apply immediately.");
			bool lite = Controls.Toggle(Styles.liteMode, "Lite GUI (flat, cached, for weaker PCs)");
			if(lite != Styles.liteMode)
			{
				Styles.SetLiteMode(lite);
			}

			SuperSkidMenuPlugin.notifications.DisableNotifications = Controls.Toggle(SuperSkidMenuPlugin.notifications.DisableNotifications, "Disable Notifications");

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
				SuperSkidMenuPlugin.Eject();
				return;
			}
			GUILayout.EndHorizontal();
			Controls.EndCard();

			Controls.BeginCard("Configs", $"Current config: {SuperSkidMenuPlugin.config.currentConfig}");
			configIndex = (byte)Math.Clamp((int)configIndex, 0, Math.Max(0, SuperSkidMenuPlugin.config.configList.Count - 1));

			GUILayout.Label($"Selected Config: {SuperSkidMenuPlugin.config.configList[configIndex]}");
			configIndex = (byte)GUILayout.HorizontalSlider(configIndex, 0, SuperSkidMenuPlugin.config.configList.Count - 1);

			GUILayout.BeginHorizontal();
			if(Controls.PrimaryButton("Save"))
			{
				SuperSkidMenuPlugin.config.SaveConfig(SuperSkidMenuPlugin.config.configList[configIndex]);
			}

			if(GUILayout.Button("Load"))
			{
				SuperSkidMenuPlugin.config.LoadConfig(SuperSkidMenuPlugin.config.configList[configIndex]);
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(GUILayout.Button("New Config"))
			{
				string configName = SuperSkidMenuPlugin.config.GetUnusedConfigName();
				// I doubt anyone will actually have 255 configs with the pattern of "SuperSkidMenu [1-255]", but just in case...
				if(configName == null)
				{
					SuperSkidMenuPlugin.notifications.Send("Config", "Failed to find an unused config name.");
					return;
				}

				SuperSkidMenuPlugin.config.CreateNewConfig(configName);
			}

			if(GUILayout.Button("Open Config Folder"))
			{
				if(MainUI.MobilePlatform)
				{
					SuperSkidMenuPlugin.notifications.Send("Config", $"Configs are stored in {SuperSkidMenuPlugin.config.CONFIG_PATH}");
				}
				else
				{
					Process.Start("explorer.exe", SuperSkidMenuPlugin.config.CONFIG_PATH);
				}
			}
			GUILayout.EndHorizontal();
			Controls.EndCard();
		}
	}
}
