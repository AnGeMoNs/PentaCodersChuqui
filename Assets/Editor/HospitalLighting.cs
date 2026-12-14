using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static HospitalKit;

internal static class HospitalLighting
{
    // Cada efecto debe persistir como subrecurso del perfil al cerrar Unity.
    private static T Effect<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet<T>(out var current)) return current;
        var component = profile.Add<T>();
        AssetDatabase.AddObjectToAsset(component, profile);
        return component;
    }

    public static VolumeProfile Profile(bool infrared)
    {
        string path = infrared ? "Assets/Settings/NightVisionProfile.asset" : "Assets/Settings/Hospital.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        profile.components.RemoveAll(c => c == null);
        var color = Effect<ColorAdjustments>(profile);
        color.postExposure.Override(infrared ? 1.65f : .05f);
        color.colorFilter.Override(infrared ? new Color(.49f,1,.56f) : new Color(.92f,.97f,.98f));
        color.contrast.Override(infrared ? 15 : 13);
        color.saturation.Override(infrared ? -70 : -18);
        Effect<Vignette>(profile).intensity.Override(infrared ? .42f : .35f);
        Effect<FilmGrain>(profile).intensity.Override(infrared ? .52f : .22f);
        if (!infrared)
        {
            var bloom = Effect<Bloom>(profile);
            bloom.threshold.Override(.96f);
            bloom.intensity.Override(.32f);
            bloom.scatter.Override(.61f);
            Effect<Tonemapping>(profile).mode.Override(TonemappingMode.Neutral);
        }
        foreach (var c in profile.components) EditorUtility.SetDirty(c);
        EditorUtility.SetDirty(profile);
        return profile;
    }

    public static Light Glow(Transform t, Vector3 position, Color color, float power, float range)
    {
        var light = Group(t, "Luz local", position).gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = power;
        light.range = range;
        return light;
    }

    public static FlickeringLight Lamp(Transform parent, float x, float z, SimpleObjectPool pool = null, bool amber = false)
    {
        var lamp = Prop(parent, "LuzParpadeante", x, z, 0, 3.1f);
        var light = lamp.GetComponent<Light>();
        light.type = LightType.Spot;
        light.range = 7;
        light.spotAngle = 134;
        light.innerSpotAngle = 61;
        light.intensity = 11;
        light.color = amber ? new Color(1,.71f,.44f) : new Color(.73f,.93f,.96f);
        light.shadows = LightShadows.Soft;
        light.shadowStrength = .72f;
        light.shadowNormalBias = .16f;
        // El foco apunta al suelo. La carcasa se mantiene paralela al cielo.
        lamp.transform.localRotation = Quaternion.Euler(90,0,0);
        foreach (Transform piece in lamp.transform)
        {
            piece.localRotation = Quaternion.Euler(-90,0,0);
            piece.localPosition = piece.localRotation * piece.localPosition;
            piece.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Save(piece);
            Save(piece.GetComponent<Renderer>());
        }
        var flicker = lamp.GetComponent<FlickeringLight>();
        flicker.enabled = pool != null;
        flicker.minIntensity = 1.5f;
        flicker.maxIntensity = 14f;
        flicker.sparkPool = pool;
        Save(light);
        Save(lamp.transform);
        Save(flicker);
        return flicker;
    }

    public static void Dust(Transform t, float x, float z)
    {
        var ps = Prop(t, "PolvoAmbiental", x, z, 0, 1.55f).GetComponent<ParticleSystem>();
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new(6,2.7f,5);
        var main = ps.main;
        main.startSize = new ParticleSystem.MinMaxCurve(.009f,.026f);
        main.startSpeed = .035f;
        main.prewarm = true;
        Save(ps);
    }

    public static void Noise(Transform t, string name, float x, float z)
    {
        var trigger = Group(t, name, new(x, 1, z)).gameObject;
        var box = trigger.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new(3,2.5f,3);
        var source = trigger.AddComponent<AudioSource>();
        source.clip = Sound(name);
        source.playOnAwake = false;
        source.spatialBlend = .8f;
        source.volume = .4f;
        source.maxDistance = 10;
        trigger.AddComponent<WardSound>();
    }

    public static void Window(Transform parent, float x, float z, float yaw)
    {
        var t = Group(parent, "Ventanal tapiado", new(x,1.87f,z), yaw);
        Shape(t,"Marco",Vector3.zero,new(2.55f,1.57f,.1f),"MetalOscuro");
        Shape(t,"Cristal",new(0,0,-.056f),new(2.42f,1.43f,.035f),"VidrioMedico");
        for (int i = -1; i <= 1; i++)
            Shape(t,"Parteluz",new(.6f*i,0,-.09f),new(.042f,1.44f,.042f),"MetalOxidado");
        Shape(t,"Travesaño",new(0,.23f,-.09f),new(2.44f,.04f,.044f),"MetalOxidado");
        Shape(t,"Alféizar",new(0,-.79f,-.06f),new(2.7f,.075f,.27f),"PorcelanaMedica");
        foreach (int side in new[]{-1,1})
        {
            var board = Shape(t,"Tablón",new(0,side*.21f,-.15f+side*.024f),new(2.87f,.185f,.045f),"MaderaAntigua");
            board.transform.localRotation = Quaternion.Euler(0,0,side*13);
        }
        Glow(t,new(0,.24f,-.43f),new Color(.42f,.74f,1),1.75f,3.6f);
    }
}
