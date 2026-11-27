using HydraMenu.ui.sections;
using System;
using UnityEngine;

namespace HydraMenu.ui
{
	public class MainUI : MonoBehaviour
	{
		// Current window
		public KeyCode menuKey = KeyCode.Delete;
		public bool visible = false;
		public static float scale = 1.0f;

		
		

		public static Vector2 windowPosition = new Vector2(250, 100);
		public static Vector2 WindowSize
		{
			get { return new Vector2(500, 470) * scale; }
		}

		// UI Header
		public static Vector2 HeaderSize
		{
			get { return new Vector2(WindowSize.x, 20 * scale); }
		}

		public static Vector2 HeaderPosition
		{
			get { return new Vector2(windowPosition.x, windowPosition.y); }
		}

		// UI Section Pane
		private readonly Section[] sections = { new GeneralSection(), new SelfSection(), new TrollSection(), new HostSection(), new RolesSection(), new PlayersSection(), new VisualSection(), new ProtectionsSection(), new AnticheatSection(), new BlacklistSection(), new SpooferSection(), new ThemesSection(), new MenuSection(), new InfoSection() };
		public byte activeTab = 0;

		public static Vector2 SectionListSize
		{
			get { return new Vector2(100 * scale, WindowSize.y - HeaderSize.y); }
		}

		public static Vector2 SectionListPosition
		{
			get { return new Vector2(windowPosition.x, windowPosition.y + HeaderSize.y); }
		}

		public static Vector2 SectionButtonSize
		{
			get { return new Vector2(SectionListSize.x, 25 * scale); }
		}

		// Feature Pane
		public static Vector2 FeaturePaneSize
		{
			get { return new Vector2(WindowSize.x - SectionListSize.x, WindowSize.y - HeaderSize.y); }
		}

		public static Vector2 FeaturePanePosition
		{
			get { return new Vector2(SectionListPosition.x + SectionListSize.x, HeaderPosition.y + HeaderSize.y); }
		}

		public void Update()
		{
			PresenceTracker.UpdateMainThread();
			Event currentEvent = Event.current;
			if(currentEvent == null) return;

			// Vivi private build: the Delete-key toggle is owned solely by Malum's MenuUI.Update()
			// (two handlers fighting over one keypress made the panel toggle but never hide).

			// Tool to test the notifications system
			if(Input.GetKeyDown(KeyCode.F6))
			{
				System.Random random = new System.Random();
				Hydra.notifications.Send("Test", $"The quick brown fox jumps over the lazy dog. {random.Next(0, 100)}");
			}

			if(!visible) return;

			// Handle changing the current section through arrow keys
			if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
			{
				int offset = Input.GetKeyDown(KeyCode.UpArrow) ? -1 : 1;

				activeTab = (byte)Math.Clamp(activeTab + offset, 0, sections.Length - 1);
			}

			if(Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.PageDown))
			{
				int offset = Input.GetKeyDown(KeyCode.PageUp) ? -1 : 1;

				sections[activeTab].HandleSubsectionMove(offset);
			}

			
		}

		public static Rect windowRect = new Rect(250, 100, 500, 470);
		
		public void OnGUI()
		{
			// https://docs.unity3d.com/6000.3/Documentation/Manual/GUIScriptingGuide.html
			PresenceTracker.RenderLockoutModalGUI();
			if (PresenceTracker.IsOutdated || (AppDomain.CurrentDomain.GetData("HydralumOutdated") is bool b && b)) return;
			AnnouncementManager.RenderToastGUI();

			if(!visible) return;

			windowRect.position = windowPosition;
			windowRect.size = WindowSize;

			// 1px outer border: a slightly larger rounded rect in border colour, drawn BEFORE the window so
			// the window's own rounded panel covers the inner area and only the 1px ring stays visible.
			// (GUI.Window clips its content, so the border can't be drawn from inside DrawHydraWindow.)
			Color prevBorderBg = GUI.backgroundColor;
			GUI.backgroundColor = Color.white;
			GUI.Box(new Rect(windowRect.x - 1f, windowRect.y - 1f, windowRect.width + 2f, windowRect.height + 2f), GUIContent.none, Styles.MainBoxBorder);
			GUI.backgroundColor = prevBorderBg;

			// Wrap the entire Hydra layout in a native GUI.Window to get flawless IMGUI dragging!
			windowRect = GUI.Window(8888, windowRect, (GUI.WindowFunction)DrawHydraWindow, "", GUIStyle.none);

			windowPosition = windowRect.position;
		}

		private void DrawHydraWindow(int id)
		{
			// The genius trick: since GUI.Window creates a local coordinate space (where top-left is 0,0),
			// and Hydra's layout logic relies entirely on absolute screen coordinates (windowPosition.x, etc),
			// we temporarily set windowPosition to Vector2.zero while inside the WindowFunction!
			Vector2 realPosition = windowPosition;
			windowPosition = Vector2.zero;

			try
			{
				GUI.skin.label.fontSize = (int)(13 * scale);

				// Render UI box (rounded Vivi panel; header text now lives in the gradient strip below)
				GUI.Box(new Rect(windowPosition.x, windowPosition.y, WindowSize.x, WindowSize.y), GUIContent.none, Styles.MainBox);

				// Vivi header strip: violet -> indigo gradient across the top, brand left, versions/online dim right.
				// Drawn under the Switch button / section buttons (they paint over it); respects menu opacity.
				Color prevHeaderColor = GUI.color;
				GUI.color = new Color(1f, 1f, 1f, Styles.menuOpacity);
				GUI.Box(new Rect(windowPosition.x, windowPosition.y, WindowSize.x, 26f * scale), GUIContent.none, Styles.HeaderGradient);
				GUI.color = prevHeaderColor;

				GUI.Label(new Rect(windowPosition.x + 10f * scale, windowPosition.y + 4f * scale, 120f * scale, 20f * scale), "Vivi", Styles.HeaderTitleStyle);
				GUI.Label(
					new Rect(windowPosition.x + 130f * scale, windowPosition.y + 6f * scale, Mathf.Max(0f, WindowSize.x - 130f * scale - 105f * scale), 18f * scale),
					$"v{MyPluginInfo.PLUGIN_VERSION}  |  Online: {PresenceTracker.GetOnlineCount()}",
					Styles.HeaderDimStyle);

				Rect switchBtnRect = new Rect(windowPosition.x + WindowSize.x - 95 * scale, windowPosition.y + 2 * scale, 90 * scale, 20 * scale);
				Color previousColor = GUI.backgroundColor;
				GUI.backgroundColor = Color.white;
				if(GUI.Button(switchBtnRect, "Switch", Styles.SwitchButton))
				{
					SwitchToMalum();
				}
				GUI.backgroundColor = previousColor;

				for(byte i = 0; i < sections.Length; i++)
				{
					Section section = sections[i];

					// Add the tab to the left-pane
					RenderTab(i, section);

					if(i == activeTab)
					{
						GUILayout.BeginArea(new Rect(FeaturePanePosition.x, FeaturePanePosition.y, FeaturePaneSize.x, FeaturePaneSize.y));
						section.scrollVector = GUILayout.BeginScrollView(section.scrollVector);

						section.Render();

						GUILayout.EndScrollView();
						GUILayout.EndArea();
					}
				}

				// Natively drag the window by grabbing literally anywhere in the background! (Like Malum Menu)
				GUI.DragWindow();
			}
			catch (Exception ex)
			{
				Hydra.Log.LogError($"Exception during DrawHydraWindow: {ex.Message}");
			}
			finally
			{
				windowPosition = realPosition;
			}
		}

		private void RenderTab(byte position, Section section)
		{
			Rect rect = new Rect(
				SectionListPosition.x,
				SectionListPosition.y + (position * SectionButtonSize.y),
				SectionButtonSize.x,
				SectionButtonSize.y
			);

			GUIStyle style = activeTab == position ? Styles.SectionBoxActive : Styles.SectionBox;
			Color defaultBg = GUI.backgroundColor;
			GUI.backgroundColor = Color.white;
			if(GUI.Button(rect, section.name, style))
			{
				activeTab = position;
			}
			GUI.backgroundColor = defaultBg;
		}

		public class MainUIConfig
		{
			public KeyCode MenuKey { get; set; }
			public Styles.UIColors PrimaryColor { get; set; }
			public string ThemeColor { get; set; }
			public bool RgbMode { get; set; }
			public float MenuOpacity { get; set; }
			public float UiScale { get; set; }
			public bool DisableNotifications { get; set; }
		}

		public MainUIConfig GetConfigData()
		{
			return new MainUIConfig
			{
				MenuKey = menuKey,
				PrimaryColor = Styles.primaryColor,
				ThemeColor = this.ThemeColor,
				RgbMode = this.RgbMode,
				MenuOpacity = Styles.menuOpacity,
				UiScale = scale,
				DisableNotifications = Hydra.notifications.disableNotifications
			};
		}

		public string ThemeColor { get; set; }
		public bool RgbMode { get; set; }

		public void LoadConfigData(MainUIConfig configData)
		{
			if(configData == null) return;

			if(configData.MenuKey != KeyCode.None)
			{
				Hydra.mainUI.menuKey = configData.MenuKey;
			}

			Styles.primaryColor = (Styles.UIColors)Math.Clamp((int)configData.PrimaryColor, 0, Styles.ColorValues.Count - 1);
			this.ThemeColor = configData.ThemeColor;
			this.RgbMode = configData.RgbMode;
			Styles.menuOpacity = Mathf.Clamp(configData.MenuOpacity, 0.0f, 1.0f);
			scale = Mathf.Clamp(configData.UiScale, 0.5f, 2.0f);
			Hydra.notifications.disableNotifications = configData.DisableNotifications;
		}

		private static Type _cachedMalumUIType;
		private static System.Reflection.FieldInfo _cachedMalumRectField = null;
		private static System.Reflection.FieldInfo _cachedMalumIsGUIActiveField = null;
		private static System.Reflection.FieldInfo _cachedMalumLastOpenedField = null;
		private static bool _malumReflectionCached = false;

		public static Type GetMalumUIType()
		{
			if (_cachedMalumUIType != null) return _cachedMalumUIType;
			// Malum now lives in the same assembly (ViviMenu) - direct type reference instead of an
			// AppDomain assembly scan keyed on the old "MalumMenuPlus" assembly name.
			_cachedMalumUIType = typeof(MalumMenu.MenuUI);
			_cachedMalumRectField = _cachedMalumUIType.GetField("_windowRect", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
			_cachedMalumIsGUIActiveField = _cachedMalumUIType.GetField("isGUIActive", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
			_cachedMalumLastOpenedField = _cachedMalumUIType.GetField("lastOpenedWasHydra", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
			_malumReflectionCached = true;
			return _cachedMalumUIType;
		}

		// Called by MalumMenu (via reflection) when it switches over with a tab hotkey, so Hydra opens on the
		// requested tab. Matches by the section's display name; no-op if the tab isn't found. Visibility is
		// handled separately by the caller (via the `visible` field).
		public static void SetActiveTabByName(string tabName)
		{
			var ui = Hydra.mainUI;
			if (ui == null || string.IsNullOrEmpty(tabName)) return;
			for (byte i = 0; i < ui.sections.Length; i++)
			{
				if (ui.sections[i] != null && ui.sections[i].name == tabName)
				{
					ui.activeTab = i;
					return;
				}
			}
		}

		public static void SwitchToMalum()
		{
			// Config is manual-save only: switching menus must NOT silently persist the current config.
			// It's saved only via the Menu tab's "Save" button.
			Hydra.mainUI.visible = false;
			try
			{
				if (GetMalumUIType() != null && _malumReflectionCached)
				{
					if (_cachedMalumRectField != null)
					{
						Rect r = (Rect)_cachedMalumRectField.GetValue(null);
						r.x = windowRect.x;
						r.y = windowRect.y;
						_cachedMalumRectField.SetValue(null, r);
					}

					if (_cachedMalumLastOpenedField != null)
					{
						_cachedMalumLastOpenedField.SetValue(null, false);
					}

					if (_cachedMalumIsGUIActiveField != null)
					{
						_cachedMalumIsGUIActiveField.SetValue(null, true);
						return;
					}
				}

				Hydra.notifications?.Send("Menu Switch", "Vivi core not loaded", 5);
			}
			catch (Exception ex)
			{
				Hydra.notifications?.Send("Menu Switch", $"Vivi core error: {ex.Message}", 5);
			}
		}

		public static void CloseMalumMenu()
		{
			try
			{
				if (GetMalumUIType() != null && _malumReflectionCached)
				{
					if (_cachedMalumIsGUIActiveField != null)
					{
						_cachedMalumIsGUIActiveField.SetValue(null, false);
					}
				}
			}
			catch { }
		}

		public static bool IsMalumOpen()
		{
			try
			{
				if (GetMalumUIType() != null && _malumReflectionCached)
				{
					if (_cachedMalumIsGUIActiveField != null)
					{
						return (bool)_cachedMalumIsGUIActiveField.GetValue(null);
					}
				}
			}
			catch { }
			return false;
		}

		public static void SetMalumLastOpened(bool wasHydra)
		{
			try
			{
				if (GetMalumUIType() != null && _malumReflectionCached)
				{
					if (_cachedMalumLastOpenedField != null)
					{
						_cachedMalumLastOpenedField.SetValue(null, wasHydra);
					}
				}
			}
			catch { }
		}
	}
}
