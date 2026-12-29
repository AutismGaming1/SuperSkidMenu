using SuperSkidMenu.modules;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class ProtectionsSection : Section
	{
		public ProtectionsSection() : base("Protections", "Defend your game against crashes, kicks and exploits.") { }

		public override void Render()
		{
			Controls.Subheader("Network");
			Controls.FeatureToggle(ModuleManager.forceDtls, "Force enable DTLS");
			Controls.FeatureToggle(ModuleManager.bypassDisconnectPenalty, "Bypass disconnection penalties");
			Controls.FeatureToggle(ModuleManager.blockServerTeleports, "Block position updates from server");
			Controls.FeatureToggle(ModuleManager.blockUnauthorizedUpdates, "Block unauthorized system updates");
			Controls.FeatureToggle(ModuleManager.bypassShapeshiftRatelimits, "Bypass ratelimits for Shapeshift RPC");
			Controls.FeatureToggle(ModuleManager.antiCrash, "Protect against ReportDeadBody lobby crash exploit");

			Controls.Subheader("Anti Overload");
			Controls.FeatureToggle(ModuleManager.antiOverload, "Enabled");
			ModuleManager.antiOverload.BlockLargeGameMessages = Controls.Toggle(ModuleManager.antiOverload.BlockLargeGameMessages, "Block large game messages");
			ModuleManager.antiOverload.BlockInvalidGameDataMessages = Controls.Toggle(ModuleManager.antiOverload.BlockInvalidGameDataMessages, "Block invalid game data message types");
			ModuleManager.antiOverload.HardenedPacketUIntDeserializer = Controls.Toggle(ModuleManager.antiOverload.HardenedPacketUIntDeserializer, "Use hardened packed int deserializer");
			ModuleManager.antiOverload.BlockVotingCompleteOverload = Controls.Toggle(ModuleManager.antiOverload.BlockVotingCompleteOverload, "Protect against VotingComplete overloads");

			Controls.Subheader("Anti Kick");
			Controls.FeatureToggle(ModuleManager.antiKick, "Enabled");
			ModuleManager.antiKick.BlockVotekicks = Controls.Toggle(ModuleManager.antiKick.BlockVotekicks, "Protect against votekicks as host");
			ModuleManager.antiKick.BlockHostOnlyRpcExploit = Controls.Toggle(ModuleManager.antiKick.BlockHostOnlyRpcExploit, "Protect against host-only RPC kick exploit");
		}
	}
}
