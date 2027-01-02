using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PalladiumMenu.routines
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
		public const float MaxTextHeight = 6.5f;
		public const float MinCellSize = 0.20f;
		public const int MaxLines = 3;
		// Words longer than this are split into balanced chunks so they keep readable spacing instead of
		// being squeezed onto a single narrow line.
		private const int MaxWordLength = 6;

		private const int CharacterGap = 2;
		private const int WordGap = 4;
		// Extra rows between wrapped lines so rows of clones don't visually merge
		private const int LineGap = 2;
		private const int LineAdvanceCells = GlyphHeight + LineGap;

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
			['Й'] = " # # " + "  #  " + "#   #" + "#  ##" + "# # #" + "##  #" + "#   #",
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
			['Ы'] = "#   #" + "#   #" + "### #" + "# # #" + "# # #" + "# # #" + "### #",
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

		// Splits text into up to MaxLines lines, scales cells only as much as needed and returns clone
		// positions relative to the top-center of the text block. Row 0 is the top row and rows go
		// downwards (negative Y). Each line is centered horizontally.
		//
		// Wrapping long text instead of shrinking everything onto one line keeps the spacing between
		// clones readable for both Latin and Cyrillic messages.
		public static bool TryBuildLayout(string normalizedText, out List<Vector2> positions, out int lineCount, out float cellSize, out float blockHeight)
		{
			positions = new List<Vector2>();
			lineCount = 0;
			cellSize = BaseCellSize;
			blockHeight = 0f;

			if(string.IsNullOrEmpty(normalizedText)) return false;

			int maxLineCells = Mathf.FloorToInt(MaxTextWidth / BaseCellSize);
			List<string> tokens = new List<string>();

			foreach(string word in normalizedText.Split(' '))
			{
				if(word.Length == 0) continue;

				if(word.Length <= MaxWordLength)
				{
					tokens.Add(word);
					continue;
				}

				// Split long words into evenly sized chunks, e.g. PALLADIUM -> PALLA + DIUM
				int chunks = (word.Length + MaxWordLength - 1) / MaxWordLength;
				int chunkLength = word.Length / chunks;
				int extra = word.Length % chunks;
				int index = 0;

				for(int chunk = 0; chunk < chunks; chunk++)
				{
					int length = chunkLength + (chunk < extra ? 1 : 0);
					tokens.Add(word.Substring(index, length));
					index += length;
				}
			}

			List<string> lines = new List<string>();
			string currentLine = "";

			foreach(string token in tokens)
			{
				string candidate = currentLine.Length == 0 ? token : currentLine + " " + token;
				if(currentLine.Length > 0 && GetWidthCells(candidate) > maxLineCells)
				{
					lines.Add(currentLine);
					currentLine = token;
				}
				else
				{
					currentLine = candidate;
				}
			}

			if(currentLine.Length > 0) lines.Add(currentLine);
			if(lines.Count == 0 || lines.Count > MaxLines) return false;

			float maxLineWidthCells = 0f;
			foreach(string line in lines)
			{
				maxLineWidthCells = Mathf.Max(maxLineWidthCells, GetWidthCells(line));
			}
			if(maxLineWidthCells <= 0f) return false;

			int blockHeightCells = (lines.Count - 1) * LineAdvanceCells + (GlyphHeight - 1);
			float widthScale = MaxTextWidth / maxLineWidthCells;
			float heightScale = MaxTextHeight / blockHeightCells;
			cellSize = Mathf.Min(BaseCellSize, Mathf.Min(widthScale, heightScale));
			if(cellSize < MinCellSize) return false;

			blockHeight = blockHeightCells * cellSize;
			lineCount = lines.Count;

			float lineAdvance = LineAdvanceCells * cellSize;
			for(int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
			{
				string line = lines[lineIndex];
				float cursorX = -GetWidthCells(line) * 0.5f;
				float lineTopY = -lineIndex * lineAdvance;

				foreach(char c in line)
				{
					if(c != ' ' && Glyphs.TryGetValue(c, out string glyph))
					{
						for(int row = 0; row < GlyphHeight; row++)
						{
							for(int col = 0; col < GlyphWidth; col++)
							{
								if(glyph[row * GlyphWidth + col] != '#') continue;

								positions.Add(new Vector2((cursorX + col) * cellSize, lineTopY - row * cellSize));
							}
						}
					}

					cursorX += GlyphWidth + (c == ' ' ? WordGap : CharacterGap);
				}
			}

			return true;
		}
	}
}
