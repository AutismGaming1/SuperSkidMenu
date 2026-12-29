using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using SuperSkidMenu.assets;
using SuperSkidMenu.modules;
using SuperSkidMenu.routines;
using SuperSkidMenu.ui;
using System.Collections.Generic;
using UnityEngine;

namespace SuperSkidMenu;

[BepInPlugin("com.autismgaming.superskidmenu", "SuperSkidMenu", "2.4.0.0")]
[BepInProcess("Among Us.exe")]
internal class SuperSkidMenuPlugin : BasePlugin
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
			PatchAllResilient();
		}
		catch
		{
			notifications.Send("Fatal Error", "Harmony patches failed to load, you are likely using an unsupported version. Check https://github.com/AutismGaming1/SuperSkidMenu for more information.", 9999);
			throw;
		}

		config.Initialize();

		Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} has loaded!");
	}

	private void PatchAllResilient()
	{
		// On Android some desktop-only patch targets can be missing or behave differently.
		// Apply patch classes one by one so a single failing patch does not take down the
		// whole menu; the failures are logged for diagnostics.
		int patchedClasses = 0;
		int failedClasses = 0;

		System.Collections.Generic.List<System.Type> allTypes = new System.Collections.Generic.List<System.Type>();
		try
		{
			allTypes.AddRange(typeof(SuperSkidMenuPlugin).Assembly.GetTypes());
		}
		catch(System.Reflection.ReflectionTypeLoadException e)
		{
			Log.LogError($"Some SuperSkidMenu types failed to load on this platform: {e.Message}");
			foreach(System.Type loadedType in e.Types)
			{
				if(loadedType != null) allTypes.Add(loadedType);
			}
		}

		foreach(System.Type type in allTypes)
		{
			try
			{
				object[] patchAttributes = type.GetCustomAttributes(typeof(HarmonyPatch), true);
				if(patchAttributes.Length == 0) continue;

				harmony.CreateClassProcessor(type).Patch();
				patchedClasses++;
			}
			catch(System.Exception e)
			{
				failedClasses++;
				Log.LogError($"Failed to apply Harmony patches for {type.FullName}: {e}");
			}
		}

		Log.LogInfo($"Harmony patches applied: {patchedClasses} classes succeeded, {failedClasses} failed.");

		if(patchedClasses == 0)
		{
			// No class-level patches found or all failed: use the regular entry point so the
			// original error handling (and any method-level patches) still runs.
			harmony.PatchAll();
		}
	}

	public static void Eject()
	{
		harmony.UnpatchSelf();

		Object.Destroy(mainUI);
		Object.Destroy(notifications);
		Object.Destroy(modules);
		Object.Destroy(routines);

		ModManager.Instance.ModStamp.enabled = false;
		ModManager.Instance.gameObject.SetActive(false);
	}

	[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Awake))]
	class OnGameLoad
	{
		public static void Postfix()
		{
			int broadcastVersion = Constants.GetBroadcastVersion();

			if(!GameAssets.BroadcastVersions.ContainsKey(broadcastVersion))
			{
				Log.LogWarning($"BroadcastVersion list is missing broadcast version {broadcastVersion}");

				GameAssets.BroadcastVersions.Add(broadcastVersion, ReferenceDataManager.Instance.Refdata.userFacingVersion);
			}

			Log.LogInfo("Adding mod stamp");
			ModManager.Instance.ShowModStamp();
		}
	}
}