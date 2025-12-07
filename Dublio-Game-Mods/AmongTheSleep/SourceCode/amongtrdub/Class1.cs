using BepInEx;
using UnityEngine;
using HarmonyLib;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

[BepInPlugin("com.chimiya.amongthesleep.turkcedublaj.komando", "Among The Sleep TR Dublaj", "5.0.0")]
public class TurkishDubbingMod : BaseUnityPlugin
{
    internal static Dictionary<string, AudioClip> TurkishClips = new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);

    void Awake()
    {
        StartCoroutine(LoadAllTurkishClips());

        new Harmony("com.chimiya.amongthesleep.komando.patcher").PatchAll();
    }

    IEnumerator LoadAllTurkishClips()
    {
        string audioPath = Path.Combine(Paths.PluginPath, "TRdub");
        audioPath = Path.Combine(audioPath, "ses");

        if (Directory.Exists(audioPath))
        {
            Logger.LogInfo("Türkçe ses dosyaları aranıyor...");
            foreach (string filePath in Directory.GetFiles(audioPath, "*.ogg", SearchOption.AllDirectories))
            {
                string assetName = Path.GetFileNameWithoutExtension(filePath);
                WWW www = new WWW("file:///" + filePath);
                yield return www;
                if (www.error == null)
                {
                    TurkishClips[assetName] = www.GetAudioClip(false, false);
                    Logger.LogInfo($"'{assetName}' başarıyla yüklendi ve göreve hazır.");
                }
            }
        }
    }
}

[HarmonyPatch(typeof(AudioSource), "PlayOneShot", new Type[] { typeof(AudioClip), typeof(float) })]
class PlayOneShot_Commando_Patch
{
    [HarmonyPrefix]
    static bool Prefix(ref AudioClip clip)

    {
        if (clip != null && TurkishDubbingMod.TurkishClips.ContainsKey(clip.name))
        {
            clip = TurkishDubbingMod.TurkishClips[clip.name];
        }

        return true;
    }
}

[HarmonyPatch(typeof(AudioSource), "Play", new Type[] { })]
class Play_Commando_Patch
{
    [HarmonyPrefix]
    static bool Prefix(AudioSource __instance)
    {
        if (__instance.clip != null && TurkishDubbingMod.TurkishClips.ContainsKey(__instance.clip.name))
        {
            __instance.clip = TurkishDubbingMod.TurkishClips[__instance.clip.name];
        }

        return true;
    }
}

[HarmonyPatch(typeof(AudioSource), "set_clip")]
class SetClip_Commando_Patch
{
    [HarmonyPrefix]
    static bool Prefix(ref AudioClip value)
    {
        if (value != null && TurkishDubbingMod.TurkishClips.ContainsKey(value.name))
        {
            value = TurkishDubbingMod.TurkishClips[value.name];
        }

        return true;
    }
}