using UnityEngine;

namespace MalumMenu;

public static class GUIStylePreset
{
    // ---- Shared Vivi palette (matches the Hydra core side of the merged menu) ----
    public static readonly Color ViviBase = new Color(0.055f, 0.063f, 0.094f);       // #0E1018
    public static readonly Color ViviBorder = new Color(1f, 1f, 1f, 0.07f);          // rgba(255,255,255,0.07)
    public static readonly Color ViviAccent = new Color(0.545f, 0.361f, 0.965f);     // #8B5CF6
    public static readonly Color ViviAccentEnd = new Color(0.310f, 0.275f, 0.898f);  // #4F46E5
    public static readonly Color ViviText = new Color(0.910f, 0.914f, 0.941f);       // #E8E9F0
    public static readonly Color ViviTextDim = new Color(0.651f, 0.663f, 0.749f);    // #A6A9BF

    private static Texture2D _accentBandTex;
    private static GUIStyle _accentBand;

    // 3px violet -> indigo gradient band drawn across the window width just under the title
    // (see MenuUI.WindowFunction). Fixed 64px-wide gradient stretched by GUI.Box, no per-frame cost.
    public static GUIStyle AccentBand
    {
        get
        {
            if (_accentBand == null)
            {
                if (_accentBandTex == null)
                {
                    var tex = new Texture2D(64, 4, TextureFormat.RGBA32, false)
                    {
                        hideFlags = HideFlags.HideAndDontSave,
                        wrapMode = TextureWrapMode.Clamp
                    };
                    for (int y = 0; y < 4; y++)
                    {
                        for (int x = 0; x < 64; x++)
                        {
                            tex.SetPixel(x, y, Color.Lerp(ViviAccent, ViviAccentEnd, (float)x / 63f));
                        }
                    }
                    tex.Apply();
                    _accentBandTex = tex;
                }

                _accentBand = new GUIStyle(GUI.skin.box)
                {
                    normal = { background = _accentBandTex },
                    margin = new RectOffset(),
                    padding = new RectOffset(),
                    border = new RectOffset()
                };
            }

            return _accentBand;
        }
    }

    private static GUIStyle _separator;
    private static GUIStyle _darkSeparator;
    private static GUIStyle _normalButton;
    private static GUIStyle _normalToggle;
    private static GUIStyle _tabButton;
    private static GUIStyle _tabTitle;
    private static GUIStyle _tabSubtitle;
    private static GUIStyle _hint;

    public static GUIStyle Separator
    {
        get
        {
            if (_separator == null)
            {
                _separator = new GUIStyle(GUI.skin.box)
                {
                    normal = { background = Texture2D.whiteTexture },
                    margin = new RectOffset { top = 4, bottom = 4 },
                    padding = new RectOffset(),
                    border = new RectOffset()
                };
            }

            return _separator;
        }
    }

    public static GUIStyle DarkSeparator
    {
        get
        {
            if (_darkSeparator == null)
            {
                _darkSeparator = new GUIStyle(GUI.skin.box)
                {
                    normal = { background = Texture2D.grayTexture },
                    margin = new RectOffset { top = 4, bottom = 4 },
                    padding = new RectOffset(),
                    border = new RectOffset()
                };
            }

            return _darkSeparator;
        }
    }

    public static GUIStyle NormalButton
    {
        get
        {
            if (_normalButton == null)
            {
                _normalButton = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 13
                };
            }

            return _normalButton;
        }
    }

    public static GUIStyle NormalToggle
    {
        get
        {
            if (_normalToggle == null)
            {
                _normalToggle = new GUIStyle(GUI.skin.toggle)
                {
                    fontSize = 13
                };
            }

            return _normalToggle;
        }
    }

    public static GUIStyle TabButton
    {
        get
        {
            if (_tabButton == null)
            {
                _tabButton = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 14,
                    fontStyle = FontStyle.Bold,
                };
            }

            return _tabButton;
        }
    }

    public static GUIStyle TabTitle
    {
        get
        {
            if (_tabTitle == null)
            {
                _tabTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 20,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                };
            }

            return _tabTitle;
        }
    }

    public static GUIStyle TabSubtitle
    {
        get
        {
            if (_tabSubtitle == null)
            {
                _tabSubtitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                };
            }

            return _tabSubtitle;
        }
    }

    // Small greyed, word-wrapping caption for hints under a control (e.g. keybind notes)
    public static GUIStyle Hint
    {
        get
        {
            if (_hint == null)
            {
                _hint = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    wordWrap = true,
                    normal = { textColor = new Color(0.6f, 0.6f, 0.6f) }
                };
            }

            return _hint;
        }
    }

    // Base font sizes (at 1.0 scale), used by the Menu Scale slider
    public const int BaseSkinFont = 15;
    public const int BaseTabButtonFont = 14;
    public const int BaseTabTitleFont = 20;
    public const int BaseTabSubtitleFont = 16;
    public const int BaseNormalFont = 13;

    // Rescales the cached tab styles' font sizes (driven each frame from MenuUI.InitStyles)
    public static void ApplyFontScale(float scale)
    {
        TabButton.fontSize = Mathf.RoundToInt(BaseTabButtonFont * scale);
        TabTitle.fontSize = Mathf.RoundToInt(BaseTabTitleFont * scale);
        TabSubtitle.fontSize = Mathf.RoundToInt(BaseTabSubtitleFont * scale);
        NormalButton.fontSize = Mathf.RoundToInt(BaseNormalFont * scale);
        NormalToggle.fontSize = Mathf.RoundToInt(BaseNormalFont * scale);
    }
}
