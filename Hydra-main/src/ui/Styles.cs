using System.Collections.Generic;
using UnityEngine;

namespace HydraMenu.ui
{
	public class Styles
	{
		public enum UIColors
		{
			Azure,
			Carbon,
			Cardinal,
			Pesto,
			Pumpkin,
			White,
			Violet
		}

		public static Dictionary<UIColors, Color> ColorValues = new Dictionary<UIColors, Color>()
		{
			{ UIColors.Azure, new Color(0.0f, 0.50f, 1f) }, // #007FFF
			{ UIColors.Carbon, new Color(0.07f, 0.07f, 0.07f) }, // #222222
			{ UIColors.Cardinal, new Color(0.77f, 0.12f, 0.23f) }, // #C41E3A
			{ UIColors.Pesto, new Color(0.05f, 0.5f, 0.13f) }, // #119922
			{ UIColors.Pumpkin, new Color(1.0f, 0.18f, 0.04f) }, // #FF7518
			{ UIColors.White, new Color(0.95f, 0.95f, 0.97f) }, // #F0EFDF
			{ UIColors.Violet, new Color(0.5f, 0f, 1f) } // #7F00FF
		};

		public static float menuOpacity = 0.85f;
		public static UIColors primaryColor = UIColors.Azure;

		// ---- Shared Vivi palette (matches the Malum core side of the merged menu) ----
		public static readonly Color ViviBase = new Color(0.055f, 0.063f, 0.094f);       // #0E1018
		public static readonly Color ViviBorder = new Color(1f, 1f, 1f, 0.07f);          // rgba(255,255,255,0.07)
		public static readonly Color ViviAccent = new Color(0.545f, 0.361f, 0.965f);     // #8B5CF6
		public static readonly Color ViviAccentEnd = new Color(0.310f, 0.275f, 0.898f);  // #4F46E5
		public static readonly Color ViviText = new Color(0.910f, 0.914f, 0.941f);       // #E8E9F0
		public static readonly Color ViviTextDim = new Color(0.651f, 0.663f, 0.749f);    // #A6A9BF
		public static readonly Color ViviSectionText = new Color(0.788f, 0.796f, 0.839f);// #C9CBD6

		private static readonly Dictionary<string, Texture2D> CachedTextures = new Dictionary<string, Texture2D>();

		public static GUIStyle MainBox
		{
			get
			{
				GUIStyle style = new GUIStyle();

				Texture2D background = CreateRoundedTexture("MainBox", ViviBase.SetAlpha(menuOpacity), 10);
				style.normal.background = background;
				// 9-slice so the rounded corners stay crisp at any window size / UI scale
				style.border = new RectOffset { left = 10, right = 10, top = 10, bottom = 10 };

				style.normal.textColor = ViviText;
				style.alignment = TextAnchor.UpperCenter;
				style.padding.top = 5;
				// The product of the font size and the UI scale will result in a float value with decimal values
				// which would get truncated if we cast this into an int
				// however this is rather insignificant as the font size would be at most one unit off
				style.fontSize = (int)(13 * MainUI.scale);

				return style;
			}
		}

		// 1px outer border for the main box: a slightly larger rounded rect in border colour drawn behind
		// the main box (MainUI.OnGUI paints it just before GUI.Window covers the inner area).
		public static GUIStyle MainBoxBorder
		{
			get
			{
				GUIStyle style = new GUIStyle();

				Texture2D background = CreateRoundedTexture("MainBoxBorder", ViviBorder, 11);
				style.normal.background = background;
				style.border = new RectOffset { left = 11, right = 11, top = 11, bottom = 11 };

				return style;
			}
		}

		// Violet -> indigo gradient strip across the top of the main box (the Vivi header).
		// Fixed nominal size + 9-slice (top corners fixed, bottom edge stretches) so the live UI-scale
		// slider never regenerates textures.
		public static GUIStyle HeaderGradient
		{
			get
			{
				GUIStyle style = new GUIStyle();

				Texture2D background = CreateRoundedGradientTexture("HeaderGradient", 10, 64, 26, topOnly: true);
				style.normal.background = background;
				style.border = new RectOffset { left = 10, right = 10, top = 10, bottom = 0 };

				return style;
			}
		}

		public static GUIStyle HeaderTitleStyle
		{
			get
			{
				GUIStyle style = new GUIStyle();

				style.normal.textColor = Color.white;
				style.alignment = TextAnchor.MiddleLeft;
				style.fontSize = (int)(14 * MainUI.scale);
				style.fontStyle = FontStyle.Bold;

				return style;
			}
		}

		public static GUIStyle HeaderDimStyle
		{
			get
			{
				GUIStyle style = new GUIStyle();

				style.normal.textColor = ViviTextDim;
				style.alignment = TextAnchor.MiddleRight;
				style.fontSize = (int)(11 * MainUI.scale);

				return style;
			}
		}

		public static GUIStyle SwitchButton
		{
			get
			{
				GUIStyle style = new GUIStyle(GUI.skin.button);

				style.normal.background = CreateRoundedTexture("SwitchButton", ViviAccent, 6);
				style.normal.textColor = Color.white;
				style.hover.background = CreateRoundedTexture("SwitchButtonHover", Color.Lerp(ViviAccent, Color.white, 0.15f), 6);
				style.hover.textColor = Color.white;
				style.active.background = CreateRoundedTexture("SwitchButtonActive", ViviAccentEnd, 6);
				style.active.textColor = Color.white;
				style.border = new RectOffset { left = 6, right = 6, top = 6, bottom = 6 };
				style.fontSize = (int)(13 * MainUI.scale);
				style.fontStyle = FontStyle.Bold;

				return style;
			}
		}

		public static GUIStyle SectionBox
		{
			get
			{
				GUIStyle style = new GUIStyle();

				Texture2D background = CreateRoundedTexture("SectionBox", new Color(1f, 1f, 1f, 0.03f), 6);
				style.normal.background = background;
				style.border = new RectOffset { left = 6, right = 6, top = 6, bottom = 6 };

				style.normal.textColor = ViviSectionText;
				style.alignment = TextAnchor.MiddleLeft;
				style.padding.bottom = 1;
				style.padding.left = (int)(8 * MainUI.scale);
				style.fontSize = (int)(14 * MainUI.scale);

				return style;
			}
		}

		public static GUIStyle SectionBoxActive
		{
			get
			{
				GUIStyle style = new GUIStyle();

				// Violet -> indigo gradient pill; white text on violet, never white-on-white.
				// Fixed nominal size + 9-slice keeps the gradient stable across UI-scale changes.
				Texture2D background = CreateRoundedGradientTexture("SectionBoxActive", 6, 64, 25, topOnly: false);
				style.normal.background = background;
				style.border = new RectOffset { left = 6, right = 6, top = 6, bottom = 6 };

				style.normal.textColor = Color.white;
				style.hover.textColor = Color.white;
				style.active.textColor = Color.white;
				style.alignment = TextAnchor.MiddleLeft;
				style.padding.bottom = 1;
				style.padding.left = (int)(13 * MainUI.scale);
				style.fontSize = (int)(MainUI.scale * 14);

				return style;
			}
		}

		public static GUIStyle PlayerBox
		{
			get
			{
				GUIStyle style = new GUIStyle();

				style.normal.textColor = ColorValues[UIColors.White];
				style.alignment = TextAnchor.MiddleLeft;
				style.clipping = TextClipping.Clip;
				style.padding.left = (int)(10 * MainUI.scale);
				style.richText = true;
				style.fontSize = (int)(13 * MainUI.scale);

				return style;
			}
		}

		public static GUIStyle PlayerBoxActive
		{
			get
			{
				GUIStyle style = new GUIStyle();

				Texture2D background = CreateColoredTexture("PlayerBoxActive", Color.white);
				style.normal.background = background;

				style.normal.textColor = ColorValues[UIColors.White];
				style.alignment = TextAnchor.MiddleLeft;
				style.clipping = TextClipping.Clip;
				style.padding.left = (int)(10 * MainUI.scale);
				style.richText = true;
				style.fontSize = (int)(13 * MainUI.scale);

				return style;
			}
		}

		public static GUIStyle CreateCrewmateColorBox(string colorName, Color color)
		{
			GUIStyle style = new GUIStyle();

			Texture2D background = CreateColoredTexture(colorName, color);
			style.normal.background = background;

			return style;
		}

		private static Texture2D CreateColoredTexture(string textureName, Color color, float opacity = 1.0f)
		{
			CachedTextures.TryGetValue(textureName, out Texture2D background);
			if(background != null) return background;

			Hydra.Log.LogInfo($"Cache lookup for texture {textureName} returned a miss, creating the required texture...");

			background = new Texture2D(1, 1);
			background.SetPixel(0, 0, color.SetAlpha(opacity));
			background.Apply();

			CachedTextures[textureName] = background;
			return background;
		}

		// Builds a solid rounded-rectangle texture (corners faded to alpha 0, 1px anti-aliased), sized for
		// 9-slicing with a `radius` border. Ported from Malum's MenuUI.BuildRoundedRectTex; results are
		// cached by name+radius following the same pattern as CreateColoredTexture.
		private static Texture2D CreateRoundedTexture(string textureName, Color color, int radius)
		{
			string key = textureName + "_r" + radius;
			CachedTextures.TryGetValue(key, out Texture2D tex);
			if(tex != null) return tex;

			int size = radius * 2 + 2;
			int innerMax = size - 1 - radius;
			tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp
			};

			for(int y = 0; y < size; y++)
			{
				for(int x = 0; x < size; x++)
				{
					float dx = Mathf.Max(Mathf.Max(radius - x, x - innerMax), 0);
					float dy = Mathf.Max(Mathf.Max(radius - y, y - innerMax), 0);
					float dist = Mathf.Sqrt(dx * dx + dy * dy);
					float a = Mathf.Clamp01(radius - dist + 0.5f); // 1 inside, 0 outside, soft 1px edge
					tex.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * a));
				}
			}
			tex.Apply();

			CachedTextures[key] = tex;
			return tex;
		}

		// Builds a fixed nominal-size horizontal violet -> indigo gradient with softly rounded corners.
		// The consumer 9-slices it (see the style borders), so UI-scale changes never regenerate textures.
		private static Texture2D CreateRoundedGradientTexture(string textureName, int radius, int nominalWidth, int nominalHeight, bool topOnly)
		{
			string key = textureName + "_r" + radius + "_" + nominalWidth + "x" + nominalHeight + (topOnly ? "_t" : "");
			CachedTextures.TryGetValue(key, out Texture2D tex);
			if(tex != null) return tex;

			tex = new Texture2D(nominalWidth, nominalHeight, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp
			};

			for(int y = 0; y < nominalHeight; y++)
			{
				for(int x = 0; x < nominalWidth; x++)
				{
					float t = nominalWidth > 1 ? (float)x / (nominalWidth - 1) : 0f;
					Color c = Color.Lerp(ViviAccent, ViviAccentEnd, t);
					float a = CornerAlpha(x, y, nominalWidth, nominalHeight, radius, topOnly);
					tex.SetPixel(x, y, new Color(c.r, c.g, c.b, a));
				}
			}
			tex.Apply();

			CachedTextures[key] = tex;
			return tex;
		}

		// Soft 1px anti-aliased corner fade (1 inside, 0 outside the rounded corner arc).
		private static float CornerAlpha(int x, int y, int w, int h, int radius, bool topOnly)
		{
			if(radius <= 0) return 1f;

			float dist = 0f;
			bool inCorner = false;

			if(x < radius && y < radius) // top-left
			{
				inCorner = true;
				dist = Mathf.Sqrt((radius - x) * (radius - x) + (radius - y) * (radius - y));
			}
			else if(x >= w - radius && y < radius) // top-right
			{
				inCorner = true;
				dist = Mathf.Sqrt((x - (w - 1 - radius)) * (x - (w - 1 - radius)) + (radius - y) * (radius - y));
			}
			else if(!topOnly && x < radius && y >= h - radius) // bottom-left
			{
				inCorner = true;
				dist = Mathf.Sqrt((radius - x) * (radius - x) + (y - (h - 1 - radius)) * (y - (h - 1 - radius)));
			}
			else if(!topOnly && x >= w - radius && y >= h - radius) // bottom-right
			{
				inCorner = true;
				dist = Mathf.Sqrt((x - (w - 1 - radius)) * (x - (w - 1 - radius)) + (y - (h - 1 - radius)) * (y - (h - 1 - radius)));
			}

			return inCorner ? Mathf.Clamp01(radius - dist + 0.5f) : 1f;
		}

		public static void ClearCache()
		{
			foreach(Texture2D texture in CachedTextures.Values)
			{
				Object.Destroy(texture);
			}
			CachedTextures.Clear();
		}
	}
}