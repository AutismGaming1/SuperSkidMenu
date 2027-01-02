using PalladiumMenu.modules;
using UnityEngine;

namespace PalladiumMenu.ui.sections
{
	internal class VisualSection : Section
	{
		public VisualSection() : base("Visual", "Visual overrides and information reveals.") { }

		public override void Render()
		{
			Controls.Subheader("Hide & Seek");
			Controls.FeatureToggle(ModuleManager.skipShhhAnimation, "Skip Shhh Animation");
			Controls.FeatureToggle(ModuleManager.noSeekerAnimation, "Skip Seeker Animation");

			Controls.Subheader("Information");
			Controls.FeatureToggle(ModuleManager.accurateDisconnectReason, "Use more accurate disconnection reasons");
			Controls.FeatureToggle(ModuleManager.fullbright, "Fullbright");
			Controls.FeatureToggle(ModuleManager.showProtections, "Show Guardian Angel Protections");

			Controls.Subheader("Chat & Ghosts");
			Controls.FeatureToggle(ModuleManager.alwaysVisibleChat, "Always Visible Chat");
			Controls.FeatureToggle(ModuleManager.showGhosts, "Show Ghosts");
			Controls.FeatureToggle(ModuleManager.showGhostMessages, "Show messages by ghosts");

			Controls.Subheader("Voting");
			Controls.FeatureToggle(ModuleManager.showAnonymousVotes, "Show Anonymous Votes");
			Controls.FeatureToggle(ModuleManager.realtimeVotes, "Show Realtime Votes");
		}
	}
}
