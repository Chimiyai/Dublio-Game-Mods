using BepInEx;
using UnityEngine;
using System;
using System.IO;

[BepInPlugin("com.seninadin.needygirl.diagnostik", "Nihai Teşhis Aracı", "1.0.0")]
public class DiagnosticMod : BaseUnityPlugin
{
    void Awake()
    {
        Logger.LogInfo("--- NİHAİ TEŞHİS ARACI BAŞLATILDI ---");

        try
        {
            // Adım 1: BepInEx'in bize verdiği ana yolu test et
            string pluginsPath = Paths.PluginPath;
            Logger.LogInfo($"[TEŞHİS] Adım 1: Paths.PluginPath = '{pluginsPath}'");

            // Adım 2: İlk birleştirmeyi test et
            string modKlasoru = Path.Combine(pluginsPath, "TurkishDubbing");
            Logger.LogInfo($"[TEŞHİS] Adım 2: Mod klasör yolu = '{modKlasoru}'");

            // Adım 3: İkinci birleştirmeyi test et
            string sesKlasoru = Path.Combine(modKlasoru, "audio");
            Logger.LogInfo($"[TEŞHİS] Adım 3: Ses klasör yolu = '{sesKlasoru}'");

            // Adım 4: Klasörün varlığını kontrol et
            if (Directory.Exists(sesKlasoru))
            {
                Logger.LogInfo("[TEŞHİS] Adım 4: BAŞARILI! Ses klasörü bulundu.");

                // Adım 5: İçindeki dosyaları listele
                string[] dosyalar = Directory.GetFiles(sesKlasoru, "*.ogg", SearchOption.AllDirectories);
                Logger.LogInfo($"[TEŞHİS] Adım 5: Klasör içinde {dosyalar.Length} adet .ogg dosyası bulundu.");
                foreach (string dosya in dosyalar)
                {
                    Logger.LogInfo($"--> Bulunan dosya: {dosya}");
                }
            }
            else
            {
                Logger.LogError("[TEŞHİS] Adım 4: BAŞARISIZ! Ses klasörü bu yolda bulunamadı.");
            }
        }
        catch (Exception e)
        {
            Logger.LogError($"[TEŞHİS] KRİTİK HATA! Test sırasında bir istisna oluştu: {e.Message}");
            Logger.LogError(e.StackTrace);
        }

        Logger.LogInfo("--- TEŞHİS TAMAMLANDI ---");
    }
}