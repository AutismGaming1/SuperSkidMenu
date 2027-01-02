using PalladiumMenu.anticheat;
using UnityEngine;

namespace PalladiumMenu.ui.sections
{
	internal class AnticheatSection : Section
	{
		public AnticheatSection() : base("Anticheat", "Detect and punish cheaters in your lobbies.") { }

		public override void Render()
		{
			Controls.Subheader("Detection");
			Anticheat.Enabled = Controls.Toggle(Anticheat.Enabled, "Enable Palladium Menu Anticheat");
			Anticheat.CheckSpoofedPlatforms = Controls.Toggle(Anticheat.CheckSpoofedPlatforms, "Flag Spoofed Platform Data");

			Controls.Subheader("Checked RPCs");
			GUILayout.Label("RPCs that should be checked by the anticheat:");
			foreach((RpcCalls rpcCall, RpcCheck handler) in Anticheat.RpcHandlers)
			{
				Controls.FeatureToggle(handler, $"{rpcCall}");
			}

			Controls.Subheader("When a cheater is detected");
			Anticheat.sendNotification = Controls.Toggle(Anticheat.sendNotification, "Send notification");
			Anticheat.discardRpc = Controls.Toggle(Anticheat.discardRpc, "Discard RPC");

			GUILayout.Label($"Punish the player with: {Anticheat.punishment}");
			Anticheat.punishment = (Anticheat.Punishments)GUILayout.HorizontalSlider((float)Anticheat.punishment, 0, 3);
		}
	}
}
