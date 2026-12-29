using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal abstract class Section
	{
		public readonly string name;
		public readonly string description;
		public Vector2 scrollVector;

		public virtual bool UseScrollView
		{
			get { return true; }
		}

		protected Section(string name, string description = "")
		{
			this.name = name;
			this.description = description;
		}

		public virtual void HandleSubsectionMove(int offset) { }

		public abstract void Render();
	}
}
