using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Si la escena guardada todavia no trae el slider de brillo, lo armamos copiando el de volumen
public static class BrightnessSliderFactory
{
    public static Slider Ensure(Slider existing, Slider volumeTemplate, UnityAction<float> onChanged,
        float yOffset = -66f, float growParent = 0f)
    {
        if (existing != null || volumeTemplate == null) return existing;

        Transform parent = volumeTemplate.transform.parent;

        // Buscamos el titulo del volumen antes de agregar hijos nuevos al padre
        GameObject volumeLabel = null;
        for (int i = 0; i < parent.childCount; i++)
        {
            var text = parent.GetChild(i).GetComponent<TMP_Text>();
            if (text != null && text.text.Replace(" ", "").ToUpperInvariant().StartsWith("VOLUMEN"))
            {
                volumeLabel = text.gameObject;
                break;
            }
        }

        // Copia del slider con sus eventos limpios para que no toque el volumen
        var sliderGo = Object.Instantiate(volumeTemplate.gameObject, parent);
        sliderGo.name = "Brillo general";
        ((RectTransform)sliderGo.transform).anchoredPosition += new Vector2(0f, yOffset);
        var slider = sliderGo.GetComponent<Slider>();
        slider.onValueChanged = new Slider.SliderEvent();
        slider.SetValueWithoutNotify(DisplaySettings.CurrentBrightness);
        slider.onValueChanged.AddListener(onChanged);

        if (volumeLabel != null)
        {
            var labelCopy = Object.Instantiate(volumeLabel, parent);
            labelCopy.name = "Brillo";
            ((RectTransform)labelCopy.transform).anchoredPosition += new Vector2(0f, yOffset);
            labelCopy.GetComponent<TMP_Text>().text = "B R I L L O";
        }

        // En la pausa agrandamos la tarjeta para que el slider nuevo quede adentro
        if (growParent > 0f && parent is RectTransform card)
            card.sizeDelta += new Vector2(0f, growParent);

        return slider;
    }
}
