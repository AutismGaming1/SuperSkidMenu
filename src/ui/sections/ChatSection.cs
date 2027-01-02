using PalladiumMenu.network;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PalladiumMenu.ui.sections
{
	internal class ChatSection : Section
	{
		private struct EmojiEntry
		{
			public readonly string Emoji;
			public readonly string SpriteTag;
			public readonly string Label;

			public EmojiEntry(string emoji, string spriteName, string label)
			{
				Emoji = emoji;
				// Explicitly reference the built-in EmojiOne resource so TMP renders the sprite
				// even on clients without this mod, as long as the lobby allows raw chat tags.
				SpriteTag = $"<sprite=\"EmojiOne\" name=\"{spriteName}\">";
				Label = label;
			}
		}

		// Sprite names match the character table of Among Us' built-in EmojiOne asset
		// (Resources/Sprite Assets/EmojiOne).
		private static readonly EmojiEntry[] Emojis =
		{
			new EmojiEntry("😀", "Grinning face", "Grin"),
			new EmojiEntry("😁", "1f601", "Beam"),
			new EmojiEntry("😂", "Face with tears of joy", "Laugh"),
			new EmojiEntry("🤣", "1f923", "ROFL"),
			new EmojiEntry("😃", "1f603", "Happy"),
			new EmojiEntry("😄", "1f604", "Joy"),
			new EmojiEntry("😅", "1f605", "Sweat"),
			new EmojiEntry("😆", "1f606", "XD"),
			new EmojiEntry("😉", "1f609", "Wink"),
			new EmojiEntry("😊", "Smiling face with smiling eyes", "Smile"),
			new EmojiEntry("😋", "1f60b", "Yum"),
			new EmojiEntry("😍", "1f60d", "Heart Eyes"),
			new EmojiEntry("😎", "1f60e", "Cool"),
			new EmojiEntry("☺", "263a", "Relaxed"),
			new EmojiEntry("☹", "2639", "Frown")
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

			bool serverAuthoritative = Utilities.IsAnticheatPresent();

			Controls.BeginCard("Emoji Chat", "Click an emoji to send it to the lobby chat. Everyone in the lobby will see it.");
			if(serverAuthoritative)
			{
				GUILayout.Label(
					"Server-authoritative lobby: Among Us anti-cheat kicks for sprite emoji tags, so emojis are sent as normal Unicode text (shown as sprites for Palladium Menu users). To show sprites to all vanilla players, host a lobby with Version Spoofer → Enable Version Spoofing + Use Modded Protocol (+25).",
					Styles.LabelMuted);
			}

			const int columns = 4;
			for(int i = 0; i < Emojis.Length; i++)
			{
				if(i % columns == 0)
				{
					GUILayout.BeginHorizontal();
				}

				if(GUILayout.Button(Emojis[i].Label))
				{
					SendEmoji(Emojis[i], serverAuthoritative);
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
				if(SendMessage(customMessage, serverAuthoritative))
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

		private static void SendEmoji(EmojiEntry emoji, bool serverAuthoritative)
		{
			SendMessage(emoji.Emoji, serverAuthoritative);
		}

		private static bool SendMessage(string text, bool serverAuthoritative)
		{
			if(string.IsNullOrWhiteSpace(text)) return false;

			if(!ChatAvailable)
			{
				PalladiumMenuPlugin.notifications.Send("Chat", "You must be in a lobby or game to send chat messages.");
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

			if(serverAuthoritative)
			{
				// Never send rich-text tags in server-authoritative lobbies: vanilla anti-cheat
				// kicks for them. Plain Unicode emojis are safe and rendered by EmojiChatSupport.
				text = StripMarkup(text);
				if(string.IsNullOrWhiteSpace(text)) return false;

				return PlayerControl.LocalPlayer.RpcSendChat(text);
			}

			text = ConvertEmojisToSpriteTags(text);
			if(text.Length == 0) return false;

			BatchedMessage batch = new BatchedMessage();
			batch.QueueSendChat(PlayerControl.LocalPlayer, text);
			batch.FinishBatch();
			return true;
		}

		private static string StripMarkup(string text)
		{
			text = Regex.Replace(text, "<.*?>", string.Empty);
			return text.Replace("<", string.Empty).Replace(">", string.Empty).Trim();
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
