using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SuperSkidMenu.routines
{
	// Small 5x7 bitmap font used to lay clones out in the shape of text.
	// Supports Latin letters, Russian Cyrillic letters (including Ё/Й/Щ/Ъ/Ы/Ь/Э/Ю/Я),
	// digits and basic punctuation.
	internal static class CloneTextFont
	{
		public const int GlyphWidth = 5;
		public const int GlyphHeight = 7;
		public const float BaseCellSize = 0.38f;
		public const float MaxTextWidth = 15.0f;
		public const float MinCellSize = 0.16f;

		private const int CharacterGap = 2;
		private const int WordGap = 4;

		private static readonly Dictionary<char, string> Glyphs = new Dictionary<char, string>
		{
			[' '] = "     " + "     " + "     " + "     " + "     " + "     " + "     ",

			['A'] = " ### " + "#   #" + "#   #" + "#####" + "#   #" + "#   #" + "#   #",
			['B'] = "#### " + "#   #" + "#   #" + "#### " + "#   #" + "#   #" + "#### ",
			['C'] = " ### " + "#   #" + "#    " + "#    " + "#    " + "#   #" + " ### ",
			['D'] = "#### " + "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + "#### ",
			['E'] = "#####" + "#    " + "#    " + "#### " + "#    " + "#    " + "#####",
			['F'] = "#####" + "#    " + "#    " + "#### " + "#    " + "#    " + "#    ",
			['G'] = " ### " + "#   #" + "#    " + "# ###" + "#   #" + "#   #" + " ####",
			['H'] = "#   #" + "#   #" + "#   #" + "#####" + "#   #" + "#   #" + "#   #",
			['I'] = "#####" + "  #  " + "  #  " + "  #  " + "  #  " + "  #  " + "#####",
			['J'] = "#####" + "    #" + "    #" + "    #" + "#   #" + "#   #" + " ### ",
			['K'] = "#   #" + "#  # " + "# #  " + "##   " + "# #  " + "#  # " + "#   #",
			['L'] = "#    " + "#    " + "#    " + "#    " + "#    " + "#    " + "#####",
			['M'] = "#   #" + "## ##" + "# # #" + "#   #" + "#   #" + "#   #" + "#   #",
			['N'] = "#   #" + "##  #" + "# # #" + "#  ##" + "#   #" + "#   #" + "#   #",
			['O'] = " ### " + "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + " ### ",
			['P'] = "#### " + "#   #" + "#   #" + "#### " + "#    " + "#    " + "#    ",
			['Q'] = " ### " + "#   #" + "#   #" + "#   #" + "# # #" + "#  ##" + " ####",
			['R'] = "#### " + "#   #" + "#   #" + "#### " + "# #  " + "#  # " + "#   #",
			['S'] = " ####" + "#    " + "#    " + " ### " + "    #" + "    #" + "#### ",
			['T'] = "#####" + "  #  " + "  #  " + "  #  " + "  #  " + "  #  " + "  #  ",
			['U'] = "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + " ### ",
			['V'] = "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + " # # " + "  #  ",
			['W'] = "#   #" + "#   #" + "#   #" + "# # #" + "# # #" + "## ##" + "#   #",
			['X'] = "#   #" + "#   #" + " # # " + "  #  " + " # # " + "#   #" + "#   #",
			['Y'] = "#   #" + "#   #" + " # # " + "  #  " + "  #  " + "  #  " + "  #  ",
			['Z'] = "#####" + "    #" + "   # " + "  #  " + " #   " + "#    " + "#####",

			['0'] = " ### " + "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + " ### ",
			['1'] = "  #  " + " ##  " + "  #  " + "  #  " + "  #  " + "  #  " + "#####",
			['2'] = " ### " + "#   #" + "    #" + "   # " + "  #  " + " #   " + "#####",
			['3'] = " ### " + "    #" + "    #" + " ### " + "    #" + "    #" + " ### ",
			['4'] = "   # " + "  ## " + " # # " + "#  # " + "#####" + "   # " + "   # ",
			['5'] = "#####" + "#    " + "#    " + "#### " + "    #" + "#   #" + " ### ",
			['6'] = " ### " + "#    " + "#    " + "#### " + "#   #" + "#   #" + " ### ",
			['7'] = "#####" + "    #" + "   # " + "  #  " + "  #  " + "  #  " + "  #  ",
			['8'] = " ### " + "#   #" + "#   #" + " ### " + "#   #" + "#   #" + " ### ",
			['9'] = " ### " + "#   #" + "#   #" + " ####" + "    #" + "#   #" + " ### ",

			['!'] = "  #  " + "  #  " + "  #  " + "  #  " + "  #  " + "     " + "  #  ",
			['?'] = " ### " + "#   #" + "    #" + "   # " + "  #  " + "     " + "  #  ",
			['.'] = "     " + "     " + "     " + "     " + "     " + "     " + "  #  ",
			[','] = "     " + "     " + "     " + "     " + "     " + "  #  " + " #   ",
			['-'] = "     " + "     " + "     " + "#####" + "     " + "     " + "     ",
			[':'] = "     " + "  #  " + "     " + "     " + "  #  " + "     " + "     ",

			['А'] = " ### " + "#   #" + "#   #" + "#####" + "#   #" + "#   #" + "#   #",
			['Б'] = "#####" + "#    " + "#### " + "#   #" + "#   #" + "#   #" + "#### ",
			['В'] = "#### " + "#   #" + "#   #" + "#### " + "#   #" + "#   #" + "#### ",
			['Г'] = "#####" + "#    " + "#    " + "#    " + "#    " + "#    " + "#    ",
			['Д'] = " ### " + " # # " + " # # " + "## ##" + "#   #" + "#   #" + "## ##",
			['Е'] = "#####" + "#    " + "#    " + "#### " + "#    " + "#    " + "#####",
			['Ё'] = " # # " + "#####" + "#    " + "#### " + "#    " + "#    " + "#####",
			['Ж'] = "# # #" + "# # #" + " ### " + "#####" + " ### " + "# # #" + "# # #",
			['З'] = " ### " + "    #" + "    #" + " ### " + "    #" + "    #" + " ### ",
			['И'] = "#   #" + "#   #" + "#  ##" + "# # #" + "##  #" + "#   #" + "#   #",
			['Й'] = " ### " + "#   #" + "#  ##" + "# # #" + "##  #" + "#   #" + "#   #",
			['К'] = "#   #" + "#  # " + "# #  " + "##   " + "# #  " + "#  # " + "#   #",
			['Л'] = " ####" + " #  #" + " #  #" + "#   #" + "#   #" + "#   #" + "#   #",
			['М'] = "#   #" + "## ##" + "# # #" + "#   #" + "#   #" + "#   #" + "#   #",
			['Н'] = "#   #" + "#   #" + "#   #" + "#####" + "#   #" + "#   #" + "#   #",
			['О'] = " ### " + "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + " ### ",
			['П'] = "#####" + "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + "#   #",
			['Р'] = "#### " + "#   #" + "#   #" + "#### " + "#    " + "#    " + "#    ",
			['С'] = " ### " + "#   #" + "#    " + "#    " + "#    " + "#   #" + " ### ",
			['Т'] = "#####" + "  #  " + "  #  " + "  #  " + "  #  " + "  #  " + "  #  ",
			['У'] = "#   #" + "#   #" + "#   #" + " # # " + "  #  " + " #   " + "#    ",
			['Ф'] = "  #  " + " ### " + "## ##" + "#   #" + "## ##" + " ### " + "  #  ",
			['Х'] = "#   #" + "#   #" + " # # " + "  #  " + " # # " + "#   #" + "#   #",
			['Ц'] = "#   #" + "#   #" + "#   #" + "#   #" + "#   #" + "#####" + "    #",
			['Ч'] = "#   #" + "#   #" + "#   #" + " ####" + "    #" + "    #" + "    #",
			['Ш'] = "# # #" + "# # #" + "# # #" + "# # #" + "# # #" + "# # #" + "#####",
			['Щ'] = "# # #" + "# # #" + "# # #" + "# # #" + "# # #" + "#####" + "    #",
			['Ъ'] = "##   " + "#    " + "#### " + "#   #" + "#   #" + "#   #" + "#### ",
			['Ы'] = "#   #" + "#   #" + "##  #" + "# ###" + "##  #" + "#   #" + "#   #",
			['Ь'] = "#    " + "#    " + "#### " + "#   #" + "#   #" + "#   #" + "#### ",
			['Э'] = " ### " + "#   #" + "    #" + "  ## " + "    #" + "#   #" + " ### ",
			['Ю'] = "# ###" + "# # #" + "# # #" + "#####" + "# # #" + "# # #" + "# ###",
			['Я'] = " ####" + "#   #" + "#   #" + " ####" + "  # #" + " #  #" + "#   #",
		};

		private static char NormalizeChar(char c)
		{
			// Explicit Russian lowercase mapping so it works regardless of the game's culture settings
			if(c >= 'а' && c <= 'я') return (char)(c - 0x20);
			if(c == 'ё') return 'Ё';
			if(c >= 'a' && c <= 'z') return (char)(c - 0x20);
			return c;
		}

		// Uppercases the text, drops characters the font cannot draw and collapses repeated spaces
		public static string NormalizeText(string text)
		{
			if(string.IsNullOrWhiteSpace(text)) return string.Empty;

			StringBuilder builder = new StringBuilder(text.Length);
			bool lastWasSpace = true;

			foreach(char raw in text.Trim())
			{
				char c = NormalizeChar(raw);
				if(c == ' ')
				{
					if(!lastWasSpace)
					{
						builder.Append(' ');
						lastWasSpace = true;
					}
					continue;
				}

				if(!Glyphs.ContainsKey(c)) continue;

				builder.Append(c);
				lastWasSpace = false;
			}

			if(builder.Length > 0 && builder[builder.Length - 1] == ' ') builder.Length--;
			return builder.ToString();
		}

		public static float GetWidthCells(string normalizedText)
		{
			float width = 0f;
			for(int i = 0; i < normalizedText.Length; i++)
			{
				width += GlyphWidth;
				if(i < normalizedText.Length - 1)
				{
					width += normalizedText[i] == ' ' ? WordGap : CharacterGap;
				}
			}
			return width;
		}

		public static bool TryGetCellSize(string normalizedText, out float cellSize)
		{
			float widthCells = GetWidthCells(normalizedText);
			if(widthCells <= 0f)
			{
				cellSize = BaseCellSize;
				return false;
			}

			cellSize = Mathf.Min(BaseCellSize, MaxTextWidth / widthCells);
			return cellSize >= MinCellSize;
		}

		// Returns clone positions relative to the top-center of the text. Row 0 is the top row and
		// rows go downwards (negative Y).
		public static List<Vector2> GetPositions(string normalizedText, float cellSize)
		{
			List<Vector2> positions = new List<Vector2>(normalizedText.Length * 12);
			float cursorX = -GetWidthCells(normalizedText) * 0.5f;

			foreach(char c in normalizedText)
			{
				if(c != ' ' && Glyphs.TryGetValue(c, out string glyph))
				{
					for(int row = 0; row < GlyphHeight; row++)
					{
						for(int col = 0; col < GlyphWidth; col++)
						{
							if(glyph[row * GlyphWidth + col] != '#') continue;

							positions.Add(new Vector2((cursorX + col) * cellSize, -row * cellSize));
						}
					}
				}

				cursorX += GlyphWidth + (c == ' ' ? WordGap : CharacterGap);
			}

			return positions;
		}
	}
}
