using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static HospitalKit;

public static class HospitalBuilder
{
    public const string Menu = "Assets/Scenes/MainMenu.unity";
    public const string Level = "Assets/Scenes/HospitalNivel1.unity";

    [MenuItem("Ecos/Reconstruir escenas del hospital")]
    private static void Rebuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorUtility.DisplayDialog("Reconstruir hospital",
            "Se reemplazarán las dos escenas guardadas por los planos del editor. Los cambios manuales se perderán.",
            "Reconstruir", "Cancelar")) return;
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
    }

    public static void Build()
    {
        NewScene("Theme");
        HospitalWards.Menu(CameraAt(null, new(-1.1f,1.42f,-4.3f), 5));
        HospitalUI.BuildMenu(new GameObject("Inicio").AddComponent<MainMenuController>());
        SaveScene(Menu);

        NewScene("MusicaDeFondo");
        var effects = new GameObject("Efectos").AddComponent<SimpleObjectPool>();
        effects.gameObjectToPool = Load<GameObject>("Prefabs/ChispaLuz.prefab");
        var first = Group(null, "01 · Admisión");
        var second = Group(null, "02 · Mantenimiento", new(0, 4, 0));
        var third = Group(null, "03 · Pediatría", new(0, 8, 0));
        var fourth = Group(null, "04 · Aislamiento", new(0, 12, 0));
        var fifth = Group(null, "05 · Morgue", new(0, 16, 0));

        HospitalShell.Admissions(first);
        HospitalShell.Maintenance(second);
        HospitalShell.Pediatrics(third);
        HospitalShell.Isolation(fourth);
        HospitalShell.Morgue(fifth);
        HospitalLocks.Build(first, second, third, fourth);

        var clue1 = HospitalWards.First(first, effects);
        HospitalWards.Second(second, effects);
        HospitalWards.Third(third, effects);
        var clue4 = HospitalWards.Fourth(fourth, effects);
        var game = new GameObject("Hospital Roy H. Glover").AddComponent<GameManager>();
        HospitalWards.Fifth(fifth, effects, game);

        BuildPlayer(game, clue1, clue4);
        BuildSebastian(game);
        BuildHorrorSystems(game);
        HospitalUI.BuildHUD();

        var visibility = game.gameObject.AddComponent<WardVisibility>();
        visibility.player = game.movement.transform;
        visibility.floors = new[] { first.gameObject, second.gameObject, third.gameObject, fourth.gameObject, fifth.gameObject };
        visibility.stairs = new[] {
            HospitalStairs.Build(new(24, 0, 3.2f), 0, 2).gameObject,
            HospitalStairs.Build(new(8, 4, -3.2f), 180, 3).gameObject,
            HospitalStairs.Build(new(26.5f, 8, 19.2f), 0, 4).gameObject,
            HospitalStairs.Build(new(7f, 12, 12.8f), 180, 5).gameObject
        };
        visibility.arrivals = new[] {
            Sound("PipeKnock"),
            Sound("IndustrialClangSH"),
            Sound("LlantoTenebroso"),
            Sound("DistantScream"),
            Sound("LlantoTenebroso")
        };
        SaveScene(Level);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Menu,true), new EditorBuildSettingsScene(Level,true) };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Level);
        Debug.Log("Hospital montado. Cinco plantas (hasta la Morgue) y cuatro escaleras.");
    }

    private static void SaveScene(string path)
    {
        if (!EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path))
            throw new System.IO.IOException("No se pudo guardar " + path);
    }

    private static void NewScene(string music)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.15f, .18f, .20f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .066f;
        RenderSettings.fogColor = new Color(.032f, .048f, .054f);
        new GameObject("Controles", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var audio = new GameObject("Sonido").AddComponent<AudioManager>();
        audio.soundtrack = Music(music);
        audio.wind = Music("Wind");
        var volume = new GameObject("Atmósfera").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = HospitalLighting.Profile(false);
    }

    private static Camera CameraAt(Transform parent, Vector3 pos, float yaw)
    {
        var t = Group(parent, "Cámara", pos, yaw);
        t.tag = "MainCamera";
        var cam = t.gameObject.AddComponent<Camera>();
        cam.nearClipPlane = .045f;
        cam.farClipPlane = 38;
        cam.fieldOfView = 65;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        t.gameObject.AddComponent<AudioListener>();
        var extra = cam.GetUniversalAdditionalCameraData();
        extra.renderPostProcessing = true;
        extra.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
        return cam;
    }

    private static void BuildPlayer(GameManager game, params HiddenCode[] clues)
    {
        var player = Group(null, "Player", new(-2,.03f,0), 90).gameObject;
        player.tag = "Player";
        var body = player.AddComponent<CharacterController>();
        body.height = 1.8f;
        body.center = Vector3.up*.9f;
        body.radius = .32f;
        body.stepOffset = .28f;
        body.slopeLimit = 45;
        var eyes = Group(player.transform, "Mirada", Vector3.up*1.65f);
        var cam = CameraAt(eyes, Vector3.zero, 0);
        var movement = player.AddComponent<PlayerMovement>();
        movement.cameraHolder = eyes;
        movement.footstepSource = player.AddComponent<AudioSource>();
        movement.footstepClips = new[]{ Sound("Step") };
        movement.tiredClip = Sound("Heartbeat");
        var interaction = player.AddComponent<PlayerInteraction>();
        interaction.playerCamera = cam.transform;

        var holder = Group(cam.transform, "Videocámara");
        var audio = holder.gameObject.AddComponent<AudioSource>();
        var lamp = holder.gameObject.AddComponent<Light>();
        lamp.type = LightType.Spot;
        lamp.spotAngle = 76;
        lamp.innerSpotAngle = 35;
        lamp.range = 18;
        lamp.intensity = 8;
        lamp.enabled = false;
        var volume = holder.gameObject.AddComponent<Volume>();
        volume.sharedProfile = HospitalLighting.Profile(true);
        volume.isGlobal = true;
        volume.priority = 10;
        volume.weight = 0;

        var night = holder.gameObject.AddComponent<NightVisionController>();
        night.infraredLight = lamp;
        night.battery = player.AddComponent<CameraBattery>();
        night.nightVisionVolume = volume;
        night.hiddenCodes = clues;
        night.audioSource = audio;
        night.turnOnClip = Sound("FluorescentBuzzSH");
        night.turnOffClip = Sound("Shutter");
        night.noBatteryClip = Sound("Error");

        var video = holder.gameObject.AddComponent<VideoCameraController>();
        video.cameraModel = Model(holder, "Camcorder", .28f, .42f, 0, -.32f).transform;
        video.cameraModel.localScale = Vector3.one * .43f;
        Save(video.cameraModel);
        video.nightVision = night;
        video.playerCamera = cam;
        video.audioSource = audio;
        video.raiseClip = video.lowerClip = Sound("Shutter");
        game.cameraControl = video;
        game.interaction = interaction;
        game.movement = movement;
    }

    private static void BuildSebastian(GameManager game)
    {
        var ghostRoot = Group(null, "Fantasma de Sebastián");
        var ghost = ghostRoot.gameObject.AddComponent<SebastianGhost>();
        ghost.player = game.movement.transform;
        ghost.playerMovement = game.movement;
        ghost.nightVision = game.cameraControl.nightVision;

        var model = BuildSebastianModel(ghostRoot, "ModeloSebastian", Vector3.zero, 0f, true);
        ghost.visualRoot = model.transform;
        ghost.animator = model.GetComponent<SebastianAnimator>();

        // Luz fria muy sutil que integra al fantasma con las sombras del hospital
        var aura = Group(ghostRoot, "Aura espectral", Vector3.up * 1.05f).gameObject.AddComponent<Light>();
        aura.type = LightType.Point;
        aura.range = 3.4f;
        aura.intensity = 0.36f;
        aura.color = new Color(0.54f, 0.68f, 0.64f);
        ghost.auraLight = aura;

        var voice = ghostRoot.gameObject.AddComponent<AudioSource>();
        voice.spatialBlend = 1f;
        voice.minDistance = 2f;
        voice.maxDistance = 18f;
        voice.rolloffMode = AudioRolloffMode.Linear;
        ghost.voiceSource = voice;

        var cry = ghostRoot.gameObject.AddComponent<AudioSource>();
        cry.spatialBlend = 1f;
        cry.minDistance = 2.5f;
        cry.maxDistance = 22f;
        cry.rolloffMode = AudioRolloffMode.Linear;
        cry.loop = true;
        ghost.crySource = cry;

        var heart = ghostRoot.gameObject.AddComponent<AudioSource>();
        heart.spatialBlend = 0f;
        ghost.heartbeatSource = heart;

        // Sonidos tenebrosos sacados del llanto real (sin efectos genericos de fantasma)
        ghost.sobClip = Sound("LlantoPersecucion");
        ghost.cryLoopClip = Sound("LlantoAnomalia");
        ghost.whisperClip = Sound("LlantoTenebroso");
        ghost.threatStingClip = Sound("LlantoPersecucion");
        ghost.heartbeatClip = Sound("Heartbeat");

        game.ghost = ghost;
        game.defeatSound = Sound("DistantScream");
    }

    private static void BuildHorrorSystems(GameManager game)
    {
        var fx = game.movement.gameObject.AddComponent<HorrorCameraFX>();
        fx.movement = game.movement;
        fx.ghost = game.ghost;
        fx.cameraTransform = game.cameraControl.playerCamera.transform;

        var amb = new GameObject("AmbienteTerror").AddComponent<HorrorAmbience>();
        amb.player = game.movement.transform;
        amb.eerieClips = new[]
        {
            Sound("PipeKnock"),
            Sound("MetalDrag"),
            Sound("GurneyRollSH"),
            Sound("IndustrialClangSH"),
            Sound("LlantoTenebroso")
        };
    }

    public static Material EnsureBloodMaterial(string matName, string texRelPath)
    {
        string path = $"Assets/Materials/{matName}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }
        mat.SetTexture("_BaseMap", Load<Texture2D>(texRelPath));
        mat.SetColor("_BaseColor", new Color(0.86f, 0.80f, 0.80f, 0.94f));
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.SetFloat("_Smoothness", 0.72f);
        mat.SetFloat("_Metallic", 0.05f);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.renderQueue = 3000;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    public static GameObject BuildSebastianModel(Transform parent, string name, Vector3 localPos, float yaw, bool addMist)
    {
        var shader = Shader.Find("Ecos/SebastianGhostURP");
        if (shader == null) throw new System.InvalidOperationException("No se encontró el shader Ecos/SebastianGhostURP.");

        var skinMat = EnsureGhostMaterial("SebastianSkinGhost", shader, "Textures/SebastianSkin_Albedo.png",
            new Color(0.82f, 0.85f, 0.82f, 1f), 0.1f, 0.94f, new Color(0.46f, 0.60f, 0.56f, 1f), 0.36f, 0.003f, 0.55f, 0.14f);
        var gownMat = EnsureGhostMaterial("SebastianGownGhost", shader, "Textures/SebastianGown_Albedo.png",
            new Color(0.78f, 0.82f, 0.78f, 1f), 0.28f, 0.90f, new Color(0.42f, 0.56f, 0.52f, 1f), 0.32f, 0.011f, 0.45f, 0.06f);
        var hairMat = EnsureGhostMaterial("SebastianHairGhost", shader, "Textures/SebastianHair_Albedo.png",
            new Color(0.70f, 0.72f, 0.74f, 1f), 0.18f, 0.96f, new Color(0.36f, 0.46f, 0.46f, 1f), 0.25f, 0.006f, 0.0f, 0.20f);
        var eyesMat = EnsureGhostMaterial("SebastianEyesGhost", shader, null,
            new Color(0.02f, 0.025f, 0.03f, 1f), 0.0f, 0.99f, new Color(0.72f, 0.84f, 0.80f, 1f), 0.30f, 0.0f, 0.0f, 1.45f);

        var source = Load<GameObject>("Models/SebastianGhost.dae");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
        go.name = name;
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        SkinnedMeshRenderer smr = null;
        foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            smr = r;
            r.updateWhenOffscreen = true;
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                string mname = mats[i] != null ? mats[i].name.ToLowerInvariant() : "";
                if (mname.Contains("eye")) mats[i] = eyesMat;
                else if (mname.Contains("gown")) mats[i] = gownMat;
                else if (mname.Contains("hair")) mats[i] = hairMat;
                else mats[i] = skinMat;
            }
            r.sharedMaterials = mats;
            Save(r);
        }

        var anim = go.AddComponent<SebastianAnimator>();
        anim.meshRenderer = smr;

        if (addMist)
        {
            var mistGo = Group(go.transform, "NieblaEspectral", Vector3.up * 0.45f).gameObject;
            var ps = mistGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.28f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.32f, 0.72f);
            main.startColor = new Color(0.55f, 0.66f, 0.63f, 0.14f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 60;

            var emission = ps.emission;
            emission.rateOverTime = 10f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.radius = 0.24f;
            shape.angle = 18f;

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.52f, 0.64f, 0.61f), 0f), new GradientColorKey(new Color(0.28f, 0.36f, 0.35f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.18f, 0.25f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = grad;

            var psr = mistGo.GetComponent<ParticleSystemRenderer>();
            var mistMat = EnsureMistMaterial();
            psr.sharedMaterial = mistMat;
            anim.mistParticles = ps;
        }

        Save(go);
        return go;
    }

    private static Material EnsureGhostMaterial(string name, Shader shader, string texRelPath,
        Color baseColor, float alphaCutoff, float opacity, Color rimColor, float rimStrength,
        float sway, float bottomFadeStrength, float specGlint)
    {
        string path = $"Assets/Materials/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        if (!string.IsNullOrEmpty(texRelPath))
        {
            var tex = Load<Texture2D>(texRelPath);
            mat.SetTexture("_BaseMap", tex);
        }
        mat.SetColor("_BaseColor", baseColor);
        mat.SetFloat("_AlphaCutoff", alphaCutoff);
        mat.SetFloat("_Opacity", opacity);
        mat.SetColor("_RimColor", rimColor);
        mat.SetFloat("_RimPower", 2.8f);
        mat.SetFloat("_RimStrength", rimStrength);
        mat.SetColor("_EmissionColor", new Color(0.018f, 0.028f, 0.026f, 1f));
        // En SkinnedMeshRenderer posOS.y es relativo a Hips (~0.635m): pies ~ -0.635, rodillas ~ -0.30
        mat.SetFloat("_BottomFadeMin", -0.65f);
        mat.SetFloat("_BottomFadeMax", -0.34f);
        mat.SetFloat("_BottomFadeStrength", bottomFadeStrength);
        mat.SetFloat("_SwayAmount", sway);
        mat.SetFloat("_SpecGlint", specGlint);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material EnsureMistMaterial()
    {
        const string path = "Assets/Materials/NieblaSebastian.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }
        mat.SetTexture("_BaseMap", Load<Texture2D>("Textures/ParticulaSuave.png"));
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3001;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    public static GameObject BuildBurnedBody(Transform parent, Vector3 localPos, float yaw)
    {
        const string matPath = "Assets/Materials/CuerpoQuemado.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        else
        {
            mat.shader = shader;
        }
        mat.SetTexture("_BaseMap", Load<Texture2D>("Textures/SebastianBurned_Albedo.png"));
        mat.SetColor("_BaseColor", new Color(0.85f, 0.82f, 0.80f, 1f));
        mat.SetFloat("_Smoothness", 0.16f);
        mat.SetFloat("_Metallic", 0.04f);
        EditorUtility.SetDirty(mat);

        var source = Load<GameObject>("Models/SebastianBurned.obj");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
        go.name = "CuerpoQuemadoSebastian";
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
        {
            r.sharedMaterial = mat;
            Save(r);
        }
        Save(go);
        return go;
    }
}
