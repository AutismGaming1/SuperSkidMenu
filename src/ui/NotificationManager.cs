using System;
using System.Collections.Generic;
using UnityEngine;

namespace PalladiumMenu.ui
{
	internal class NotificationManager : MonoBehaviour
	{
		private readonly List<Notification> notifications = new List<Notification>();
		public bool DisableNotifications { get; set; } = false;

		public static Vector2 BoxSize
		{
			get { return new Vector2(350, 92) * MainUI.scale; }
		}

		public static Vector2 LiteBoxSize
		{
			get { return new Vector2(310, 74) * MainUI.scale; }
		}

		public static float BoxGap
		{
			get { return (Styles.liteMode ? 6 : 10) * MainUI.scale; }
		}

		public static float BoxMargin
		{
			get { return (Styles.liteMode ? 12 : 16) * MainUI.scale; }
		}

		private static Vector2 CurrentBoxSize
		{
			get { return Styles.liteMode ? LiteBoxSize : BoxSize; }
		}

		public void Update()
		{
			int notificationCount = Math.Min(GetMaxNotifications(), notifications.Count);

			for(int i = 0; i < notificationCount; i++)
			{
				Notification notification = notifications[i];
				notification.lifetime += Time.unscaledDeltaTime;

				if(notification.HasExpired)
				{
					notifications.RemoveAt(i);

					// Since we removed an element from the notifications list, we have to decrement both the current notification index
					// and the max notifications to avoid errors from accessing outside the list length
					i--;
					notificationCount--;
					continue;
				}
			}
		}

		public void OnGUI()
		{
			if(DisableNotifications) return;

			Styles.ApplySkin();

			int notificationCount = Math.Min(GetMaxNotifications(), notifications.Count);

			for(byte i = 0; i < notificationCount; i++)
			{
				if(Styles.liteMode)
				{
					RenderNotificationLite(i, notifications[i]);
				}
				else
				{
					RenderNotification(i, notifications[i]);
				}
			}
		}

		// Flat, animation-free notification used by Lite GUI mode
		private void RenderNotificationLite(byte position, Notification notification)
		{
			float s = MainUI.scale;
			Vector2 boxSize = LiteBoxSize;

			float boxX = Screen.width - boxSize.x - BoxMargin;
			float boxY = Screen.height - BoxMargin - boxSize.y - position * (boxSize.y + BoxGap);
			Rect cardRect = new Rect(boxX, boxY, boxSize.x, boxSize.y);

			GUI.Box(cardRect, GUIContent.none, LiteStyles.NotificationCard);
			GUI.Box(new Rect(boxX, boxY, 3 * s, boxSize.y), GUIContent.none, LiteStyles.NotificationStripe);

			GUI.Label(new Rect(boxX + 12 * s, boxY + 6 * s, boxSize.x - 20 * s, 18 * s), notification.title, LiteStyles.NotificationTitle);
			GUI.Label(new Rect(boxX + 12 * s, boxY + 23 * s, boxSize.x - 20 * s, 37 * s), notification.message, LiteStyles.NotificationMessage);

			Rect trackRect = new Rect(boxX + 12 * s, boxY + boxSize.y - 9 * s, boxSize.x - 24 * s, 3 * s);
			GUI.Box(trackRect, GUIContent.none, LiteStyles.ProgressTrack);

			float progress = Mathf.Clamp01(1f - notification.lifetime / Mathf.Max(0.01f, notification.ttl));
			if(progress > 0f)
			{
				GUI.Box(new Rect(trackRect.x, trackRect.y, trackRect.width * progress, trackRect.height), GUIContent.none, LiteStyles.ProgressFill);
			}
		}

		private void RenderNotification(byte position, Notification notification)
		{
			float s = MainUI.scale;
			Vector2 boxSize = BoxSize;

			float fadeIn = Mathf.Clamp01(notification.lifetime / 0.18f);
			float fadeOut = Mathf.Clamp01((notification.ttl - notification.lifetime) / 0.35f);
			float alpha = Mathf.Min(fadeIn, fadeOut);
			float slideIn = 1f - fadeIn;
			float slide = slideIn * slideIn * 28f * s;

			float boxX = Screen.width - boxSize.x - BoxMargin + slide;
			float boxY = Screen.height - BoxMargin - boxSize.y - position * (boxSize.y + BoxGap);
			Rect cardRect = new Rect(boxX, boxY, boxSize.x, boxSize.y);

			Color oldColor = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, alpha);

			GUI.Box(cardRect, GUIContent.none, Styles.NotificationCard);

			// Accent stripe
			Rect stripeRect = new Rect(boxX + 12 * s, boxY + 13 * s, 4 * s, boxSize.y - 26 * s);
			GUI.Box(stripeRect, GUIContent.none, Styles.NotificationStripe);

			// Title + message
			Rect titleRect = new Rect(boxX + 25 * s, boxY + 11 * s, boxSize.x - 39 * s, 19 * s);
			GUI.Label(titleRect, notification.title, Styles.NotificationTitle);

			Rect messageRect = new Rect(boxX + 25 * s, boxY + 31 * s, boxSize.x - 39 * s, 41 * s);
			GUI.Label(messageRect, notification.message, Styles.NotificationMessage);

			// Lifetime progress bar
			Rect trackRect = new Rect(boxX + 25 * s, boxY + boxSize.y - 17 * s, boxSize.x - 50 * s, 4 * s);
			GUI.Box(trackRect, GUIContent.none, Styles.ProgressTrack);

			float progress = Mathf.Clamp01(1f - notification.lifetime / Mathf.Max(0.01f, notification.ttl));
			if(progress > 0f)
			{
				Rect fillRect = new Rect(trackRect.x, trackRect.y, trackRect.width * progress, trackRect.height);
				GUI.Box(fillRect, GUIContent.none, Styles.ProgressFill);
			}

			GUI.color = oldColor;
		}

		public int GetMaxNotifications()
		{
			Vector2 boxSize = CurrentBoxSize;
			float gap = BoxGap;
			float margin = BoxMargin;
			float availableHeight = Mathf.Max(boxSize.y + gap, Screen.height - 2f * margin);
			return Mathf.Max(1, (int)(availableHeight / (boxSize.y + gap)));
		}

		// The time to live value for a notification should be five seconds if it's a success message, and ten seconds if it's a failure message
		public void Send(string title, string message, float ttl = 10)
		{
			PalladiumMenuPlugin.Log.LogMessage($"[Notification] [{title}] {message}");

			if(DisableNotifications) return;

			Notification notification = new Notification(title, message, ttl);
			notifications.Add(notification);
		}

		public void ClearNotifications()
		{
			notifications.Clear();
		}
	}
}
