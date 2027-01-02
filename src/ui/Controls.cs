using AmongUs.GameOptions;
using PalladiumMenu.assets;
using PalladiumMenu.features;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PalladiumMenu.ui
{
	internal class Controls
	{
		public enum PlayerColors
		{
			Red,
			Blue,
			Green,
			Pink,
			Orange,
			Yellow,
			Black,
			White,
			Purple,
			Brown,
			Cyan,
			Lime,
			Maroon,
			Rose,
			Banana,
			Gray,
			Tan,
			Coral,
			Fortegreen
		}

		public static void FeatureToggle(IFeature feature, string label)
		{
			feature.Enabled = Toggle(feature.Enabled, label);
		}

		// Returns the new value of a toggle row
		public static bool Toggle(bool value, string label)
		{
			return ToggleRow(label, value) ? !value : value;
		}

		// Draws a full-width toggle row with a switch indicator on the right.
		// Returns true when the row was clicked.
		public static bool ToggleRow(string label, bool isOn)
		{
			if(Styles.liteMode) return ToggleRowLite(label, isOn);

			float scale = MainUI.scale;
			float height = 27f * scale;
			Rect rect = GUILayoutUtility.GetRect(1f, height, GUILayout.ExpandWidth(true), GUILayout.Height(height));

			Event currentEvent = Event.current;
			bool hover = currentEvent != null && rect.Contains(currentEvent.mousePosition);

			bool clicked = GUI.Button(rect, GUIContent.none, Styles.Plain);

			GUIStyle background = isOn
				? (hover ? Styles.ToggleRowOnHover : Styles.ToggleRowOn)
				: (hover ? Styles.ToggleRowOffHover : Styles.ToggleRowOff);
			GUI.Box(rect, GUIContent.none, background);

			float pillWidth = 36f * scale;
			float pillHeight = 17f * scale;
			float padding = 11f * scale;

			Rect labelRect = new Rect(rect.x + padding, rect.y, rect.width - pillWidth - padding * 2f - 8f * scale, rect.height);
			GUI.Label(labelRect, label, isOn ? Styles.ToggleLabelOn : Styles.ToggleLabelOff);

			Rect pillRect = new Rect(rect.xMax - pillWidth - 9f * scale, rect.y + (rect.height - pillHeight) * 0.5f, pillWidth, pillHeight);
			GUI.Label(pillRect, isOn ? "ON" : "OFF", isOn ? Styles.TogglePillOn : Styles.TogglePillOff);

			GUILayout.Space(3f * scale);
			return clicked;
		}

		// Flat, cached variant for Lite GUI mode: no rounded pill textures, just a flat row and ON/OFF text
		private static bool ToggleRowLite(string label, bool isOn)
		{
			float scale = MainUI.scale;
			float height = 24f * scale;
			Rect rect = GUILayoutUtility.GetRect(1f, height, GUILayout.ExpandWidth(true), GUILayout.Height(height));

			Event currentEvent = Event.current;
			bool hover = currentEvent != null && rect.Contains(currentEvent.mousePosition);

			bool clicked = GUI.Button(rect, GUIContent.none, LiteStyles.Plain);

			GUIStyle background = isOn
				? (hover ? LiteStyles.ToggleRowOnHover : LiteStyles.ToggleRowOn)
				: (hover ? LiteStyles.ToggleRowOffHover : LiteStyles.ToggleRowOff);
			GUI.Box(rect, GUIContent.none, background);

			float stateWidth = 40f * scale;
			Rect labelRect = new Rect(rect.x + 9f * scale, rect.y, rect.width - stateWidth - 16f * scale, rect.height);
			GUI.Label(labelRect, label, isOn ? LiteStyles.ToggleLabelOn : LiteStyles.ToggleLabelOff);

			Rect stateRect = new Rect(rect.xMax - stateWidth, rect.y, stateWidth, rect.height);
			GUI.Label(stateRect, isOn ? "ON" : "OFF", isOn ? LiteStyles.ToggleStateOn : LiteStyles.ToggleStateOff);

			GUILayout.Space(2f * scale);
			return clicked;
		}

		public static bool PrimaryButton(string label, params GUILayoutOption[] options)
		{
			return GUILayout.Button(label, Styles.liteMode ? LiteStyles.PrimaryButton : Styles.PrimaryButton, options);
		}

		public static void BeginCard(string title = null, string subtitle = null)
		{
			float scale = MainUI.scale;
			bool lite = Styles.liteMode;
			GUIStyle cardStyle = lite ? LiteStyles.Card : Styles.Card;
			GUIStyle titleStyle = lite ? LiteStyles.CardTitle : Styles.CardTitle;
			GUIStyle subtitleStyle = lite ? LiteStyles.CardSubtitle : Styles.CardSubtitle;
			GUIStyle barStyle = lite ? LiteStyles.AccentBar : Styles.AccentBar;

			GUILayout.BeginVertical(cardStyle);

			if(!string.IsNullOrEmpty(title))
			{
				GUILayout.BeginHorizontal();
				GUILayout.Box(GUIContent.none, barStyle, GUILayout.Width(4f * scale), GUILayout.Height((lite ? 16f : 18f) * scale));
				GUILayout.Space((lite ? 6f : 8f) * scale);
				GUILayout.Label(title, titleStyle, GUILayout.Height((lite ? 18f : 20f) * scale));
				GUILayout.EndHorizontal();
			}

			if(!string.IsNullOrEmpty(subtitle))
			{
				GUILayout.Space((lite ? 2f : 3f) * scale);
				GUILayout.Label(subtitle, subtitleStyle);
			}

			if(!string.IsNullOrEmpty(title) || !string.IsNullOrEmpty(subtitle))
			{
				GUILayout.Space((lite ? 5f : 8f) * scale);
			}
		}

		public static void EndCard()
		{
			GUILayout.EndVertical();
		}

		public static void Subheader(string text)
		{
			bool lite = Styles.liteMode;
			GUILayout.Space((lite ? 5f : 8f) * MainUI.scale);
			GUILayout.Label(text, lite ? LiteStyles.Subheader : Styles.Subheader);
			GUILayout.Space((lite ? 1f : 2f) * MainUI.scale);
		}

		public static void Divider()
		{
			GUILayout.Space(5f * MainUI.scale);
			GUILayout.Box(GUIContent.none, Styles.liteMode ? LiteStyles.Divider : Styles.Divider, GUILayout.ExpandWidth(true), GUILayout.Height(1f));
			GUILayout.Space(5f * MainUI.scale);
		}

		private static string focusedTextInput = null;
		private static int textInputCaret = 0;

		public static bool IsTextInputFocused
		{
			get { return focusedTextInput != null; }
		}

		public static void ClearTextInputFocus()
		{
			focusedTextInput = null;
		}

		// Unity's IMGUI text fields are stripped in the current Among Us IL2CPP build (the desktop
		// event handler throws NotSupportedException), so this implements a text field using
		// controls that are actually present in the game: a box to draw it and Event.current for input
		public static string TextInput(string id, string text, int maxLength = 32)
		{
			text ??= string.Empty;
			int caret = Mathf.Clamp(textInputCaret, 0, text.Length);
			bool focused = focusedTextInput == id;

			string displayText = focused ? text.Insert(caret, "|") : text;
			GUILayout.Box(displayText, focused ? Styles.TextInputFocused : Styles.TextInput, GUILayout.ExpandWidth(true), GUILayout.Height((Styles.liteMode ? 24f : 28f) * MainUI.scale));

			Rect fieldRect = GUILayoutUtility.GetLastRect();
			Event currentEvent = Event.current;
			if(currentEvent == null) return text;

			switch(currentEvent.type)
			{
				case EventType.MouseDown:
					if(fieldRect.Contains(currentEvent.mousePosition))
					{
						focusedTextInput = id;
						textInputCaret = text.Length;
						currentEvent.Use();
					}
					else if(focused)
					{
						focusedTextInput = null;
						textInputCaret = 0;
					}
					break;

				case EventType.KeyDown:
					if(!focused) break;

					switch(currentEvent.keyCode)
					{
						case KeyCode.Escape:
						case KeyCode.Return:
						case KeyCode.KeypadEnter:
							focusedTextInput = null;
							currentEvent.Use();
							break;

						case KeyCode.Backspace:
							if(caret > 0)
							{
								text = text.Remove(caret - 1, 1);
								caret--;
							}
							textInputCaret = caret;
							currentEvent.Use();
							break;

						case KeyCode.Delete:
							if(caret < text.Length)
							{
								text = text.Remove(caret, 1);
							}
							textInputCaret = caret;
							currentEvent.Use();
							break;

						case KeyCode.LeftArrow:
							textInputCaret = Mathf.Max(0, caret - 1);
							currentEvent.Use();
							break;

						case KeyCode.RightArrow:
							textInputCaret = Mathf.Min(text.Length, caret + 1);
							currentEvent.Use();
							break;

						case KeyCode.Home:
							textInputCaret = 0;
							currentEvent.Use();
							break;

						case KeyCode.End:
							textInputCaret = text.Length;
							currentEvent.Use();
							break;

						default:
							if((currentEvent.control || currentEvent.command) && currentEvent.keyCode == KeyCode.V)
							{
								string clipboard = GUIUtility.systemCopyBuffer;
								if(!string.IsNullOrEmpty(clipboard))
								{
									foreach(char clipboardChar in clipboard)
									{
										if(text.Length >= maxLength) break;
										if(char.IsControl(clipboardChar)) continue;

										text = text.Insert(caret, clipboardChar.ToString());
										caret++;
									}
								}
								textInputCaret = caret;
								currentEvent.Use();
								break;
							}

							char character = currentEvent.character;
							if(character != '\0' && !char.IsControl(character) && text.Length < maxLength)
							{
								text = text.Insert(caret, character.ToString());
								textInputCaret = caret + 1;
								currentEvent.Use();
							}
							break;
					}
					break;
			}

			return text;
		}

		public static T HorizontalArraySlider<T>(T[] array, T currentValue)
		{
			int index = Array.IndexOf(array, currentValue);

			int newValue = (int)GUILayout.HorizontalSlider(index, 0, array.Length - 1);

			return array[newValue];
		}

		public static T HorizontalListSlider<T>(List<T> list, T currentValue)
		{
			int index = list.IndexOf(currentValue);

			int newValue = (int)GUILayout.HorizontalSlider(index, 0, list.Count - 1);

			return list[newValue];
		}

		public static TKey HorizontalListSlider<TKey, TValue>(SortedList<TKey, TValue> list, TKey currentValue)
		{
			int index = list.IndexOfKey(currentValue);

			int newIndex = (int)GUILayout.HorizontalSlider(index, 0, list.Count - 1);

			return list.Keys[newIndex];
		}

		public static RoleTypes HorizontalRoleSlider(RoleTypes currentRole)
		{
			return HorizontalListSlider(GameAssets.RolesList, currentRole);
		}

		public static PlayerColors HorizontalColorSlider(PlayerColors currentColor)
		{
			return (PlayerColors)GUILayout.HorizontalSlider((int)currentColor, 0, Palette.ColorNames.Length);
		}

		public static int HorizontalVentSlider(SortedList<int, string> vents, int currentVent)
		{
			// Reset current vent if it is out ouf bounds
			// SortedList::Contains is a O(log n) operation
			// Since all vent IDs are (currently) contiguous, we can just check the id of the first key and the total number of vents to check if an item exists with O(1) time complexity
			int firstKey = vents.Keys.First();
			if(currentVent < firstKey || currentVent >= vents.Count) currentVent = firstKey;

			return (int)GUILayout.HorizontalSlider(currentVent, firstKey, vents.Count - 1);
		}

		public static void PlayerSpecificToggle(string label, IPlayerSpecificToggle feature, PlayerControl selectedPlayer)
		{
			bool isCurrentSelection = selectedPlayer != null && selectedPlayer == feature.GetTarget();

			if(ToggleRow(label, isCurrentSelection))
			{
				feature.SetTarget(isCurrentSelection ? null : selectedPlayer);
			}
		}

		public static void PlayerSpecificToggle(string label, IMultiPlayerSpecificToggle feature, PlayerControl selectedPlayer)
		{
			bool isSelected = selectedPlayer != null && feature.IsTarget(selectedPlayer);

			if(ToggleRow(label, isSelected) && selectedPlayer != null)
			{
				if(!isSelected)
				{
					feature.AddTarget(selectedPlayer);
				}
				else
				{
					feature.RemoveTarget(selectedPlayer);
				}
			}
		}

		public static void GlobalPlayerSpecificToggle(string label, IGlobalPlayerToggle feature)
		{
			bool enabled = feature.IsGlobal();

			if(ToggleRow(label, enabled))
			{
				feature.SetGlobal(!enabled);
			}
		}

		public static void DrawCrewmateColorBox(Rect rect, NetworkedPlayerInfo player)
		{
			string colorName = Utilities.GetPlayerColor(player);
			if(Styles.liteMode)
			{
				// 1x1 flat textures can't carry a border, so draw a thin frame behind the swatch
				float border = Mathf.Max(1f, MainUI.scale);
				GUI.Box(new Rect(rect.x - border, rect.y - border, rect.width + border * 2f, rect.height + border * 2f), "", LiteStyles.ColorBoxFrame);
			}
			GUI.Box(rect, "", Styles.CreateCrewmateColorBox(colorName, colorName != "Fortegreen" ? player.Color : Color.black));
		}

		public static void DrawButtonCell<TKey, TValue>(Dictionary<TKey, TValue> buttons, Action<TValue> action, int columnsPerRow)
		{
			int currentColumn = 0;

			foreach((TKey key, TValue value) in buttons)
			{
				if(currentColumn == 0)
				{
					GUILayout.BeginHorizontal();
				}

				if(GUILayout.Button(key.ToString()))
				{
					action(value);
				}

				currentColumn++;
				if(currentColumn == columnsPerRow)
				{
					GUILayout.EndHorizontal();
					currentColumn = 0;
				}
			}

			// If the amount of buttons does not divide into the amount of columns per row then we won't be ending the horizontal layout
			// so we check if we need to end it here
			if(currentColumn != 0)
			{
				GUILayout.EndHorizontal();
			}
		}
	}
}
