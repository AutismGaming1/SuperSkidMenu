using SuperSkidMenu.modules;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class GeneralSection : Section
	{
		public GeneralSection() : base("General", "Overview, notifications and quality-of-life options.") { }

		public override void Render()
		{
			Controls.BeginCard("Welcome to SuperSkidMenu", "A utility, quality-of-life and trolling mod menu for Among Us.");
			GUILayout.Label("SuperSkidMenu is a community fork of the classic Among Us BepInEx menu, rebuilt with a fresh interface and new networked clone tools. Use it to host custom lobbies, defend against malicious players, or goof off with friends in private games.");
			GUILayout.Space(4 * MainUI.scale);
			GUILayout.Label("Host-only features such as Self Clones live in the Host tab. Use them responsibly — abusing mods in public lobbies may get your account sanctioned by Innersloth.");
			Controls.EndCard();

			Controls.Subheader("Quality of Life");
			Controls.FeatureToggle(ModuleManager.autoRejoinGame, "Automatically rejoin lobby after game end");
			Controls.FeatureToggle(ModuleManager.chatLogger, "Log chat messages to console");

			Controls.Subheader("Notifications");
			if(GUILayout.Button("Clear Notifications"))
			{
				SuperSkidMenuPlugin.notifications.ClearNotifications();
				SuperSkidMenuPlugin.notifications.Send("Notifications", "All notifications have been cleared.", 5);
			}
		}
	}
}
