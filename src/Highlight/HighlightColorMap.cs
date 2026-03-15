using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PartsVisual.Highlight
{
	public static class HighlightColorMap
	{
		public static Color GetColor(CellType? cellType, string transformName)
		{
			string canonicalPartKind = HighlightColorMap.GetCanonicalPartKind(cellType, transformName);
			Color color;
			if (HighlightColorMap.ColorCache.TryGetValue(canonicalPartKind, out color))
			{
				return color;
			}
			uint num = HighlightColorMap.ComputeFnv1a(canonicalPartKind);
			int num2 = (int)(num % (uint)HighlightColorMap.Palette.Length);
			Color color2 = HighlightColorMap.Palette[num2];
			HighlightColorMap.ColorCache[canonicalPartKind] = color2;
			return color2;
		}

		private static string GetCanonicalPartKind(CellType? cellType, string transformName)
		{
			if (!string.IsNullOrEmpty(transformName))
			{
				string text = HighlightColorMap.NormalizePartName(transformName);
				if (text.Length > 0)
				{
					string text2 = HighlightColorMap.MapKnownKind(text);
					if (!string.IsNullOrEmpty(text2))
					{
						return text2;
					}
					string text3 = HighlightColorMap.StripTrailingDigits(text);
					if (text3.Length <= 0)
					{
						return text;
					}
					string text4 = HighlightColorMap.MapKnownKind(text3);
					if (!string.IsNullOrEmpty(text4))
					{
						return text4;
					}
					return text3;
				}
			}
			if (cellType != null)
			{
				return "cell_" + cellType.Value.ToString().ToLowerInvariant();
			}
			return "unknown";
		}

		private static string NormalizePartName(string transformName)
		{
			if (string.IsNullOrEmpty(transformName))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(transformName.Length);
			for (int i = 0; i < transformName.Length; i++)
			{
				char c = char.ToLowerInvariant(transformName[i]);
				if (char.IsLetterOrDigit(c))
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		private static string StripTrailingDigits(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return string.Empty;
			}
			int num = input.Length - 1;
			while (num >= 0 && char.IsDigit(input[num]))
			{
				num--;
			}
			if (num < 0)
			{
				return string.Empty;
			}
			return input.Substring(0, num + 1);
		}

		private static string MapKnownKind(string normalizedPartName)
		{
			if (normalizedPartName.Contains("gun") || normalizedPartName.Contains("turret") || normalizedPartName.Contains("weapon") || normalizedPartName.Contains("cannon"))
			{
				return "gun";
			}
			if (normalizedPartName.Contains("hull") || normalizedPartName.Contains("deck") || normalizedPartName.Contains("bridge") || normalizedPartName.Contains("superstructure"))
			{
				return "hull";
			}
			if (normalizedPartName.Contains("engine") || normalizedPartName.Contains("boiler") || normalizedPartName.Contains("turbine"))
			{
				return "engine";
			}
			if (normalizedPartName.Contains("mag") || normalizedPartName.Contains("ammo"))
			{
				return "magazine";
			}
			if (normalizedPartName.Contains("rudder"))
			{
				return "rudder";
			}
			if (normalizedPartName.Contains("prop") || normalizedPartName.Contains("screw"))
			{
				return "propeller";
			}
			return null;
		}

		private static uint ComputeFnv1a(string input)
		{
			uint num = 2166136261U;
			if (input == null)
			{
				return num;
			}
			for (int i = 0; i < input.Length; i++)
			{
				num ^= (uint)input[i];
				num *= 16777619U;
			}
			return num;
		}

		public static string GetRegionName(int regionIndex)
		{
			switch (regionIndex)
			{
			case 0:
				return "bow";
			case 1:
				return "fwd-mid";
			case 2:
				return "aft-mid";
			case 3:
				return "stern";
			case 4:
				return "superstructure";
			case 5:
				return "below-waterline";
			default:
				return "unknown";
			}
		}

		private static readonly Color[] Palette = new Color[]
		{
			new Color(0.91f, 0.23f, 0.2f, 0.42f),
			new Color(0.18f, 0.64f, 0.96f, 0.42f),
			new Color(0.98f, 0.71f, 0.16f, 0.42f),
			new Color(0.3f, 0.8f, 0.42f, 0.42f),
			new Color(0.67f, 0.43f, 0.93f, 0.42f),
			new Color(0.98f, 0.44f, 0.71f, 0.42f),
			new Color(0.16f, 0.82f, 0.81f, 0.42f),
			new Color(0.94f, 0.35f, 0.18f, 0.42f),
			new Color(0.45f, 0.69f, 0.17f, 0.42f),
			new Color(0.37f, 0.58f, 0.97f, 0.42f),
			new Color(0.96f, 0.54f, 0.14f, 0.42f),
			new Color(0.78f, 0.29f, 0.59f, 0.42f)
		};

		private static readonly Dictionary<string, Color> ColorCache = new Dictionary<string, Color>();
	}
}
