using HarmonyLib;
using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;

namespace PalladiumMenu.modules.misc
{
	// Renders Unicode emoji characters in vanilla chat bubbles as the EmojiOne sprites that
	// ship with Among Us. The game does not assign a default sprite asset, so without this
	// unicode emoji show up as missing-glyph squares.
	internal static class EmojiChatSupport
	{
		private const string EmojiResourcePath = "Sprite Assets/EmojiOne";
		private static TMP_SpriteAsset emojiAsset;
		private static float nextLoadAttempt;

		private static TMP_SpriteAsset GetEmojiAsset()
		{
			if(emojiAsset != null) return emojiAsset;
			if(Time.unscaledTime < nextLoadAttempt) return null;
			nextLoadAttempt = Time.unscaledTime + 2f;

			try
			{
				emojiAsset = Resources.Load<TMP_SpriteAsset>(EmojiResourcePath);
			}
			catch
			{
				emojiAsset = null;
			}

			if(emojiAsset != null) return emojiAsset;

			try
			{
				var loaded = Resources.FindObjectsOfTypeAll(Il2CppType.From(typeof(TMP_SpriteAsset)));
				foreach(Object obj in loaded)
				{
					TMP_SpriteAsset asset = obj.TryCast<TMP_SpriteAsset>();
					if(asset != null && asset.name == "EmojiOne")
					{
						emojiAsset = asset;
						break;
					}
				}
			}
			catch
			{
				emojiAsset = null;
			}

			return emojiAsset;
		}

		[HarmonyPatch(typeof(ChatBubble), nameof(ChatBubble.SetText))]
		class ChatBubbleSetText
		{
			static void Prefix(ChatBubble __instance)
			{
				if(__instance == null || __instance.TextArea == null) return;
				if(__instance.TextArea.spriteAsset != null) return;

				TMP_SpriteAsset asset = GetEmojiAsset();
				if(asset != null)
				{
					__instance.TextArea.spriteAsset = asset;
				}
			}
		}
	}
}
