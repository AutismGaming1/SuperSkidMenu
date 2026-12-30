using SuperSkidMenu.network;
using System.Text;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class ChatSection : Section
	{
		private struct EmojiEntry
		{
			public readonly string Emoji;
			public readonly string SpriteTag;
			public readonly string Label;

			public EmojiEntry(string emoji, int spriteIndex, string label)
			{
				Emoji = emoji;
				// Among Us' TMP Settings has no default sprite asset assigned, so unicode emoji
				// characters render as missing-glyph squares. Explicitly referencing the built-in
				// EmojiOne resource makes TMP render the sprite for every client (no mod needed).
				SpriteTag = $"<sprite=\"EmojiOne\" index={spriteIndex}>";
				Label = label;
			}
		}

		// Indices match the spriteCharacterTable order of Among Us' built-in EmojiOne asset
		// (Resources/Sprite Assets/EmojiOne). Index 12 is ".notdef", so it is skipped.
		private static readonly EmojiEntry[] Emojis =
		{
			new EmojiEntry("😀", 4, "Grin"),
			new EmojiEntry("😁", 5, "Beam"),
			new EmojiEntry("😂", 6, "Laugh"),
			new EmojiEntry("🤣", 13, "ROFL"),
			new EmojiEntry("😃", 7, "Happy"),
			new EmojiEntry("😄", 8, "Joy"),
			new EmojiEntry("😅", 9, "Sweat"),
			new EmojiEntry("😆", 10, "XD"),
			new EmojiEntry("😉", 11, "Wink"),
			new EmojiEntry("😊", 0, "Smile"),
			new EmojiEntry("😋", 1, "Yum"),
			new EmojiEntry("😍", 2, "Heart Eyes"),
			new EmojiEntry("😎", 3, "Cool"),
			new EmojiEntry("☺", 14, "Relaxed"),
			new EmojiEntry("☹", 15, "Frown")
		};

		private const int MaxSpriteMessageLength = 400;
		private string customMessage = string.Empty;

		public ChatSection() : base("Chat", "Send emojis and messages visible to everyone in the lobby.") { }

		public override void Render()
		{
			if(!ChatAvailable)
			{
				GUILayout.Label("Join a lobby or start a game to send chat messages and emojis.", Styles.LabelMuted);
				return;
			}

			Controls.BeginCard("Emoji Chat", "Click an emoji to send it to the lobby chat. Everyone in the lobby will see it.");
			const int columns = 4;
			for(int i = 0; i < Emojis.Length; i++)
			{
				if(i % columns == 0)
				{
					GUILayout.BeginHorizontal();
				}

				if(GUILayout.Button(Emojis[i].Label))
				{
					SendToChat(Emojis[i].SpriteTag);
				}

				if(i % columns == columns - 1 || i == Emojis.Length - 1)
				{
					GUILayout.EndHorizontal();
				}
			}
			Controls.EndCard();

			Controls.BeginCard("Custom Message", "Send any text to the lobby chat. Supported emojis copied from your emoji keyboard are converted automatically.");
			customMessage = Controls.TextInput("chat_custom_message", customMessage, 100);
			GUILayout.BeginHorizontal();
			if(Controls.PrimaryButton("Send to Chat"))
			{
				if(SendToChat(customMessage))
				{
					customMessage = string.Empty;
					Controls.ClearTextInputFocus();
				}
			}

			if(GUILayout.Button("Clear"))
			{
				customMessage = string.Empty;
				Controls.ClearTextInputFocus();
			}
			GUILayout.EndHorizontal();
			Controls.EndCard();
		}

		private static bool ChatAvailable
		{
			get
			{
				return PlayerControl.LocalPlayer != null
					&& PlayerControl.LocalPlayer.Data != null
					&& AmongUsClient.Instance != null
					&& HudManager.Instance != null
					&& HudManager.Instance.Chat != null;
			}
		}

		private static bool SendToChat(string text)
		{
			if(string.IsNullOrWhiteSpace(text)) return false;

			if(!ChatAvailable)
			{
				SuperSkidMenuPlugin.notifications.Send("Chat", "You must be in a lobby or game to send chat messages.");
				return false;
			}

			text = text.Replace("\r", " ").Replace("\n", " ").Trim();
			if(text.Length == 0) return false;

			if(text.Length > 100)
			{
				text = text.Substring(0, 100);
			}

			// Don't leave a split surrogate pair at the end after truncating.
			if(char.IsHighSurrogate(text[text.Length - 1]))
			{
				text = text.Substring(0, text.Length - 1);
			}

			if(text.Length == 0) return false;

			text = ConvertEmojisToSpriteTags(text);
			if(text.Length == 0) return false;

			BatchedMessage batch = new BatchedMessage();
			batch.QueueSendChat(PlayerControl.LocalPlayer, text);
			batch.FinishBatch();
			return true;
		}

		private static string ConvertEmojisToSpriteTags(string text)
		{
			StringBuilder result = new StringBuilder(text.Length);
			int index = 0;

			while(index < text.Length && result.Length < MaxSpriteMessageLength)
			{
				bool matchedEmoji = false;

				for(int i = 0; i < Emojis.Length; i++)
				{
					string emoji = Emojis[i].Emoji;
					if(index + emoji.Length > text.Length) continue;
					if(string.CompareOrdinal(text, index, emoji, 0, emoji.Length) != 0) continue;

					result.Append(Emojis[i].SpriteTag);
					index += emoji.Length;

					// Skip an optional variation selector after BMP emojis like ☺️ / ☹️.
					if(index < text.Length && text[index] == '\uFE0F')
					{
						index++;
					}

					matchedEmoji = true;
					break;
				}

				if(!matchedEmoji)
				{
					result.Append(text[index]);
					index++;
				}
			}

			return result.ToString();
		}
	}
}
