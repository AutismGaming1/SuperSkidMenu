using System.Collections.Generic;
using UnityEngine;

namespace SuperSkidMenu.ui
{
	public class Styles
	{
		public enum UIColors
		{
			Cyan,
			Violet,
			Magenta,
			Lime,
			Amber,
			Crimson,
			Ice
		}

		public static Dictionary<UIColors, Color> ColorValues = new Dictionary<UIColors, Color>()
		{
			{ UIColors.Cyan, Hex(0x22D3EE) },
			{ UIColors.Violet, Hex(0x8B5CF6) },
			{ UIColors.Magenta, Hex(0xF472B6) },
			{ UIColors.Lime, Hex(0xA3E635) },
			{ UIColors.Amber, Hex(0xFBBF24) },
			{ UIColors.Crimson, Hex(0xFB7185) },
			{ UIColors.Ice, Hex(0xE2E8F0) }
		};

		public static float menuOpacity = 0.92f;
		public static UIColors primaryColor = UIColors.Cyan;
		// Lite GUI mode: flat, compact and fully cached styles for weaker PCs
		public static bool liteMode = false;

		public static void SetLiteMode(bool value)
		{
			if(liteMode == value) return;
			liteMode = value;
			ClearCache();
		}

		public static readonly Color BgTop = Hex(0x162033);
		public static readonly Color BgBottom = Hex(0x0A0F19);
		public static readonly Color PanelFill = Hex(0x101827);
		public static readonly Color CardFill = Hex(0x131C2D);
		public static readonly Color CardBorder = Hex(0x2A3A55);
		public static readonly Color FieldFill = Hex(0x0D1523);
		public static readonly Color ButtonFill = Hex(0x1B273B);
		public static readonly Color ButtonBorder = Hex(0x334763);
		public static readonly Color TextPrimary = Hex(0xF8FAFC);
		public static readonly Color TextSecondary = Hex(0xB8C5DA);
		public static readonly Color TextMuted = Hex(0x7A8CA8);
		public static readonly Color TextDark = Hex(0x06121C);
		public static readonly Color Success = Hex(0x34D399);
		public static readonly Color Warning = Hex(0xFBBF24);
		public static readonly Color Danger = Hex(0xF87171);

		private const int RoundedTextureSize = 32;

		public static Color Accent
		{
			get { return ColorValues[primaryColor]; }
		}

		private static float S
		{
			get { return MainUI.scale; }
		}

		private static string ThemeKey
		{
			get { return $"{(int)primaryColor}_{menuOpacity:F3}"; }
		}

		private static Color Hex(uint rgb)
		{
			return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
		}

		private static Color A(Color color, float alpha)
		{
			return new Color(color.r, color.g, color.b, alpha);
		}

		// Surface alpha follows the configured menu opacity so the whole window fades together
		private static float O(float alpha)
		{
			return Mathf.Clamp01(alpha * menuOpacity);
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

		// ---------------------------------------------------------------------
		// Runtime skin (applies to plain GUILayout.Button / Label / Slider calls)
		// ---------------------------------------------------------------------

		public static void ApplySkin()
		{
			GUISkin skin = GUI.skin;
			if(skin == null) return;

			if(liteMode)
			{
				LiteStyles.Ensure();
				skin.label = LiteStyles.Label;
				skin.button = LiteStyles.Button;
				skin.box = LiteStyles.Plain;
				skin.scrollView = LiteStyles.Plain;
				skin.horizontalSlider = LiteStyles.SliderTrack;
				skin.horizontalSliderThumb = LiteStyles.SliderThumb;
				skin.verticalScrollbar = LiteStyles.ScrollbarTrack;
				skin.verticalScrollbarThumb = LiteStyles.ScrollbarThumb;
				skin.verticalScrollbarUpButton = LiteStyles.Plain;
				skin.verticalScrollbarDownButton = LiteStyles.Plain;
				return;
			}

			skin.label = Label;
			skin.button = Button;
			skin.box = Plain;
			skin.scrollView = Plain;
			skin.horizontalSlider = SliderTrack;
			skin.horizontalSliderThumb = SliderThumb;
			skin.verticalScrollbar = ScrollbarTrack;
			skin.verticalScrollbarThumb = ScrollbarThumb;
			skin.verticalScrollbarUpButton = Plain;
			skin.verticalScrollbarDownButton = Plain;
		}

		public static GUIStyle Plain
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = null;
				style.hover.background = null;
				style.active.background = null;
				style.focused.background = null;
				style.border = RO(0, 0, 0, 0);
				style.margin = RO(0, 0, 0, 0);
				style.padding = RO(0, 0, 0, 0);
				return style;
			}
		}

		public static GUIStyle Label
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(9, (int)(12 * S));
				style.normal.textColor = TextSecondary;
				style.wordWrap = true;
				style.richText = true;
				style.alignment = TextAnchor.UpperLeft;
				style.padding = RO(0, 0, 0, 0);
				return style;
			}
		}

		public static GUIStyle Button
		{
			get
			{
				Color accent = Accent;
				Texture2D normal = Rounded("btn_normal", A(ButtonFill, O(0.96f)), A(Color.Lerp(ButtonFill, BgBottom, 0.35f), O(0.96f)), A(ButtonBorder, O(0.95f)), 8f, 1f);
				Texture2D hover = Rounded("btn_hover", A(Color.Lerp(ButtonFill, accent, 0.20f), O(0.98f)), A(Color.Lerp(ButtonFill, accent, 0.10f), O(0.98f)), A(accent, 0.9f), 8f, 1f);
				Texture2D active = Rounded("btn_active", Color.Lerp(accent, Color.white, 0.12f), accent, accent, 8f, 1f);

				GUIStyle style = new GUIStyle();
				style.normal.background = normal;
				style.hover.background = hover;
				style.active.background = active;
				style.focused.background = hover;
				style.onNormal.background = active;
				style.onHover.background = hover;
				style.onActive.background = active;
				style.onFocused.background = hover;

				style.normal.textColor = TextPrimary;
				style.hover.textColor = Color.white;
				style.active.textColor = TextDark;
				style.focused.textColor = Color.white;
				style.onNormal.textColor = TextDark;
				style.onHover.textColor = TextDark;
				style.onActive.textColor = TextDark;
				style.onFocused.textColor = TextDark;

				style.border = RO(8, 8, 8, 8);
				style.margin = RO((int)(2 * S), (int)(2 * S), (int)(2 * S), (int)(2 * S));
				style.padding = RO((int)(12 * S), (int)(12 * S), (int)(6 * S), (int)(6 * S));
				style.fontSize = Mathf.Max(10, (int)(12 * S));
				style.alignment = TextAnchor.MiddleCenter;
				style.richText = true;
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle PrimaryButton
		{
			get
			{
				Color accent = Accent;
				Texture2D normal = Rounded("primary_normal", Color.Lerp(accent, Color.white, 0.16f), Color.Lerp(accent, Color.black, 0.10f), A(Color.white, O(0.22f)), 8f, 1f);
				Texture2D hover = Rounded("primary_hover", Color.Lerp(accent, Color.white, 0.30f), Color.Lerp(accent, Color.white, 0.08f), A(Color.white, O(0.40f)), 8f, 1f);
				Texture2D active = Rounded("primary_active", Color.Lerp(accent, Color.black, 0.14f), Color.Lerp(accent, Color.black, 0.24f), accent, 8f, 1f);

				GUIStyle style = new GUIStyle();
				style.normal.background = normal;
				style.hover.background = hover;
				style.active.background = active;
				style.focused.background = hover;
				style.normal.textColor = TextDark;
				style.hover.textColor = TextDark;
				style.active.textColor = TextDark;
				style.focused.textColor = TextDark;
				style.fontStyle = FontStyle.Bold;
				style.border = RO(8, 8, 8, 8);
				style.margin = RO((int)(2 * S), (int)(2 * S), (int)(2 * S), (int)(2 * S));
				style.padding = RO((int)(12 * S), (int)(12 * S), (int)(6 * S), (int)(6 * S));
				style.fontSize = Mathf.Max(10, (int)(12 * S));
				style.alignment = TextAnchor.MiddleCenter;
				style.richText = true;
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle SliderTrack
		{
			get
			{
				GUIStyle style = new GUIStyle();
				Texture2D track = Rounded("slider_track", A(FieldFill, O(0.95f)), A(FieldFill, O(0.95f)), A(CardBorder, O(0.75f)), 8f, 1f);
				style.normal.background = track;
				style.hover.background = track;
				style.active.background = track;
				style.focused.background = track;
				style.border = RO(0, 0, 0, 0);
				style.margin = RO((int)(2 * S), (int)(2 * S), (int)(4 * S), (int)(4 * S));
				style.fixedHeight = 14 * S;
				return style;
			}
		}

		public static GUIStyle SliderThumb
		{
			get
			{
				Color accent = Accent;
				Texture2D normal = Circle("slider_thumb_normal", Color.Lerp(accent, Color.white, 0.12f), A(Color.white, 0.65f));
				Texture2D hover = Circle("slider_thumb_hover", Color.Lerp(accent, Color.white, 0.32f), Color.white);
				Texture2D active = Circle("slider_thumb_active", accent, A(Color.white, 0.85f));

				GUIStyle style = new GUIStyle();
				style.normal.background = normal;
				style.hover.background = hover;
				style.active.background = active;
				style.focused.background = hover;
				style.border = RO(0, 0, 0, 0);
				style.margin = RO(0, 0, 0, 0);
				style.fixedWidth = 15 * S;
				style.fixedHeight = 15 * S;
				return style;
			}
		}

		public static GUIStyle ScrollbarTrack
		{
			get
			{
				GUIStyle style = new GUIStyle();
				Texture2D bg = Rounded("scroll_track", A(Color.white, O(0.03f)), A(Color.white, O(0.03f)), A(Color.white, O(0.04f)), 8f, 1f);
				style.normal.background = bg;
				style.hover.background = bg;
				style.active.background = bg;
				style.focused.background = bg;
				style.border = RO(0, 0, 0, 0);
				style.margin = RO(0, 0, 0, 0);
				style.fixedWidth = 10 * S;
				return style;
			}
		}

		public static GUIStyle ScrollbarThumb
		{
			get
			{
				Color accent = Accent;
				Texture2D normal = Rounded("scroll_thumb", A(ButtonBorder, O(0.95f)), A(ButtonFill, O(0.95f)), A(ButtonBorder, 0.9f), 8f, 1f);
				Texture2D hover = Rounded("scroll_thumb_hover", Color.Lerp(ButtonBorder, accent, 0.45f), Color.Lerp(ButtonFill, accent, 0.25f), accent, 8f, 1f);
				GUIStyle style = new GUIStyle();
				style.normal.background = normal;
				style.hover.background = hover;
				style.active.background = hover;
				style.focused.background = normal;
				style.border = RO(0, 0, 0, 0);
				style.margin = RO(0, 0, 0, 0);
				style.fixedWidth = 8 * S;
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Typography
		// ---------------------------------------------------------------------

		public static GUIStyle BrandMark
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("brand_mark", Color.Lerp(accent, Color.white, 0.18f), Color.Lerp(accent, Color.black, 0.16f), A(Color.white, 0.25f), 10f, 1f);
				style.border = RO(10, 10, 10, 10);
				return style;
			}
		}

		public static GUIStyle BrandMarkText
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(14, (int)(21 * S));
				style.fontStyle = FontStyle.Bold;
				style.normal.textColor = TextDark;
				style.alignment = TextAnchor.MiddleCenter;
				style.wordWrap = false;
				return style;
			}
		}

		public static GUIStyle BrandTitle
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(14, (int)(20 * S));
				style.fontStyle = FontStyle.Bold;
				style.normal.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = true;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle BrandSubtitle
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(8, (int)(10 * S));
				style.normal.textColor = TextMuted;
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = true;
				return style;
			}
		}

		public static GUIStyle SectionTitle
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(14, (int)(21 * S));
				style.fontStyle = FontStyle.Bold;
				style.normal.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = true;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle SectionDescription
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(8, (int)(10.5f * S));
				style.normal.textColor = TextMuted;
				style.alignment = TextAnchor.UpperLeft;
				style.wordWrap = true;
				style.richText = true;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle LabelStrong
		{
			get
			{
				if(liteMode) return LiteStyles.LabelStrong;
				GUIStyle style = new GUIStyle(Label);
				style.normal.textColor = TextPrimary;
				style.wordWrap = false;
				return style;
			}
		}

		public static GUIStyle LabelMuted
		{
			get
			{
				if(liteMode) return LiteStyles.LabelMuted;
				GUIStyle style = new GUIStyle(Label);
				style.fontSize = Mathf.Max(8, (int)(10.5f * S));
				style.normal.textColor = TextMuted;
				return style;
			}
		}

		public static GUIStyle LabelAccent
		{
			get
			{
				if(liteMode) return LiteStyles.LabelAccent;
				GUIStyle style = new GUIStyle(Label);
				style.normal.textColor = Accent;
				style.fontStyle = FontStyle.Bold;
				style.wordWrap = false;
				return style;
			}
		}

		public static GUIStyle Subheader
		{
			get
			{
				if(liteMode) return LiteStyles.Subheader;
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(10, (int)(13 * S));
				style.fontStyle = FontStyle.Bold;
				style.normal.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = true;
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Window chrome
		// ---------------------------------------------------------------------

		public static GUIStyle WindowShadow
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("window_shadow", A(Color.black, 0.42f), A(Color.black, 0.42f), Color.clear, 14f, 0f);
				style.border = RO(14, 14, 14, 14);
				return style;
			}
		}

		public static GUIStyle Window
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("window", A(BgTop, O(1f)), A(BgBottom, O(1f)), A(Color.white, O(0.10f)), 12f, 1f);
				style.border = RO(12, 12, 12, 12);
				return style;
			}
		}

		public static GUIStyle MainBox
		{
			get
			{
				if(liteMode) return LiteStyles.MainBox;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("panel", A(PanelFill, O(0.72f)), A(PanelFill, O(0.72f)), A(CardBorder, O(0.65f)), 10f, 1f);
				style.border = RO(10, 10, 10, 10);
				return style;
			}
		}

		public static GUIStyle Sidebar
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("sidebar", A(PanelFill, O(0.75f)), A(BgBottom, O(0.75f)), A(CardBorder, O(0.55f)), 10f, 1f);
				style.border = RO(10, 10, 10, 10);
				return style;
			}
		}

		public static GUIStyle Card
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("card", A(CardFill, O(0.94f)), A(CardFill, O(0.94f)), A(CardBorder, O(0.90f)), 10f, 1f);
				style.border = RO(10, 10, 10, 10);
				style.padding = RO((int)(14 * S), (int)(14 * S), (int)(12 * S), (int)(12 * S));
				style.margin = RO(0, 0, (int)(2 * S), (int)(10 * S));
				return style;
			}
		}

		public static GUIStyle CardTitle
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(10, (int)(13.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.normal.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = true;
				return style;
			}
		}

		public static GUIStyle CardSubtitle
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(8, (int)(10.5f * S));
				style.normal.textColor = TextMuted;
				style.alignment = TextAnchor.UpperLeft;
				style.wordWrap = true;
				style.richText = true;
				return style;
			}
		}

		public static GUIStyle Divider
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("divider", A(Color.white, O(0.08f)), A(Color.white, O(0.08f)), Color.clear, 0f, 0f, 8);
				style.border = RO(0, 0, 0, 0);
				style.margin = RO(0, 0, 0, 0);
				style.fixedHeight = 1;
				return style;
			}
		}

		public static GUIStyle AccentBar
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("accent_bar", Color.Lerp(Accent, Color.white, 0.12f), Accent, Color.clear, 4f, 0f, 16);
				style.border = RO(0, 0, 0, 0);
				return style;
			}
		}

		public static GUIStyle HeaderButton
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("header_btn", A(ButtonFill, O(0.90f)), A(ButtonFill, O(0.90f)), A(ButtonBorder, O(0.85f)), 8f, 1f);
				style.hover.background = Rounded("header_btn_h", A(Color.Lerp(ButtonFill, accent, 0.25f), O(0.98f)), A(Color.Lerp(ButtonFill, accent, 0.25f), O(0.98f)), A(accent, 0.9f), 8f, 1f);
				style.active.background = Rounded("header_btn_a", accent, accent, accent, 8f, 1f);
				style.focused.background = style.hover.background;
				style.normal.textColor = TextSecondary;
				style.hover.textColor = Color.white;
				style.active.textColor = TextDark;
				style.focused.textColor = Color.white;
				style.fontSize = Mathf.Max(12, (int)(17 * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.border = RO(8, 8, 8, 8);
				style.margin = RO(0, 0, 0, 0);
				style.padding = RO(0, 0, 0, 0);
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Pills
		// ---------------------------------------------------------------------

		public static GUIStyle PillAccent
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("pill_accent", Color.Lerp(accent, Color.white, 0.12f), accent, A(Color.white, 0.20f), 9f, 1f);
				style.border = RO(9, 9, 9, 9);
				style.normal.textColor = TextDark;
				style.fontSize = Mathf.Max(8, (int)(9.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.padding = RO((int)(10 * S), (int)(10 * S), 0, 0);
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle PillNeutral
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("pill_neutral", A(ButtonFill, O(0.95f)), A(ButtonFill, O(0.95f)), A(ButtonBorder, O(0.9f)), 9f, 1f);
				style.border = RO(9, 9, 9, 9);
				style.normal.textColor = TextSecondary;
				style.fontSize = Mathf.Max(8, (int)(9.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.padding = RO((int)(10 * S), (int)(10 * S), 0, 0);
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle PillMuted
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("pill_muted", A(PanelFill, O(0.75f)), A(PanelFill, O(0.75f)), A(CardBorder, O(0.65f)), 9f, 1f);
				style.border = RO(9, 9, 9, 9);
				style.normal.textColor = TextMuted;
				style.fontSize = Mathf.Max(8, (int)(9.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.padding = RO((int)(10 * S), (int)(10 * S), 0, 0);
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle PillDanger
		{
			get
			{
				Color danger = Danger;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("pill_danger", A(danger, 0.16f), A(danger, 0.12f), A(danger, 0.85f), 9f, 1f);
				style.border = RO(9, 9, 9, 9);
				style.normal.textColor = danger;
				style.fontSize = Mathf.Max(8, (int)(9.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.padding = RO((int)(10 * S), (int)(10 * S), 0, 0);
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Tabs
		// ---------------------------------------------------------------------

		public static GUIStyle TabActive
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("tab_active", Color.Lerp(accent, Color.white, 0.16f), Color.Lerp(accent, Color.black, 0.10f), A(Color.white, 0.22f), 8f, 1f);
				style.hover.background = style.normal.background;
				style.active.background = style.normal.background;
				style.focused.background = style.normal.background;
				style.normal.textColor = TextDark;
				style.hover.textColor = TextDark;
				style.active.textColor = TextDark;
				style.focused.textColor = TextDark;
				style.fontSize = Mathf.Max(9, (int)(12 * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleLeft;
				style.padding = RO((int)(14 * S), (int)(8 * S), 0, 0);
				style.border = RO(8, 8, 8, 8);
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle TabInactive
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = null;
				style.hover.background = Rounded("tab_hover", A(Color.Lerp(ButtonFill, accent, 0.14f), O(0.82f)), A(ButtonFill, O(0.82f)), A(accent, 0.45f), 8f, 1f);
				style.active.background = Rounded("tab_down", A(Color.Lerp(ButtonFill, accent, 0.28f), O(0.95f)), A(ButtonFill, O(0.95f)), A(accent, 0.70f), 8f, 1f);
				style.focused.background = style.hover.background;
				style.normal.textColor = TextSecondary;
				style.hover.textColor = TextPrimary;
				style.active.textColor = TextPrimary;
				style.focused.textColor = TextPrimary;
				style.fontSize = Mathf.Max(9, (int)(12 * S));
				style.fontStyle = FontStyle.Normal;
				style.alignment = TextAnchor.MiddleLeft;
				style.padding = RO((int)(14 * S), (int)(8 * S), 0, 0);
				style.border = RO(8, 8, 8, 8);
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Toggle rows (drawn by Controls.ToggleRow)
		// ---------------------------------------------------------------------

		public static GUIStyle ToggleRowOn
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("toggle_on", A(accent, O(0.20f)), A(accent, O(0.14f)), A(accent, 0.88f), 8f, 1f);
				style.border = RO(8, 8, 8, 8);
				return style;
			}
		}

		public static GUIStyle ToggleRowOnHover
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("toggle_on_h", A(accent, O(0.30f)), A(accent, O(0.22f)), accent, 8f, 1f);
				style.border = RO(8, 8, 8, 8);
				return style;
			}
		}

		public static GUIStyle ToggleRowOff
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("toggle_off", A(FieldFill, O(0.88f)), A(FieldFill, O(0.88f)), A(CardBorder, O(0.85f)), 8f, 1f);
				style.border = RO(8, 8, 8, 8);
				return style;
			}
		}

		public static GUIStyle ToggleRowOffHover
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("toggle_off_h", A(Color.Lerp(FieldFill, accent, 0.08f), O(0.95f)), A(FieldFill, O(0.95f)), A(Color.Lerp(CardBorder, accent, 0.45f), O(0.95f)), 8f, 1f);
				style.border = RO(8, 8, 8, 8);
				return style;
			}
		}

		public static GUIStyle ToggleLabelOn
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.textColor = TextPrimary;
				style.fontSize = Mathf.Max(9, (int)(11.5f * S));
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = true;
				style.clipping = TextClipping.Clip;
				style.padding = RO(0, 0, 0, 0);
				return style;
			}
		}

		public static GUIStyle ToggleLabelOff
		{
			get
			{
				GUIStyle style = new GUIStyle(ToggleLabelOn);
				style.normal.textColor = TextSecondary;
				return style;
			}
		}

		public static GUIStyle TogglePillOn
		{
			get
			{
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("toggle_pill_on", Color.Lerp(accent, Color.white, 0.12f), accent, A(Color.white, 0.20f), 8f, 1f);
				style.border = RO(8, 8, 8, 8);
				style.normal.textColor = TextDark;
				style.fontSize = Mathf.Max(7, (int)(8.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle TogglePillOff
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("toggle_pill_off", A(ButtonFill, O(0.95f)), A(ButtonFill, O(0.95f)), A(ButtonBorder, O(0.80f)), 8f, 1f);
				style.border = RO(8, 8, 8, 8);
				style.normal.textColor = TextMuted;
				style.fontSize = Mathf.Max(7, (int)(8.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Text input
		// ---------------------------------------------------------------------

		public static GUIStyle TextInput
		{
			get
			{
				if(liteMode) return LiteStyles.TextInput;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("input", A(FieldFill, O(0.95f)), A(FieldFill, O(0.95f)), A(CardBorder, O(0.90f)), 8f, 1f);
				style.normal.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.padding = RO((int)(10 * S), (int)(10 * S), 0, 0);
				style.border = RO(8, 8, 8, 8);
				style.fontSize = Mathf.Max(9, (int)(12 * S));
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle TextInputFocused
		{
			get
			{
				if(liteMode) return LiteStyles.TextInputFocused;
				Color accent = Accent;
				GUIStyle style = new GUIStyle(TextInput);
				style.normal.background = Rounded("input_focused", A(FieldFill, O(0.98f)), A(FieldFill, O(0.98f)), accent, 8f, 1f);
				style.normal.textColor = TextPrimary;
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Players section
		// ---------------------------------------------------------------------

		public static GUIStyle PlayerBox
		{
			get
			{
				if(liteMode) return LiteStyles.PlayerBox;
				GUIStyle style = new GUIStyle();
				style.normal.textColor = TextSecondary;
				style.hover.textColor = TextPrimary;
				style.active.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.padding = RO((int)(10 * S), (int)(4 * S), 0, 0);
				style.fontSize = Mathf.Max(9, (int)(10.5f * S));
				style.richText = true;
				style.wordWrap = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle PlayerBoxActive
		{
			get
			{
				if(liteMode) return LiteStyles.PlayerBoxActive;
				Color accent = Accent;
				GUIStyle style = new GUIStyle(PlayerBox);
				style.normal.background = Rounded("player_active", Color.Lerp(accent, Color.white, 0.15f), Color.Lerp(accent, Color.black, 0.08f), A(Color.white, 0.20f), 8f, 1f);
				style.hover.background = style.normal.background;
				style.active.background = style.normal.background;
				style.focused.background = style.normal.background;
				style.normal.textColor = TextDark;
				style.hover.textColor = TextDark;
				style.active.textColor = TextDark;
				style.focused.textColor = TextDark;
				style.fontStyle = FontStyle.Bold;
				style.border = RO(8, 8, 8, 8);
				return style;
			}
		}

		public static GUIStyle CreateCrewmateColorBox(string colorName, Color color)
		{
			if(liteMode) return LiteStyles.GetColorBox(colorName, color);
			GUIStyle style = new GUIStyle();
			style.normal.background = Rounded("color_" + colorName, color, color, A(Color.white, 0.20f), 6f, 1f, 16);
			style.border = RO(0, 0, 0, 0);
			return style;
		}

		// ---------------------------------------------------------------------
		// Floating mobile button
		// ---------------------------------------------------------------------

		public static GUIStyle FloatingButton
		{
			get
			{
				if(liteMode) return LiteStyles.FloatingButton;
				Color accent = Accent;
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("floating_btn", Color.Lerp(accent, Color.white, 0.18f), Color.Lerp(accent, Color.black, 0.12f), A(Color.white, 0.28f), 14f, 1f);
				style.hover.background = Rounded("floating_btn_h", Color.Lerp(accent, Color.white, 0.32f), accent, Color.white, 14f, 1f);
				style.active.background = Rounded("floating_btn_a", Color.Lerp(accent, Color.black, 0.10f), Color.Lerp(accent, Color.black, 0.22f), accent, 14f, 1f);
				style.focused.background = style.normal.background;
				style.normal.textColor = TextDark;
				style.hover.textColor = TextDark;
				style.active.textColor = TextDark;
				style.focused.textColor = TextDark;
				style.fontSize = Mathf.Max(18, (int)(26 * S));
				style.fontStyle = FontStyle.Bold;
				style.alignment = TextAnchor.MiddleCenter;
				style.border = RO(14, 14, 14, 14);
				style.margin = RO(0, 0, 0, 0);
				style.padding = RO(0, 0, 0, 0);
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Notifications
		// ---------------------------------------------------------------------

		public static GUIStyle NotificationCard
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("notif_card", A(CardFill, O(0.98f)), A(BgBottom, O(0.98f)), A(CardBorder, 0.95f), 10f, 1f);
				style.border = RO(10, 10, 10, 10);
				return style;
			}
		}

		public static GUIStyle NotificationStripe
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("notif_stripe", Color.Lerp(Accent, Color.white, 0.15f), Accent, Color.clear, 4f, 0f, 8);
				style.border = RO(0, 0, 0, 0);
				return style;
			}
		}

		public static GUIStyle NotificationTitle
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(10, (int)(12.5f * S));
				style.fontStyle = FontStyle.Bold;
				style.normal.textColor = TextPrimary;
				style.alignment = TextAnchor.MiddleLeft;
				style.wordWrap = false;
				style.richText = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle NotificationMessage
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.fontSize = Mathf.Max(8, (int)(10.5f * S));
				style.normal.textColor = TextSecondary;
				style.alignment = TextAnchor.UpperLeft;
				style.wordWrap = true;
				style.richText = false;
				style.clipping = TextClipping.Clip;
				return style;
			}
		}

		public static GUIStyle ProgressTrack
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("progress_track", A(Color.white, O(0.08f)), A(Color.white, O(0.08f)), Color.clear, 4f, 0f, 8);
				style.border = RO(0, 0, 0, 0);
				return style;
			}
		}

		public static GUIStyle ProgressFill
		{
			get
			{
				GUIStyle style = new GUIStyle();
				style.normal.background = Rounded("progress_fill", Color.Lerp(Accent, Color.white, 0.18f), Accent, Color.clear, 4f, 0f, 8);
				style.border = RO(0, 0, 0, 0);
				return style;
			}
		}

		// ---------------------------------------------------------------------
		// Texture helpers
		// ---------------------------------------------------------------------

		private static readonly Dictionary<string, Texture2D> CachedTextures = new Dictionary<string, Texture2D>();

		private static Texture2D Rounded(string name, Color top, Color bottom, Color border, float radius, float borderWidth, int size = RoundedTextureSize)
		{
			string key = $"{name}_{ThemeKey}_{top}_{bottom}_{border}_{radius}_{borderWidth}_{size}";
			if(CachedTextures.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

			Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
			texture.name = name;
			texture.hideFlags = HideFlags.HideAndDontSave;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.filterMode = FilterMode.Bilinear;

			Color32[] pixels = new Color32[size * size];
			float half = size * 0.5f;
			float r = Mathf.Clamp(radius, 0f, half);

			for(int y = 0; y < size; y++)
			{
				Color fill = Color.Lerp(bottom, top, y / (float)(size - 1));

				for(int x = 0; x < size; x++)
				{
					float px = x + 0.5f - half;
					float py = y + 0.5f - half;
					float qx = Mathf.Abs(px) - (half - r);
					float qy = Mathf.Abs(py) - (half - r);
					float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
					float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
					float distance = outside + inside - r;

					float coverage = Mathf.Clamp01(0.5f - distance);
					Color color = (border.a > 0f && borderWidth > 0f && distance > -borderWidth) ? border : fill;
					color.a *= coverage;
					pixels[y * size + x] = color;
				}
			}

			texture.SetPixels32(pixels);
			texture.Apply();
			CachedTextures[key] = texture;
			return texture;
		}

		private static Texture2D Circle(string name, Color fill, Color border)
		{
			int size = 24;
			string key = $"{name}_{ThemeKey}_{fill}_{border}";
			if(CachedTextures.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

			Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
			texture.name = name;
			texture.hideFlags = HideFlags.HideAndDontSave;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.filterMode = FilterMode.Bilinear;

			Color32[] pixels = new Color32[size * size];
			float half = size * 0.5f;
			float radius = half - 1f;

			for(int y = 0; y < size; y++)
			{
				for(int x = 0; x < size; x++)
				{
					float dx = x + 0.5f - half;
					float dy = y + 0.5f - half;
					float distance = Mathf.Sqrt(dx * dx + dy * dy) - radius;

					float coverage = Mathf.Clamp01(0.5f - distance);
					Color color = (border.a > 0f && distance > -1.5f) ? border : fill;
					color.a *= coverage;
					pixels[y * size + x] = color;
				}
			}

			texture.SetPixels32(pixels);
			texture.Apply();
			CachedTextures[key] = texture;
			return texture;
		}

		public static void ClearCache()
		{
			foreach(Texture2D texture in CachedTextures.Values)
			{
				if(texture != null) Object.Destroy(texture);
			}
			CachedTextures.Clear();
			LiteStyles.Clear();
		}
	}
}
