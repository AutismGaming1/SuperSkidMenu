using SuperSkidMenu.network;
using UnityEngine;

namespace SuperSkidMenu.ui.sections
{
	internal class ChatSection : Section
	{
		private struct EmojiEntry
		{
			public readonly string Emoji;
			public readonly string Label;

			public EmojiEntry(string emoji, string label)
			{
				Emoji = emoji;
				Label = label;
			}
		}

		// These are the emoji faces present in Among Us' built-in EmojiOne sprite asset,
		// so they render properly in chat for every player in the lobby.
		private static readonly EmojiEntry[] Emojis =
		{
			new EmojiEntry("😀", "Grin"),
			new EmojiEntry("😁", "Beam"),
			new EmojiEntry("😂", "Laugh"),
			new EmojiEntry("🤣", "ROFL"),
			new EmojiEntry("😃", "Happy"),
			new EmojiEntry("😄", "Joy"),
			new EmojiEntry("😅", "Sweat"),
			new EmojiEntry("😆", "XD"),
			new EmojiEntry("😉", "Wink"),
			new EmojiEntry("😊", "Smile"),
			new EmojiEntry("😋", "Yum"),
			new EmojiEntry("😍", "Heart Eyes"),
			new EmojiEntry("😎", "Cool"),
			new EmojiEntry("☺", "Relaxed"),
			new EmojiEntry("☹", "Frown")
		};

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
					SendToChat(Emojis[i].Emoji);
				}

				if(i % columns == columns - 1 || i == Emojis.Length - 1)
				{
					GUILayout.EndHorizontal();
				}
			}
			Controls.EndCard();

			Controls.BeginCard("Custom Message", "Send any text to the lobby chat, including emojis copied from your emoji keyboard.");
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

			BatchedMessage batch = new BatchedMessage();
			batch.QueueSendChat(PlayerControl.LocalPlayer, text);
			batch.FinishBatch();
			return true;
		}
	}
}
