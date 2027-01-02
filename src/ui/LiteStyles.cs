using System.Collections.Generic;
using UnityEngine;

namespace PalladiumMenu.ui
{
	// Flat, cached styles for Lite GUI mode. Everything here is built once per theme/scale change and
	// uses 1x1 solid textures instead of rounded 9-sliced gradients, so opening the menu on weaker PCs
	// doesn't allocate or draw nearly as much.
	internal static class LiteStyles
	{
		private static readonly Color LiteBg = Hex(0x0C111C);
		private static readonly Color LitePanel = Hex(0x111827);
		private static readonly Color LitePanelAlt = Hex(0x162033);
		private static readonly Color LiteControl = Hex(0x1C2739);
		private static readonly Color LiteControlHover = Hex(0x27364F);
		private static readonly Color LiteField = Hex(0x090D16);

		private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
		private static readonly Dictionary<string, GUIStyle> ColorBoxes = new Dictionary<string, GUIStyle>();

		private static bool _built = false;
		private static int _builtColor = -1;
		private static float _builtOpacity = -1f;
		private static float _builtScale = -1f;
		// Kept as a liveness probe: if a scene load unloads runtime textures, this becomes null
		// and Ensure() rebuilds the flat styles instead of rendering invisible backgrounds.
		private static Texture2D _sentinel;

		private static GUIStyle _plain, _label, _button, _primaryButton, _sliderTrack, _sliderThumb, _scrollTrack, _scrollThumb;
		private static GUIStyle _labelStrong, _labelMuted, _labelAccent, _subheader, _sectionTitle, _sectionDescription;
		private static GUIStyle _card, _cardTitle, _cardSubtitle, _divider, _accentBar;
		private static GUIStyle _tabActive, _tabInactive;
		private static GUIStyle _toggleOn, _toggleOnHover, _toggleOff, _toggleOffHover, _toggleLabelOn, _toggleLabelOff, _toggleStateOn, _toggleStateOff;
		private static GUIStyle _textInput, _textInputFocused;
		private static GUIStyle _playerBox, _playerBoxActive, _mainBox, _colorBoxFrame;
		private static GUIStyle _window, _liteHeader, _liteHeaderText, _liteHeaderStatus, _liteCloseButton, _footer, _footerText, _footerTextRight, _floatingButton;
		private static GUIStyle _notifCard, _notifStripe, _notifTitle, _notifMessage, _progressTrack, _progressFill;

		private static float S
		{
			get { return MainUI.scale; }
		}

		private static Color Accent
		{
			get { return Styles.Accent; }
		}

		private static Color Hex(uint rgb)
		{
			return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
		}

		private static Color A(Color color, float alpha)
		{
			return new Color(color.r, color.g, color.b, alpha);
		}

		private static float O(float alpha)
		{
			return Mathf.Clamp01(alpha * Styles.menuOpacity);
		}

		private static RectOffset RO(int left, int right, int top, int bottom)
		{
			RectOffset offset = new RectOffset();
			offset.left = left;
			offset.right = right;
			offset.top = top;
			offset.bottom = bottom;
			return offset;
		}

		private static Texture2D Flat(string name, Color color)
		{
			string key = $"{name}_{(int)(color.r * 255f)}_{(int)(color.g * 255f)}_{(int)(color.b * 255f)}_{(int)(color.a * 255f)}";
			if(Textures.TryGetValue(key, out Texture2D texture) && texture != null) return texture;

			texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
			texture.name = "Lite_" + name;
			texture.hideFlags = HideFlags.HideAndDontSave;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.filterMode = FilterMode.Point;
			texture.SetPixel(0, 0, color);
			texture.Apply();
			Textures[key] = texture;
			return texture;
		}

		private static GUIStyle Make(Texture2D background, Color textColor, int fontSize, TextAnchor alignment, bool bold = false, bool wrap = false, bool rich = false, bool clip = false, int pl = 0, int pr = 0, int pt = 0, int pb = 0, int ml = 0, int mr = 0, int mt = 0, int mb = 0)
		{
			GUIStyle style = new GUIStyle();
			if(background != null) style.normal.background = background;
			style.normal.textColor = textColor;
			style.fontSize = Mathf.Max(8, fontSize);
			style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
			style.alignment = alignment;
			style.wordWrap = wrap;
			style.richText = rich;
			style.clipping = clip ? TextClipping.Clip : TextClipping.Overflow;
			style.border = RO(0, 0, 0, 0);
			style.padding = RO(pl, pr, pt, pb);
			style.margin = RO(ml, mr, mt, mb);
			return style;
		}

		private static void SetHover(GUIStyle style, Color background, Color textColor)
		{
			style.hover.background = Flat("hover_" + style.normal.background.name, background);
			style.hover.textColor = textColor;
			style.focused.background = style.hover.background;
			style.focused.textColor = textColor;
		}

		private static void SetActive(GUIStyle style, Color background, Color textColor)
		{
			style.active.background = Flat("active_" + style.normal.background.name, background);
			style.active.textColor = textColor;
		}

		public static void Clear()
		{
			_built = false;
			_sentinel = null;
			foreach(Texture2D texture in Textures.Values)
			{
				if(texture != null) Object.Destroy(texture);
			}
			Textures.Clear();
			ColorBoxes.Clear();
		}

		public static void Ensure()
		{
			// A destroyed texture makes Unity's object compare equal to null, so this also
			// catches textures unloaded on a scene change even if _built wasn't reset.
			if(_built
				&& _sentinel != null
				&& _builtColor == (int)Styles.primaryColor
				&& Mathf.Abs(_builtOpacity - Styles.menuOpacity) < 0.001f
				&& Mathf.Abs(_builtScale - MainUI.scale) < 0.001f) return;

			// Drop the previous flat textures before rebuilding so changing theme/opacity/scale
			// never accumulates temporary 1x1 textures.
			if(_built) Clear();

			_built = true;
			_builtColor = (int)Styles.primaryColor;
			_builtOpacity = Styles.menuOpacity;
			_builtScale = MainUI.scale;
			Build();
		}

		private static void Build()
		{
			float s = S;
			Color accent = Accent;
			Color text = Styles.TextPrimary;
			Color text2 = Styles.TextSecondary;
			Color muted = Styles.TextMuted;
			Color dark = Styles.TextDark;

			int fs = Mathf.Max(9, (int)(11 * s));
			int small = Mathf.Max(8, (int)(10 * s));
			int btnPadX = (int)(10 * s);
			int btnPadY = (int)(5 * s);
			int gap = (int)(2 * s);

			_plain = Make(null, Color.white, small, TextAnchor.MiddleLeft, clip: true);

			_label = Make(null, text2, fs, TextAnchor.UpperLeft, wrap: true, rich: true);
			_labelStrong = Make(null, text, fs, TextAnchor.UpperLeft, clip: true);
			_labelMuted = Make(null, muted, small, TextAnchor.UpperLeft, wrap: true, rich: true);
			_labelAccent = Make(null, accent, fs, TextAnchor.UpperLeft, bold: true, clip: true, rich: true);
			_subheader = Make(null, text, Mathf.Max(10, (int)(12 * s)), TextAnchor.MiddleLeft, bold: true, clip: true, rich: true);
			_sectionTitle = Make(null, text, Mathf.Max(12, (int)(16 * s)), TextAnchor.MiddleLeft, bold: true, clip: true);
			_sectionDescription = Make(null, muted, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleLeft, clip: true, rich: true);

			_button = Make(Flat("btn", A(LiteControl, O(1f))), text, fs, TextAnchor.MiddleCenter, rich: true, clip: true, pl: btnPadX, pr: btnPadX, pt: btnPadY, pb: btnPadY, ml: gap, mr: gap, mt: gap, mb: gap);
			SetHover(_button, A(LiteControlHover, O(1f)), Color.white);
			SetActive(_button, accent, dark);

			_primaryButton = Make(Flat("pbtn", accent), dark, fs, TextAnchor.MiddleCenter, bold: true, rich: true, clip: true, pl: btnPadX, pr: btnPadX, pt: btnPadY, pb: btnPadY, ml: gap, mr: gap, mt: gap, mb: gap);
			SetHover(_primaryButton, Color.Lerp(accent, Color.white, 0.22f), dark);
			SetActive(_primaryButton, Color.Lerp(accent, Color.black, 0.18f), dark);

			_sliderTrack = Make(Flat("track", A(LiteField, O(1f))), text2, 9, TextAnchor.MiddleLeft);
			_sliderTrack.fixedHeight = Mathf.Max(8f, 12f * s);

			_sliderThumb = Make(Flat("thumb", accent), dark, 9, TextAnchor.MiddleCenter);
			_sliderThumb.fixedWidth = Mathf.Max(6f, 8f * s);
			_sliderThumb.fixedHeight = Mathf.Max(12f, 16f * s);
			_sliderThumb.hover.background = Flat("thumb_h", Color.Lerp(accent, Color.white, 0.25f));
			_sliderThumb.active.background = Flat("thumb_a", Color.Lerp(accent, Color.black, 0.15f));

			_scrollTrack = Make(Flat("scroll_t", A(Color.white, 0.05f)), text2, 9, TextAnchor.MiddleCenter);
			_scrollTrack.fixedWidth = Mathf.Max(6f, 8f * s);
			_scrollThumb = Make(Flat("scroll_b", A(LiteControlHover, O(1f))), text2, 9, TextAnchor.MiddleCenter);
			_scrollThumb.fixedWidth = Mathf.Max(6f, 8f * s);
			_scrollThumb.hover.background = Flat("scroll_bh", Color.Lerp(LiteControlHover, accent, 0.4f));

			_card = Make(Flat("card", A(LitePanel, O(1f))), text2, fs, TextAnchor.UpperLeft);
			_card.padding = RO((int)(10 * s), (int)(10 * s), (int)(8 * s), (int)(8 * s));
			_card.margin = RO(0, 0, (int)(2 * s), (int)(6 * s));
			_cardTitle = Make(null, text, Mathf.Max(10, (int)(12.5f * s)), TextAnchor.MiddleLeft, bold: true, clip: true, rich: true);
			_cardSubtitle = Make(null, muted, small, TextAnchor.UpperLeft, wrap: true, rich: true);

			_divider = Make(Flat("div", A(Color.white, 0.07f)), text2, 9, TextAnchor.MiddleCenter);
			_divider.fixedHeight = 1f;
			_accentBar = Make(Flat("abar", accent), dark, 9, TextAnchor.MiddleCenter);

			_tabActive = Make(Flat("tab_a", accent), dark, Mathf.Max(9, (int)(10.5f * s)), TextAnchor.MiddleCenter, bold: true, clip: true, pl: (int)(4 * s), pr: (int)(4 * s));
			_tabActive.hover.background = _tabActive.normal.background;
			_tabActive.hover.textColor = dark;
			_tabActive.active.background = _tabActive.normal.background;
			_tabActive.active.textColor = dark;
			_tabActive.focused.background = _tabActive.normal.background;
			_tabActive.focused.textColor = dark;

			_tabInactive = Make(Flat("tab_i", A(LiteControl, O(1f))), text2, Mathf.Max(9, (int)(10.5f * s)), TextAnchor.MiddleCenter, clip: true, pl: (int)(4 * s), pr: (int)(4 * s));
			SetHover(_tabInactive, A(LiteControlHover, O(1f)), text);
			SetActive(_tabInactive, A(LiteControlHover, O(1f)), text);

			_toggleOn = Make(Flat("tog_on", A(accent, O(0.20f))), text, fs, TextAnchor.MiddleLeft);
			_toggleOnHover = Make(Flat("tog_on_h", A(accent, O(0.30f))), text, fs, TextAnchor.MiddleLeft);
			_toggleOff = Make(Flat("tog_off", A(LitePanelAlt, O(1f))), text2, fs, TextAnchor.MiddleLeft);
			_toggleOffHover = Make(Flat("tog_off_h", A(LiteControl, O(1f))), text, fs, TextAnchor.MiddleLeft);
			_toggleLabelOn = Make(null, text, fs, TextAnchor.MiddleLeft, clip: true, rich: true);
			_toggleLabelOff = Make(null, text2, fs, TextAnchor.MiddleLeft, clip: true, rich: true);
			_toggleStateOn = Make(null, accent, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleRight, bold: true, clip: true, pr: (int)(10 * s));
			_toggleStateOff = Make(null, muted, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleRight, bold: true, clip: true, pr: (int)(10 * s));

			_textInput = Make(Flat("input", A(LiteField, O(1f))), text, fs, TextAnchor.MiddleLeft, clip: true, pl: (int)(8 * s), pr: (int)(8 * s));
			_textInputFocused = Make(Flat("input_f", Color.Lerp(LiteField, accent, 0.22f)), Color.white, fs, TextAnchor.MiddleLeft, clip: true, pl: (int)(8 * s), pr: (int)(8 * s));

			_playerBox = Make(null, text2, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleLeft, rich: true, clip: true, pl: (int)(30 * s), pr: (int)(3 * s));
			_playerBox.hover.textColor = text;
			_playerBox.active.textColor = text;
			_playerBoxActive = Make(Flat("plr_a", accent), dark, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleLeft, bold: true, rich: true, clip: true, pl: (int)(30 * s), pr: (int)(3 * s));
			_playerBoxActive.hover.background = _playerBoxActive.normal.background;
			_playerBoxActive.hover.textColor = dark;
			_playerBoxActive.active.background = _playerBoxActive.normal.background;
			_playerBoxActive.active.textColor = dark;
			_mainBox = Make(Flat("panel", A(LitePanel, O(1f))), text2, fs, TextAnchor.UpperLeft);
			_colorBoxFrame = Make(Flat("color_frame", A(Color.white, 0.28f)), Color.white, 9, TextAnchor.MiddleCenter);

			_window = Make(Flat("win", A(LiteBg, O(1f))), text, fs, TextAnchor.UpperLeft);
			_liteHeader = Make(Flat("lhead", accent), dark, fs, TextAnchor.MiddleLeft);
			_liteHeaderText = Make(null, dark, Mathf.Max(12, (int)(15 * s)), TextAnchor.MiddleLeft, bold: true, clip: true);
			_liteHeaderStatus = Make(null, A(dark, 0.85f), Mathf.Max(8, (int)(10 * s)), TextAnchor.MiddleRight, bold: true, clip: true, pr: (int)(6 * s));
			_liteCloseButton = Make(Flat("lclose", A(dark, 0.86f)), text, Mathf.Max(12, (int)(15 * s)), TextAnchor.MiddleCenter, bold: true);
			SetHover(_liteCloseButton, Color.Lerp(dark, Color.white, 0.15f), text);
			SetActive(_liteCloseButton, Color.Lerp(dark, Color.white, 0.10f), text);
			_footer = Make(Flat("footer", A(LiteField, O(1f))), muted, small, TextAnchor.MiddleLeft);
			_footerText = Make(null, muted, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleLeft, clip: true, pl: (int)(8 * s));
			_footerTextRight = Make(null, muted, Mathf.Max(8, (int)(9.5f * s)), TextAnchor.MiddleRight, clip: true, pr: (int)(8 * s));

			_floatingButton = Make(Flat("float", accent), dark, Mathf.Max(16, (int)(24 * s)), TextAnchor.MiddleCenter, bold: true);
			SetHover(_floatingButton, Color.Lerp(accent, Color.white, 0.22f), dark);
			SetActive(_floatingButton, Color.Lerp(accent, Color.black, 0.15f), dark);

			_notifCard = Make(Flat("ncard", A(LitePanel, O(1f))), text2, small, TextAnchor.UpperLeft);
			_notifStripe = Make(Flat("nstripe", accent), dark, 9, TextAnchor.MiddleCenter);
			_notifTitle = Make(null, text, Mathf.Max(9, (int)(11.5f * s)), TextAnchor.MiddleLeft, bold: true, clip: true);
			_notifMessage = Make(null, text2, Mathf.Max(8, (int)(10 * s)), TextAnchor.UpperLeft, wrap: true, clip: true);
			_progressTrack = Make(Flat("ptrack", A(Color.white, 0.08f)), text2, 8, TextAnchor.MiddleCenter);
			_progressFill = Make(Flat("pfill", accent), text2, 8, TextAnchor.MiddleCenter);
			_sentinel = _window.normal.background;
		}

		public static GUIStyle GetColorBox(string colorName, Color color)
		{
			Ensure();
			if(ColorBoxes.TryGetValue(colorName, out GUIStyle style) && style != null) return style;

			style = Make(Flat("color_" + colorName, color), Color.black, 9, TextAnchor.MiddleCenter);
			ColorBoxes[colorName] = style;
			return style;
		}

		public static GUIStyle Plain { get { Ensure(); return _plain; } }
		public static GUIStyle Label { get { Ensure(); return _label; } }
		public static GUIStyle Button { get { Ensure(); return _button; } }
		public static GUIStyle PrimaryButton { get { Ensure(); return _primaryButton; } }
		public static GUIStyle SliderTrack { get { Ensure(); return _sliderTrack; } }
		public static GUIStyle SliderThumb { get { Ensure(); return _sliderThumb; } }
		public static GUIStyle ScrollbarTrack { get { Ensure(); return _scrollTrack; } }
		public static GUIStyle ScrollbarThumb { get { Ensure(); return _scrollThumb; } }
		public static GUIStyle LabelStrong { get { Ensure(); return _labelStrong; } }
		public static GUIStyle LabelMuted { get { Ensure(); return _labelMuted; } }
		public static GUIStyle LabelAccent { get { Ensure(); return _labelAccent; } }
		public static GUIStyle Subheader { get { Ensure(); return _subheader; } }
		public static GUIStyle SectionTitle { get { Ensure(); return _sectionTitle; } }
		public static GUIStyle SectionDescription { get { Ensure(); return _sectionDescription; } }
		public static GUIStyle Card { get { Ensure(); return _card; } }
		public static GUIStyle CardTitle { get { Ensure(); return _cardTitle; } }
		public static GUIStyle CardSubtitle { get { Ensure(); return _cardSubtitle; } }
		public static GUIStyle Divider { get { Ensure(); return _divider; } }
		public static GUIStyle AccentBar { get { Ensure(); return _accentBar; } }
		public static GUIStyle TabActive { get { Ensure(); return _tabActive; } }
		public static GUIStyle TabInactive { get { Ensure(); return _tabInactive; } }
		public static GUIStyle ToggleRowOn { get { Ensure(); return _toggleOn; } }
		public static GUIStyle ToggleRowOnHover { get { Ensure(); return _toggleOnHover; } }
		public static GUIStyle ToggleRowOff { get { Ensure(); return _toggleOff; } }
		public static GUIStyle ToggleRowOffHover { get { Ensure(); return _toggleOffHover; } }
		public static GUIStyle ToggleLabelOn { get { Ensure(); return _toggleLabelOn; } }
		public static GUIStyle ToggleLabelOff { get { Ensure(); return _toggleLabelOff; } }
		public static GUIStyle ToggleStateOn { get { Ensure(); return _toggleStateOn; } }
		public static GUIStyle ToggleStateOff { get { Ensure(); return _toggleStateOff; } }
		public static GUIStyle TextInput { get { Ensure(); return _textInput; } }
		public static GUIStyle TextInputFocused { get { Ensure(); return _textInputFocused; } }
		public static GUIStyle PlayerBox { get { Ensure(); return _playerBox; } }
		public static GUIStyle PlayerBoxActive { get { Ensure(); return _playerBoxActive; } }
		public static GUIStyle MainBox { get { Ensure(); return _mainBox; } }
		public static GUIStyle ColorBoxFrame { get { Ensure(); return _colorBoxFrame; } }
		public static GUIStyle Window { get { Ensure(); return _window; } }
		public static GUIStyle LiteHeader { get { Ensure(); return _liteHeader; } }
		public static GUIStyle LiteHeaderText { get { Ensure(); return _liteHeaderText; } }
		public static GUIStyle LiteHeaderStatus { get { Ensure(); return _liteHeaderStatus; } }
		public static GUIStyle LiteCloseButton { get { Ensure(); return _liteCloseButton; } }
		public static GUIStyle Footer { get { Ensure(); return _footer; } }
		public static GUIStyle FooterText { get { Ensure(); return _footerText; } }
		public static GUIStyle FooterTextRight { get { Ensure(); return _footerTextRight; } }
		public static GUIStyle FloatingButton { get { Ensure(); return _floatingButton; } }
		public static GUIStyle NotificationCard { get { Ensure(); return _notifCard; } }
		public static GUIStyle NotificationStripe { get { Ensure(); return _notifStripe; } }
		public static GUIStyle NotificationTitle { get { Ensure(); return _notifTitle; } }
		public static GUIStyle NotificationMessage { get { Ensure(); return _notifMessage; } }
		public static GUIStyle ProgressTrack { get { Ensure(); return _progressTrack; } }
		public static GUIStyle ProgressFill { get { Ensure(); return _progressFill; } }
	}
}
