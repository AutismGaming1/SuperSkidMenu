using AmongUs.GameOptions;
using HydraMenu.assets;
using HydraMenu.features;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HydraMenu.ui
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
			feature.Enabled = GUILayout.Toggle(feature.Enabled, label);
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
			GUILayout.Box(displayText, focused ? Styles.TextInputFocused : Styles.TextInput, GUILayout.ExpandWidth(true), GUILayout.Height(22 * MainUI.scale));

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
			GUIStyle toggle = new GUIStyle(GUI.skin.toggle);
			// We do not want the toggle to appear as enabled if selectedPlayer and currentPlayer are both null
			bool isCurrentSelection = selectedPlayer != null && selectedPlayer == feature.GetTarget();

			if(isCurrentSelection)
			{
				toggle.normal = toggle.onNormal;
				toggle.active = toggle.onActive;
				toggle.hover = toggle.onHover;
			}

			// The GUILayout::Toggle function always returns the current state of the toggle
			// It is possible to determine when the toggle is changed, however it requires messy hacks involving getters and setters
			// Using a GUILayout.Button disguised as a toggle that triggers only when the button is pressed is more practical here
			if(GUILayout.Button(label, toggle))
			{
				feature.SetTarget(isCurrentSelection ? null : selectedPlayer);
			}
		}

		public static void PlayerSpecificToggle(string label, IMultiPlayerSpecificToggle feature, PlayerControl selectedPlayer)
		{
			GUIStyle toggle = new GUIStyle(GUI.skin.toggle);
			bool isSelected = selectedPlayer != null && feature.IsTarget(selectedPlayer);

			if(isSelected)
			{
				toggle.normal = toggle.onNormal;
				toggle.active = toggle.onActive;
				toggle.hover = toggle.onHover;
			}

			// The GUILayout::Toggle function always returns the current state of the toggle
			// It is possible to determine when the toggle is changed, however it requires messy hacks involving getters and setters
			// Using a GUILayout.Button disguised as a toggle that triggers only when the button is pressed is more practical here
			if(GUILayout.Button(label, toggle) && selectedPlayer != null)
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
			GUIStyle toggle = new GUIStyle(GUI.skin.toggle);
			bool enabled = feature.IsGlobal();

			if(enabled)
			{
				toggle.normal = toggle.onNormal;
				toggle.active = toggle.onActive;
				toggle.hover = toggle.onHover;
			}

			if(GUILayout.Button(label, toggle))
			{
				feature.SetGlobal(!enabled);
			}
		}

		public static void DrawCrewmateColorBox(Rect rect, NetworkedPlayerInfo player)
		{
			string colorName = Utilities.GetPlayerColor(player);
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