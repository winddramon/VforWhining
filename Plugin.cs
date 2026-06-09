using BepInEx;
using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace VforWhining
{
    [BepInPlugin("Yoshiko_G.VforWhining", "VforWhining", "1.1.0")]
    public class VforWhiningMain : BaseUnityPlugin
    {
        
        private void Awake()
        {
            Harmony harmony = new Harmony("Yoshiko_G.VforWhining");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(PlayerCamera), "HandleInput")]
    class PlayerCamera_HandleInput_Patch
    {
        static void Postfix(PlayerCamera __instance)
        {
            //Debug.Log("监测到执行");
            var checkKeyCode = KeyBinds.GetBind("whining") != KeyCode.None ? KeyBinds.GetBind("whining") : KeyCode.V;
            if (Input.GetKeyDown(checkKeyCode))
            {
                //Debug.Log("监测到按下");
                PantSound pantSound = __instance.body.GetComponent<PantSound>();
                var bodyField = AccessTools.Field(typeof(PantSound), "body");
                if (bodyField != null)
                {
                    var body = bodyField.GetValue(pantSound) as Body;
                    if (body != null)
                    {
                        if (body.eatTime > 0f || !body.conscious)
                        {
                            return;
                        }
                        body.eatTime = 0.5f;
                        //Debug.Log("键值为：" + pantSound.painSounds[Random.Range(0, pantSound.painSounds.Length)]);
                        Sound.Play(pantSound.painSounds[Random.Range(0, pantSound.painSounds.Length)], __instance.body.transform.position, false, true, null, 1f, 1f, false, false);
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(Settings), "DefaultSettings")]
    class Settings_DefaultSettings_Patch
    {
        static List<Setting> Postfix(List<Setting> __result)
        {
            //Debug.Log("监测到执行");
            SettingKeybind settingKeybind99 = new SettingKeybind();
            settingKeybind99.name = "whining";
            settingKeybind99.value = KeyCode.V;
            settingKeybind99.apply = delegate ()
            {
            };
            settingKeybind99.category = Setting.SettingCategory.Input;
            __result.Add(settingKeybind99);
            //File.WriteAllText(Application.persistentDataPath + "/已执行.json", "a");
            return __result;
        }
    }

    [HarmonyPatch(typeof(Locale), "LoadLanguage")]
    class Locale_LoadLanguage_Patch
    {
        static void Postfix()
        {
            Locale.currentLang.other.Add("gamesetwhining", "Whining");
        }
    }
}