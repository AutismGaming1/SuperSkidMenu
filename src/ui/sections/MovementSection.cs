using PalladiumMenu.modules;
using System.Collections.Generic;
using UnityEngine;

namespace PalladiumMenu.ui.sections
{
	internal class MovementSection : Section
	{
		public MovementSection() : base("Movement", "Speed, noclip and teleportation.") { }

		public override void Render()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				GUILayout.Label("You are not currently in a game, these options will not work.", Styles.LabelMuted);

				// Having all possible options shown at once (even if the player isn't in a game) is nice user experience
				Controls.Toggle(false, "Noclip");
			}
			else
			{
				// We don't want the position that includes the player's collider from PlayerControl::GetTruePosition()
				Vector2 position = PlayerControl.LocalPlayer.transform.position;

				GUILayout.Label($"Current Map: {Utilities.GetCurrentMap()}\nCurrent Position:\nX: {position.x:F2}\nY: {position.y:F2}");
				PlayerControl.LocalPlayer.Collider.enabled = !Controls.Toggle(!PlayerControl.LocalPlayer.Collider.enabled, "Noclip");
			}

			Controls.Subheader("Speed");
			GUILayout.Label($"Speed Modifier: {ModuleManager.speedModifier.Multiplier:F2}x");
			ModuleManager.speedModifier.Multiplier = GUILayout.HorizontalSlider(ModuleManager.speedModifier.Multiplier, 0f, 5f);

			Controls.Subheader("Teleport");
			Teleporter.UseSnapToRPC = Controls.Toggle(Teleporter.UseSnapToRPC, "Use SnapTo RPC For Teleports");
			GUILayout.Label("Teleport To Location:");

			Dictionary<string, Vector2> teleportLocations = Teleporter.GetTeleportLocations();
			Controls.DrawButtonCell(teleportLocations, HandleTeleport, 2);
		}

		private void HandleTeleport(Vector2 location)
		{
			if(PlayerControl.LocalPlayer == null)
			{
				PalladiumMenuPlugin.notifications.Send("Teleport", "This option can only be used inside of a game.");
				return;
			}

			Teleporter.TeleportTo(location);
		}
	}
}
