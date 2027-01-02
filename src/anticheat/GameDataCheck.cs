using AmongUs.InnerNet.GameDataMessages;
using Hazel;
using PalladiumMenu.features;

namespace PalladiumMenu.anticheat
{
	internal abstract class GameDataCheck : IFeature
	{
		public bool Enabled { get; set; } = true;

		public virtual bool Validate(MessageReader reader)
		{
			return true;
		}

		public abstract GameDataTypes GetId();
	}
}