using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Control simple para el brillo general usando la exposicion de los volumenes URP
public static class DisplaySettings
{
    private const string PrefKey = "MasterBrightness";
    private const float MinOffset = -1.2f;
    private const float MaxOffset = 1.2f;

    // Guarda la exposicion original de cada volumen para no acumular cambios ni tocar el asset
    private static readonly Dictionary<int, float> baseExposures = new Dictionary<int, float>();
    private static float currentBrightness = -1f;

    public static float CurrentBrightness
    {
        get
        {
            if (currentBrightness < 0f)
                currentBrightness = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefKey, 0.5f));
            return currentBrightness;
        }
    }

    public static void ApplySavedBrightness() => SetBrightness(CurrentBrightness, false);

    public static void SetBrightness(float normalized, bool save = true)
    {
        currentBrightness = Mathf.Clamp01(normalized);
        if (save) PlayerPrefs.SetFloat(PrefKey, currentBrightness);

        float offset = Mathf.Lerp(MinOffset, MaxOffset, currentBrightness);
        var volumes = Object.FindObjectsByType<Volume>(FindObjectsSortMode.None);

        for (int i = 0; i < volumes.Length; i++)
        {
            var vol = volumes[i];
            if (vol == null || vol.sharedProfile == null) continue;

            // En tiempo de ejecucion se clona el perfil para no ensuciar el archivo del proyecto
            var prof = Application.isPlaying ? vol.profile : vol.sharedProfile;
            if (prof == null || !prof.TryGet(out ColorAdjustments color)) continue;

            int id = vol.GetInstanceID();
            if (!baseExposures.TryGetValue(id, out float baseExp))
            {
                baseExp = color.postExposure.value;
                baseExposures[id] = baseExp;
            }
            color.postExposure.Override(baseExp + offset);
        }
    }

    // Limpia la cache al cambiar de escena para que no queden IDs viejos
    public static void ResetCache() => baseExposures.Clear();
}
