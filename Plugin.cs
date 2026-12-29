using BepInEx;
using HarmonyLib;
using StupidTemplate.Menu;
using UnityEngine;

namespace StupidTemplate
{
    [System.ComponentModel.Description(PluginInfo.Description)]
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class HarmonyPatches : BaseUnityPlugin
    {
        private Harmony menuHarmony;

        private void Awake()
        {
            GorillaTagger.OnPlayerSpawned(OnPlayerSpawned);
        }

        public void OnPlayerSpawned()
        {
            Settings.LoadPreferences();
            AppearanceSettings.Load();

            // Patch only the menu and its appearance animation. Do not activate unrelated template patches.
            if (menuHarmony == null)
            {
                menuHarmony = new Harmony(PluginInfo.GUID);
                menuHarmony.CreateClassProcessor(typeof(Main)).Patch();
                menuHarmony.CreateClassProcessor(typeof(AppearancePatches)).Patch();
            }
        }

        private void OnDestroy()
        {
            if (menuHarmony != null)
            {
                menuHarmony.UnpatchSelf();
                menuHarmony = null;
            }
        }

        private void Start()
        {
            Debug.Log("Loaded: " + PluginInfo.Name + " v" + PluginInfo.Version);
        }
    }
}
