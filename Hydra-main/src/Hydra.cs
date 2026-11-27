using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using HydraMenu.anticheat;
using HydraMenu.modules;
using HydraMenu.routines;
using HydraMenu.ui;
using UnityEngine;

namespace HydraMenu;

[BepInPlugin("com.vivi.hydra", "Vivi", MyPluginInfo.PLUGIN_VERSION)]
[BepInProcess("Among Us.exe")]
internal class Hydra : BasePlugin
{
	internal static new ManualLogSource Log;
	private static readonly Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
	public static readonly ConfigManager config = new ConfigManager();

	public static MainUI mainUI;
	public static NotificationManager notifications;
	public static ModuleManager modules;
	public static RoutineManager routines;

	public override void Load()
	{
		Log = base.Log;

		mainUI = AddComponent<MainUI>();
		notifications = AddComponent<NotificationManager>();
		modules = AddComponent<ModuleManager>();
		routines = AddComponent<RoutineManager>();

		try
		{
			// Patch ONLY this menu's own patch classes. In the merged ViviMenu assembly a bare PatchAll()
			// would patch every [HarmonyPatch] type in the assembly - including Malum's - so both entries
			// would double-apply the union of all patches. PatchClassProcessor no-ops on non-annotated types.
			foreach (var t in System.Reflection.Assembly.GetExecutingAssembly().GetTypes())
			{
				if (t.Namespace != null && t.Namespace.StartsWith("HydraMenu"))
				{
					new PatchClassProcessor(harmony, t).Patch();
				}
			}
		}
		catch
		{
			notifications.Send("Fatal Error", "Vivi: Harmony patches failed to load (unsupported game version?)", 9999);
			throw;
		}

		config.Initialize();
		Blacklist.Initialize();

		PresenceTracker.Start();

		Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} has loaded!");
	}

	public static void Eject()
	{
		harmony.UnpatchSelf();

		notifications.ClearNotifications();

		// Some modules and routines include cleanup in the OnDisable method, which we need to trigger
		foreach(Module module in ModuleManager.moduleList)
		{
			module.Enabled = false;
		}

		foreach(Routine routine in routines.routineList)
		{
			routine.Enabled = false;
		}

		Object.Destroy(mainUI);
		Object.Destroy(notifications);
		Object.Destroy(modules);
		Object.Destroy(routines);

		ModManager.Instance.ModStamp.enabled = false;
		ModManager.Instance.gameObject.SetActive(false);
	}
}