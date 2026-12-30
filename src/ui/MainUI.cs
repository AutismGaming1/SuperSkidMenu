using InnerNet;
using SuperSkidMenu.ui.sections;
using System;
using UnityEngine;

namespace SuperSkidMenu.ui
{
	public class MainUI : MonoBehaviour
	{
		// Current window
		public KeyCode menuKey = KeyCode.Insert;
		public bool visible = false;
		public static float scale = 1.0f;

		private bool mobileInitialized = false;
		private int lastScreenWidth = -1;
		private int lastScreenHeight = -1;
		private float lastTouchToggle = -10f;
		private const float MobileToggleCooldown = 0.6f;

		public static bool MobilePlatform
		{
			get { return Application.platform == RuntimePlatform.Android; }
		}

		private bool isDragging = false;
		private Vector2 mouseDelta = new Vector2();

		public static Vector2 windowPosition = new Vector2(240, 90);

		public static Vector2 WindowSize
		{
			get { return (Styles.liteMode ? new Vector2(640, 520) : new Vector2(780, 560)) * scale; }
		}

		// UI Header
		public static Vector2 HeaderSize
		{
			get { return new Vector2(WindowSize.x, (Styles.liteMode ? 38 : 64) * scale); }
		}

		public static Vector2 HeaderPosition
		{
			get { return new Vector2(windowPosition.x, windowPosition.y); }
		}

		// UI Footer
		public static Vector2 FooterSize
		{
			get { return new Vector2(WindowSize.x, (Styles.liteMode ? 20 : 28) * scale); }
		}

		public static Vector2 FooterPosition
		{
			get { return new Vector2(windowPosition.x, windowPosition.y + WindowSize.y - FooterSize.y); }
		}

		// Sidebar (full mode only; Lite mode uses a compact two-row tab strip under the header)
		public static float SidebarMargin
		{
			get { return (Styles.liteMode ? 8 : 12) * scale; }
		}

		public static float SidebarWidth
		{
			get { return (Styles.liteMode ? 0 : 152) * scale; }
		}

		public static float LiteTabStripHeight
		{
			get { return 56 * scale; }
		}

		public static Vector2 SidebarPosition
		{
			get { return new Vector2(windowPosition.x + SidebarMargin, HeaderPosition.y + HeaderSize.y + 2 * scale); }
		}

		public static Vector2 SidebarSize
		{
			get { return new Vector2(SidebarWidth, WindowSize.y - HeaderSize.y - FooterSize.y - 4 * scale); }
		}

		// Feature pane (right side in full mode, full width below the tab strip in Lite mode)
		public static Vector2 FeaturePanePosition
		{
			get
			{
				if(Styles.liteMode)
				{
					return new Vector2(HeaderPosition.x + SidebarMargin, HeaderPosition.y + HeaderSize.y + LiteTabStripHeight + 4 * scale);
				}
				return new Vector2(SidebarPosition.x + SidebarWidth + 12 * scale, HeaderPosition.y + HeaderSize.y);
			}
		}

		public static Vector2 FeaturePaneSize
		{
			get
			{
				if(Styles.liteMode)
				{
					float height = WindowSize.y - HeaderSize.y - FooterSize.y - LiteTabStripHeight - 4 * scale;
					return new Vector2(WindowSize.x - SidebarMargin * 2, height);
				}
				return new Vector2(WindowSize.x - (SidebarMargin + SidebarWidth + 12 * scale) - SidebarMargin, WindowSize.y - HeaderSize.y - FooterSize.y);
			}
		}

		public static float SectionHeaderHeight
		{
			get { return (Styles.liteMode ? 36 : 60) * scale; }
		}

		// Content area below the section header; used by section layouts and PlayersSection
		public static Vector2 ContentPosition
		{
			get { return new Vector2(FeaturePanePosition.x, FeaturePanePosition.y + SectionHeaderHeight); }
		}

		public static Vector2 ContentSize
		{
			get { return new Vector2(FeaturePaneSize.x, FeaturePaneSize.y - SectionHeaderHeight); }
		}

		// UI Section Pane (kept for compatibility with older layout helpers)
		public static Vector2 SectionListSize
		{
			get { return SidebarSize; }
		}

		public static Vector2 SectionListPosition
		{
			get { return SidebarPosition; }
		}

		public static Vector2 SectionButtonSize
		{
			get { return new Vector2(SidebarWidth - 16 * scale, 27 * scale); }
		}

		private readonly Section[] sections =
		{
			new GeneralSection(),
			new SelfSection(),
			new TrollSection(),
			new SabotageSection(),
			new HostSection(),
			new RolesSection(),
			new PlayersSection(),
			new MovementSection(),
			new VisualSection(),
			new ChatSection(),
			new ProtectionsSection(),
			new AnticheatSection(),
			new SpooferSection(),
			new MenuSection()
		};

		public byte activeTab = 0;

		public void Update()
		{
			InitializeMobileUI();

			if(MobilePlatform)
			{
				if(Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
				{
					lastScreenWidth = Screen.width;
					lastScreenHeight = Screen.height;
					ApplyMobileLayout(false);
				}

				HandleMobileInput();
			}

			Event currentEvent = Event.current;
			if(currentEvent == null) return;

			// Input::GetKeyDown(KeyCodes.Insert) returns true if you press the dedicated Insert key, but not the numpad Insert key
			// so we have to rely on Event.current here
			if(currentEvent.type == EventType.KeyDown && currentEvent.keyCode == menuKey)
			{
				ToggleVisibility();
			}

			// Tool to test the notifications system
			if(Input.GetKeyDown(KeyCode.F6))
			{
				System.Random random = new System.Random();
				SuperSkidMenuPlugin.notifications.Send("Test", $"The quick brown fox jumps over the lazy dog. {random.Next(0, 100)}");
			}

			if(!visible) return;

			// Arrow keys move the caret while a text input is focused, so only change sections otherwise
			if(!Controls.IsTextInputFocused)
			{
				// Handle changing the current section through arrow keys
				if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
				{
					int offset = Input.GetKeyDown(KeyCode.UpArrow) ? -1 : 1;

					SetActiveTab((byte)Math.Clamp(activeTab + offset, 0, sections.Length - 1));
				}

				if(Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.PageDown))
				{
					int offset = Input.GetKeyDown(KeyCode.PageUp) ? -1 : 1;

					sections[activeTab].HandleSubsectionMove(offset);
				}
			}

			HandleBoxMovement();
		}

		private void InitializeMobileUI()
		{
			if(mobileInitialized) return;
			mobileInitialized = true;

			// Desktop builds keep the original behavior (hidden until Insert is pressed).
			// On Android there is no Insert key, so the menu opens automatically, is scaled
			// for phone screens and can be toggled back with a 3-finger tap or the floating S button.
			if(!MobilePlatform) return;

			visible = true;
			lastScreenWidth = Screen.width;
			lastScreenHeight = Screen.height;
			ApplyMobileLayout(true);
		}

		private void ApplyMobileLayout(bool centerWindow)
		{
			scale = Mathf.Clamp(Screen.height / 720f, 0.85f, 2.0f);

			if(centerWindow)
			{
				windowPosition = new Vector2(
					Mathf.Max(10f, (Screen.width - WindowSize.x) * 0.5f),
					Mathf.Max(10f, (Screen.height - WindowSize.y) * 0.5f)
				);
			}
			else
			{
				// Keep the window on screen after a resolution change.
				windowPosition.x = Mathf.Clamp(windowPosition.x, 0f, Mathf.Max(0f, Screen.width - WindowSize.x));
				windowPosition.y = Mathf.Clamp(windowPosition.y, 0f, Mathf.Max(0f, Screen.height - WindowSize.y));
			}
		}

		private void HandleMobileInput()
		{
			// Three-finger tap toggles the menu (works while the menu is hidden too).
			if(Input.touchCount >= 3 && Time.unscaledTime - lastTouchToggle >= MobileToggleCooldown)
			{
				for(int i = 0; i < Input.touchCount; i++)
				{
					if(Input.GetTouch(i).phase == TouchPhase.Began)
					{
						lastTouchToggle = Time.unscaledTime;
						ToggleVisibility();
						return;
					}
				}
			}

			if(!visible || Input.touchCount != 1) return;

			Touch touch = Input.GetTouch(0);
			if(touch.phase != TouchPhase.Moved) return;

			// Drag vertically inside the feature pane to scroll the active section.
			// Horizontal-dominant drags are left alone so sliders keep working.
			if(Mathf.Abs(touch.deltaPosition.y) <= Mathf.Abs(touch.deltaPosition.x)) return;

			Vector2 guiPos = new Vector2(touch.position.x, Screen.height - touch.position.y);
			bool inFeaturePane =
				guiPos.x >= ContentPosition.x &&
				guiPos.x <= ContentPosition.x + ContentSize.x &&
				guiPos.y >= ContentPosition.y &&
				guiPos.y <= ContentPosition.y + ContentSize.y;

			if(!inFeaturePane) return;

			Section section = sections[activeTab];
			if(!section.UseScrollView) return;
			section.scrollVector.y = Mathf.Clamp(section.scrollVector.y + touch.deltaPosition.y * 1.1f, 0f, 100000f);
		}

		public void ToggleVisibility()
		{
			visible = !visible;

			if(!visible)
			{
				Controls.ClearTextInputFocus();
			}
		}

		private void SetActiveTab(byte tab)
		{
			if(activeTab == tab) return;

			activeTab = tab;
			Controls.ClearTextInputFocus();
			sections[activeTab].scrollVector = Vector2.zero;
		}

		public void OnGUI()
		{
			// https://docs.unity3d.com/6000.3/Documentation/Manual/GUIScriptingGuide.html
			if(!visible && !MobilePlatform) return;

			Styles.ApplySkin();

			// Floating S button is always available on Android (both when the menu is
			// open and when it is hidden), so users never depend on a keyboard shortcut.
			if(MobilePlatform)
			{
				float buttonSize = Mathf.Clamp(Screen.height * 0.075f, 52f, 84f);
				Rect buttonRect = new Rect(18f, 18f, buttonSize, buttonSize);
				if(GUI.Button(buttonRect, "S", Styles.FloatingButton))
				{
					ToggleVisibility();
				}

				if(!visible) return;
			}

			// Keep the window on screen if the UI scale or Lite/Full mode changed its size
			windowPosition.x = Mathf.Clamp(windowPosition.x, 0f, Mathf.Max(0f, Screen.width - WindowSize.x));
			windowPosition.y = Mathf.Clamp(windowPosition.y, 0f, Mathf.Max(0f, Screen.height - WindowSize.y));

			float s = scale;
			Rect windowRect = new Rect(windowPosition.x, windowPosition.y, WindowSize.x, WindowSize.y);

			if(Styles.liteMode)
			{
				// Lite mode: no shadow, no gradients, no rounded textures
				GUI.Box(windowRect, GUIContent.none, LiteStyles.Window);
				RenderLiteHeader(windowRect, s);
				RenderLiteTabs(s);
				RenderLiteFooter();
			}
			else
			{
				// Soft drop shadow + main window
				GUI.Box(new Rect(windowRect.x - 2 * s, windowRect.y + 6 * s, windowRect.width + 4 * s, windowRect.height + 2 * s), GUIContent.none, Styles.WindowShadow);
				GUI.Box(windowRect, GUIContent.none, Styles.Window);
				RenderHeader(windowRect, s);
				RenderSidebar();
				RenderFooter();
			}

			Section section = sections[activeTab];
			RenderSectionHeader(section, s);

			GUILayout.BeginArea(new Rect(ContentPosition.x, ContentPosition.y, ContentSize.x, ContentSize.y));
			if(section.UseScrollView)
			{
				section.scrollVector = GUILayout.BeginScrollView(section.scrollVector);
				GUILayout.Space((Styles.liteMode ? 1 : 2) * s);
				section.Render();
				GUILayout.Space((Styles.liteMode ? 6 : 10) * s);
				GUILayout.EndScrollView();
			}
			else
			{
				section.Render();
			}
			GUILayout.EndArea();
		}

		// ---------------------------------------------------------------------
		// Lite mode rendering (flat, compact, minimal draw calls)
		// ---------------------------------------------------------------------

		private void RenderLiteHeader(Rect windowRect, float s)
		{
			float headerHeight = HeaderSize.y;
			GUI.Box(new Rect(windowRect.x, windowRect.y, windowRect.width, headerHeight), GUIContent.none, LiteStyles.LiteHeader);

			GUI.Label(new Rect(windowRect.x + 12 * s, windowRect.y, 300 * s, headerHeight), MyPluginInfo.PLUGIN_NAME, LiteStyles.LiteHeaderText);

			float closeSize = 24 * s;
			Rect closeRect = new Rect(windowRect.xMax - 8 * s - closeSize, windowRect.y + (headerHeight - closeSize) * 0.5f, closeSize, closeSize);
			if(GUI.Button(closeRect, "×", LiteStyles.LiteCloseButton))
			{
				ToggleVisibility();
				return;
			}

			string status;
			if(PlayerControl.LocalPlayer == null || AmongUsClient.Instance == null)
			{
				status = "LITE · MAIN MENU";
			}
			else
			{
				bool host = AmongUsClient.Instance.AmHost;
				bool inRound = AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Started;
				status = $"LITE · v{MyPluginInfo.PLUGIN_VERSION} · {(host ? "HOST" : "CLIENT")} · {(inRound ? "IN GAME" : "LOBBY")}";
			}

			GUI.Label(new Rect(windowRect.x + 320 * s, windowRect.y, windowRect.width - 320 * s - closeSize - 16 * s, headerHeight), status, LiteStyles.LiteHeaderStatus);
		}

		private void RenderLiteTabs(float s)
		{
			float stripX = windowPosition.x + SidebarMargin;
			float stripY = windowPosition.y + HeaderSize.y + 4 * s;
			float stripWidth = WindowSize.x - SidebarMargin * 2;

			const int columns = 7;
			int rows = Mathf.CeilToInt(sections.Length / (float)columns);
			float gap = 3 * s;
			float tabHeight = 22 * s;
			float tabWidth = (stripWidth - gap * (columns - 1)) / columns;

			for(byte i = 0; i < sections.Length; i++)
			{
				int row = i / columns;
				int col = i % columns;
				Rect tabRect = new Rect(stripX + col * (tabWidth + gap), stripY + row * (tabHeight + gap), tabWidth, tabHeight);
				GUIStyle style = activeTab == i ? LiteStyles.TabActive : LiteStyles.TabInactive;

				if(GUI.Button(tabRect, sections[i].name, style))
				{
					SetActiveTab(i);
				}
			}

			float lineY = stripY + rows * tabHeight + (rows - 1) * gap + 4 * s;
			GUI.Box(new Rect(stripX, lineY, stripWidth, 1 * s), GUIContent.none, LiteStyles.Divider);
		}

		private void RenderLiteFooter()
		{
			float s = scale;
			Rect footer = new Rect(FooterPosition.x, FooterPosition.y, FooterSize.x, FooterSize.y);
			GUI.Box(footer, GUIContent.none, LiteStyles.Footer);

			string hint = MobilePlatform ? "S button / 3-finger tap · toggle menu" : $"{menuKey} · toggle menu";
			GUI.Label(new Rect(footer.x, footer.y, footer.width * 0.55f, footer.height), "LITE · " + hint, LiteStyles.FooterText);
			GUI.Label(new Rect(footer.x + footer.width * 0.45f, footer.y, footer.width * 0.55f, footer.height), "config: " + SuperSkidMenuPlugin.config.currentConfig, LiteStyles.FooterTextRight);
		}

		private void RenderHeader(Rect windowRect, float s)
		{
			float headerHeight = HeaderSize.y;

			// Brand mark
			Rect markRect = new Rect(windowRect.x + 18 * s, windowRect.y + 15 * s, 34 * s, 34 * s);
			GUI.Box(markRect, GUIContent.none, Styles.BrandMark);
			GUI.Label(markRect, "S", Styles.BrandMarkText);

			// Title + version pill + subtitle
			string title = MyPluginInfo.PLUGIN_NAME;
			GUIStyle titleStyle = Styles.BrandTitle;
			float titleX = markRect.xMax + 10 * s;
			float titleY = windowRect.y + 11 * s;
			float titleWidth = Mathf.Min(titleStyle.CalcSize(new GUIContent(title)).x, 250 * s);
			GUI.Label(new Rect(titleX, titleY, titleWidth, 26 * s), title, titleStyle);

			string versionText = $"v{MyPluginInfo.PLUGIN_VERSION}";
			GUIStyle versionStyle = Styles.PillAccent;
			float versionWidth = versionStyle.CalcSize(new GUIContent(versionText)).x;
			float versionX = Mathf.Min(titleX + titleWidth + 8 * s, windowRect.x + windowRect.width - 220 * s);
			GUI.Label(new Rect(versionX, titleY + 3 * s, versionWidth, 20 * s), versionText, versionStyle);
			GUI.Label(new Rect(titleX, titleY + 25 * s, 300 * s, 16 * s), "Among Us mod menu  ·  BepInEx / IL2CPP", Styles.BrandSubtitle);

			// Close / hide button
			float buttonSize = 28 * s;
			Rect closeRect = new Rect(windowRect.xMax - 18 * s - buttonSize, windowRect.y + (headerHeight - buttonSize) * 0.5f, buttonSize, buttonSize);
			if(GUI.Button(closeRect, "×", Styles.HeaderButton))
			{
				ToggleVisibility();
				return;
			}

			// Live status pills, right to left
			float pillX = closeRect.x - 10 * s;
			float pillHeight = 22 * s;
			float pillY = windowRect.y + (headerHeight - pillHeight) * 0.5f;

			bool inGame = PlayerControl.LocalPlayer != null && AmongUsClient.Instance != null;
			if(!inGame)
			{
				pillX = DrawPill(pillX, pillY, pillHeight, "MAIN MENU", Styles.PillMuted, s);
				pillX = DrawPill(pillX, pillY, pillHeight, "NOT CONNECTED", Styles.PillNeutral, s);
			}
			else
			{
				bool host = AmongUsClient.Instance.AmHost;
				bool inRound = AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Started;

				pillX = DrawPill(pillX, pillY, pillHeight, inRound ? "IN GAME" : "LOBBY", Styles.PillNeutral, s);
				pillX = DrawPill(pillX, pillY, pillHeight, host ? "HOST" : "CLIENT", host ? Styles.PillAccent : Styles.PillMuted, s);
			}

			// Header separator
			GUI.Box(new Rect(windowRect.x + 16 * s, windowRect.y + headerHeight - 1 * s, windowRect.width - 32 * s, 1 * s), GUIContent.none, Styles.Divider);
		}

		private static float DrawPill(float rightX, float y, float height, string text, GUIStyle style, float s)
		{
			float width = style.CalcSize(new GUIContent(text)).x;
			float x = rightX - width;
			GUI.Label(new Rect(x, y, width, height), text, style);
			return x - 6 * s;
		}

		private void RenderSidebar()
		{
			float s = scale;
			Rect sidebarRect = new Rect(SidebarPosition.x, SidebarPosition.y, SidebarSize.x, SidebarSize.y);
			GUI.Box(sidebarRect, GUIContent.none, Styles.Sidebar);

			float tabX = sidebarRect.x + 8 * s;
			float tabY = sidebarRect.y + 10 * s;
			float tabWidth = sidebarRect.width - 16 * s;
			float tabHeight = 27 * s;
			float tabGap = 3 * s;

			for(byte i = 0; i < sections.Length; i++)
			{
				Rect tabRect = new Rect(tabX, tabY + i * (tabHeight + tabGap), tabWidth, tabHeight);
				GUIStyle style = activeTab == i ? Styles.TabActive : Styles.TabInactive;

				if(GUI.Button(tabRect, sections[i].name, style))
				{
					SetActiveTab(i);
				}
			}

			int totalTabs = sections.Length;
			Rect hintRect = new Rect(sidebarRect.x + 12 * s, sidebarRect.yMax - 30 * s, sidebarRect.width - 24 * s, 20 * s);
			GUI.Label(hintRect, $"{totalTabs} sections  ·  ↑↓ to switch", Styles.LabelMuted);
		}

		private void RenderFooter()
		{
			float s = scale;
			Rect footer = new Rect(FooterPosition.x, FooterPosition.y, FooterSize.x, FooterSize.y);

			GUI.Box(new Rect(footer.x + 16 * s, footer.y, footer.width - 32 * s, 1 * s), GUIContent.none, Styles.Divider);

			GUIStyle style = Styles.LabelMuted;
			style.wordWrap = false;
			style.alignment = TextAnchor.MiddleLeft;
			style.clipping = TextClipping.Clip;

			string hint = MobilePlatform ? "S button / 3-finger tap  ·  toggle menu" : $"{menuKey}  ·  toggle menu";
			GUI.Label(new Rect(footer.x + 20 * s, footer.y + 4 * s, footer.width * 0.55f, footer.height - 4 * s), hint, style);

			GUIStyle rightStyle = new GUIStyle(style);
			rightStyle.alignment = TextAnchor.MiddleRight;
			string configText = $"config: {SuperSkidMenuPlugin.config.currentConfig}";
			GUI.Label(new Rect(footer.x + footer.width * 0.4f, footer.y + 4 * s, footer.width * 0.6f - 20 * s, footer.height - 4 * s), configText, rightStyle);
		}

		private void RenderSectionHeader(Section section, float s)
		{
			if(Styles.liteMode)
			{
				GUI.Box(new Rect(FeaturePanePosition.x, FeaturePanePosition.y + 3 * s, 3 * s, 16 * s), GUIContent.none, LiteStyles.AccentBar);

				float liteTextX = FeaturePanePosition.x + 9 * s;
				float liteTextWidth = FeaturePaneSize.x - 9 * s;
				GUI.Label(new Rect(liteTextX, FeaturePanePosition.y + 1 * s, liteTextWidth, 20 * s), section.name, LiteStyles.SectionTitle);

				if(!string.IsNullOrEmpty(section.description))
				{
					GUI.Label(new Rect(liteTextX, FeaturePanePosition.y + 20 * s, liteTextWidth, 14 * s), section.description, LiteStyles.SectionDescription);
				}
				return;
			}

			Rect accentRect = new Rect(FeaturePanePosition.x, FeaturePanePosition.y + 9 * s, 4 * s, 24 * s);
			GUI.Box(accentRect, GUIContent.none, Styles.AccentBar);

			float textX = accentRect.xMax + 10 * s;
			float textWidth = FeaturePaneSize.x - (textX - FeaturePanePosition.x);
			GUI.Label(new Rect(textX, FeaturePanePosition.y + 4 * s, textWidth, 32 * s), section.name, Styles.SectionTitle);

			if(!string.IsNullOrEmpty(section.description))
			{
				GUI.Label(new Rect(textX, FeaturePanePosition.y + 34 * s, textWidth, 20 * s), section.description, Styles.SectionDescription);
			}
		}

		private void HandleBoxMovement()
		{
			// https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Event.html
			Event currentEvent = Event.current;
			Vector2 mousePos = currentEvent.mousePosition;

			switch(currentEvent.type)
			{
				// I tried using currentEvent.delta to get the delta between the last mouse position and the current one,
				// however I noticed it would 'skip' quite frequently resulting in the window box not properly lining up where it should actually be dragged
				case EventType.MouseDown:
					// Only the title bar drags the window. This keeps touch scrolling and
					// slider dragging inside the feature pane from moving the whole menu.
					if(!IsInHeader(mousePos)) break;

					isDragging = true;
					mouseDelta = currentEvent.mousePosition - windowPosition;
					break;

				case EventType.MouseDrag:
					if(!isDragging) break;

					windowPosition.x = Mathf.Clamp(mousePos.x - mouseDelta.x, 0f, Mathf.Max(0f, Screen.width - WindowSize.x));
					windowPosition.y = Mathf.Clamp(mousePos.y - mouseDelta.y, 0f, Mathf.Max(0f, Screen.height - WindowSize.y));
					break;

				case EventType.MouseUp:
					isDragging = false;
					break;
			}
		}

		private bool IsInHeader(Vector2 mousePos)
		{
			return
				mousePos.x >= windowPosition.x &&
				mousePos.x <= (windowPosition.x + WindowSize.x) &&
				mousePos.y >= windowPosition.y &&
				mousePos.y <= (windowPosition.y + HeaderSize.y);
		}

		public void OnDestroy()
		{
			Styles.ClearCache();
		}

		public class MainUIConfig
		{
			public KeyCode MenuKey { get; set; }
			public Styles.UIColors PrimaryColor { get; set; }
			public float MenuOpacity { get; set; }
			public float UiScale { get; set; }
			public bool DisableNotifications { get; set; }
			public bool LiteMode { get; set; }
		}

		public MainUIConfig GetConfigData()
		{
			return new MainUIConfig
			{
				MenuKey = menuKey,
				PrimaryColor = Styles.primaryColor,
				MenuOpacity = Styles.menuOpacity,
				UiScale = scale,
				DisableNotifications = SuperSkidMenuPlugin.notifications.DisableNotifications,
				LiteMode = Styles.liteMode
			};
		}

		public void LoadConfigData(MainUIConfig configData)
		{
			if(configData == null) return;

			if(configData.MenuKey != KeyCode.None)
			{
				SuperSkidMenuPlugin.mainUI.menuKey = configData.MenuKey;
			}

			Styles.primaryColor = (Styles.UIColors)Math.Clamp((int)configData.PrimaryColor, 0, Styles.ColorValues.Count - 1);
			Styles.menuOpacity = Mathf.Clamp(configData.MenuOpacity, 0.0f, 1.0f);
			scale = Mathf.Clamp(configData.UiScale, 0.5f, 2.0f);
			SuperSkidMenuPlugin.notifications.DisableNotifications = configData.DisableNotifications;
			Styles.SetLiteMode(configData.LiteMode);
		}
	}
}
