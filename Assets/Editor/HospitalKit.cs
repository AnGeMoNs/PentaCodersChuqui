using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Herramientas de montaje. Todas las medidas son locales al piso y estan en metros.
internal static class HospitalKit
{
    public static Transform Group(Transform parent, string name, Vector3 position = default, float yaw = 0)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = position;
        t.localRotation = Quaternion.Euler(0, yaw, 0);
        return t;
    }

    public static T Load<T>(string file) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>("Assets/" + file);
        if (!asset) throw new InvalidOperationException("Falta Assets/" + file);
        return asset;
    }

    public static Material Mat(string name) => Load<Material>($"Materials/{name}.mat");
    public static AudioClip Sound(string name) => LoadAudio($"Audio/SFX/{name}");
    public static AudioClip Music(string name) => LoadAudio($"Audio/Music/{name}");

    private static AudioClip LoadAudio(string basePath)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/" + basePath + ".wav")
                ?? AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/" + basePath + ".mp3");
        if (!clip) throw new InvalidOperationException("Falta Assets/" + basePath + " (.wav o .mp3)");
        return clip;
    }

    public static GameObject Shape(Transform parent, string name, Vector3 position, Vector3 size,
        string material, bool solid = false, PrimitiveType type = PrimitiveType.Cube)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = Mat(material);
        if (!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    public static GameObject Prop(Transform parent, string name, float x, float z, float yaw = 0, float y = 0)
    {
        var original = Load<GameObject>("Prefabs/" + name + ".prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(original, parent);
        go.transform.localPosition = new(x, y, z);
        go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        if (name == "Escombros")
        {
            var renderer = go.GetComponentInChildren<Renderer>();
            renderer.sharedMaterial = Mat("HormigonRoto");
            Save(renderer);
        }
        if (name == "Pila") go.transform.localScale = Vector3.one * .62f;
        Save(go.transform);
        return go;
    }

    public static void Save(Object obj) => PrefabUtility.RecordPrefabInstancePropertyModifications(obj);

    // Los OBJ conservan sus grupos originales. Se traducen una vez a materiales URP.
    private static Material Surface(string slot, string model)
    {
        string name = slot.ToLowerInvariant().Split(' ')[0];
        return Mat(name switch
        {
            "paint" or "green" => "EsmalteVerde",
            "steel" => "AceroMedico",
            "rust" => "MetalOxidado",
            "linen" => "SabanaHospital",
            "wood" => model == "Teddy" ? "Peluche" : "MaderaAntigua",
            "paper" => "PapelAntiguo",
            "red" => "RojoMedico",
            "yellow" => "PilaAmarilla",
            "glass" => "VidrioMedico",
            "blue" => "AzulMedico",
            "white" or "porcelain" => "PorcelanaMedica",
            "light" => "LuzFluorescente",
            "vinyl" => "ViniloOscuro",
            "cardboard" => "CartonArchivo",
            "rubber" => "GomaNegra",
            _ => "MetalOscuro"
        });
    }

    public static GameObject Model(Transform parent, string name, float x, float z, float yaw = 0,
        float y = 0, bool solid = false)
    {
        var source = Load<GameObject>($"Models/{name}.obj");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>())
        {
            r.sharedMaterials = r.sharedMaterials.Select(m => Surface(m.name, name)).ToArray();
            Save(r);
        }
        if (solid)
        {
            var b = go.GetComponentInChildren<Renderer>().bounds;
            var col = go.AddComponent<BoxCollider>();
            col.center = go.transform.InverseTransformPoint(b.center);
            col.size = b.size;
        }
        go.transform.localPosition = new(x, y, z);
        go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        Save(go.transform);
        return go;
    }

    public static TextMeshPro Text(Transform parent, string content, Vector3 pos, float yaw,
        float width, float height, Color color)
    {
        var go = new GameObject("Rótulo", typeof(RectTransform), typeof(TextMeshPro));
        var text = go.GetComponent<TextMeshPro>();
        var rect = text.rectTransform;
        rect.SetParent(parent, false);
        rect.localPosition = pos;
        rect.localRotation = Quaternion.Euler(0, yaw, 0);
        rect.sizeDelta = new(width, height);
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.enableAutoSizing = true;
        text.fontSizeMin = .12f;
        text.fontSizeMax = height * 10;
        text.text = content;
        return text;
    }

    public static void Sign(Transform parent, string caption, float x, float y, float z, float yaw,
        float width = 2.4f, float height = .36f, string material = "MetalOscuro")
    {
        var t = Group(parent, caption.Split('\n')[0], new(x, y, z), yaw);
        Shape(t, "Borde", Vector3.zero, new(width, height, .045f), "AceroMedico");
        Shape(t, "Placa", new(0, 0, -.025f), new(width - .028f, height - .028f, .018f), material);
        Shape(t, "Franja", new(-width / 2 + .048f, 0, -.037f), new(.06f, height - .032f, .01f), "PilaAmarilla");
        Text(t, caption, new(.028f, .006f, -.046f), 0, width - .24f, height * .68f, new Color32(218, 222, 193, 255));
    }

    public static void Paper(Transform parent, Vector3 pos, float yaw)
    {
        var page = Shape(parent, "Ficha clínica", pos, new(.267f, .374f, 1), "FichaClinica", false, PrimitiveType.Quad);
        page.transform.localRotation = Quaternion.Euler(90, yaw, 0);
    }

    public static void Debris(Transform parent, float x, float z, int seed)
    {
        var rng = new System.Random(seed);
        float Offset() => (float)rng.NextDouble() - .5f;
        var junk = Group(parent, "Papeles y yeso", new(x, 0, z));
        for (int i = 0; i < 5; i++)
            Paper(junk, new(Offset()*2, .004f+i*.001f, Offset()*1.4f), Offset()*360);
        for (int i = 0; i < 10; i++)
        {
            float s = .07f + .1f * Offset();
            var chip = Shape(junk, "Yeso", new(Offset()*2.2f, .006f, Offset()*1.2f),
                new(s*1.6f, s*.42f, s), "HormigonRoto");
            chip.transform.localRotation = Quaternion.Euler(12, Offset()*360, 7);
        }
    }
}
