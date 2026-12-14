using UnityEngine;
using static HospitalKit;

// Los tableros miran hacia su eje -Z local. Asi se leen de izquierda a derecha en ambos muros.
internal static class HospitalLocks
{
    private static readonly Color Ivory = new Color32(245, 232, 194, 255);

    public static void Build(Transform first, Transform second, Transform third, Transform fourth)
    {
        var access = Door(first, 24, 3.2f, 0, 2);
        Keypad(first, access, 25.5f, 3.02f, 0, "1985",
            "CÓDIGO\nAño del incidente",
            "Introduce el año del incidente en el teclado numérico.",
            "Acceso autorizado. Sube al piso 2.");

        var generator = Panel(second, 24, null);
        var circuit = Panel(second, 16, generator);
        var ward = Door(second, 8, -3.2f, 180, 3);
        KeyCabinet(second, circuit, ward);

        var isolationDoor = Door(third, 26.5f, 19.2f, 0, 4);
        Keypad(third, isolationDoor, 28.05f, 19.02f, 0, "0317",
            "CÓDIGO\nHora del incendio",
            "Introduce la hora del incidente del expediente de Sebastián.",
            "Acceso autorizado. Sube al piso 4 (Aislamiento).");

        var morgueDoor = Door(fourth, 7f, 12.8f, 180, 5);
        Keypad(fourth, morgueDoor, 5.5f, 12.98f, 180, "4019",
            "CÓDIGO\nAcceso a la Morgue",
            "Busca el código oculto del ala incendiada con visión nocturna (F).",
            "Acceso autorizado. Sube al piso 5 (Morgue).");

        // Configure bloquea cada puerta y establece su pista en la instancia de escena.
        Save(access);
        Save(ward);
        Save(isolationDoor);
        Save(morgueDoor);
    }

    private static DoorController Door(Transform floor, float x, float z, float yaw, int destination)
    {
        var frame = Group(floor, $"Escalera al piso {destination}", new(x, 0, z), yaw);
        var door = Prop(frame, "PuertaHospital", -1, 0).GetComponent<DoorController>();
        door.SetOpenAngle(-90);
        Sign(frame, $"ESCALERA    /    PISO  0{destination}", 0, 2.968f, -.113f, 0, 2.17f, .31f);

        // Los herrajes cuelgan de la bisagra para acompanar el giro de la hoja.
        var hinge = door.transform.Find("Hinge");
        foreach (int side in new[] { -1, 1 })
        {
            var face = Group(hinge, "Protecciones", new(1, 0, side * .05f), side == -1 ? 0 : 180);
            Shape(face, "Plancha de impacto", new(0, .215f, -.009f), new(1.95f, .37f, .018f), "AceroMedico");
            Shape(face, "Defensa para camillas", new(0, .85f, -.026f), new(1.94f, .108f, .052f), "EsmalteVerde");
            Shape(face, "Marco", new(0, 1.84f, -.013f), new(.59f, .84f, .026f), "MetalOscuro");
            Shape(face, "Visor opaco", new(0, 1.84f, -.028f), new(.516f, .763f, .014f), "VidrioMedico");
            Shape(face, "Cerradura", new(-side * .82f, 1.09f, -.012f), new(.145f, .315f, .024f), "AceroMedico");
            Shape(face, "Manilla", new(-side * .74f, 1.05f, -.082f), new(.238f, .036f, .04f), "MetalOscuro");
        }
        Shape(hinge, "Pomo interior", new(1.82f, 1.05f, .08f), new(.09f, .09f, .15f), "AceroMedico", false, PrimitiveType.Sphere);
        if (destination == 3)
        {
            Sign(hinge, "ACCESO CON LLAVE", 1, 1.22f, -.078f, 0, 1.18f, .2f);
            Accent(frame, new(.44f, 1.98f, -.86f));
        }
        return door;
    }

    private static void Keypad(Transform floor, DoorController access, float px, float pz, float yaw,
        string code, string signText, string lockHint, string unlockMsg)
    {
        var keypad = Prop(floor, "TecladoNumerico", px, pz, yaw, 1.4f).GetComponent<KeypadPuzzle>();
        keypad.Configure(access, code, lockHint, unlockMsg);
        Save(keypad);
        var t = keypad.transform;
        Shape(t, "Soporte", new(0, 0, .07f), new(.325f, .42f, .064f), "MetalOxidado");
        Shape(t, "Matriz", new(0, -.036f, -.044f), new(.246f, .269f, .008f), "GomaNegra");
        const string keys = "123456789*0#";
        for (int i = 0; i < keys.Length; i++)
        {
            float x = (i % 3 - 1) * .078f;
            float y = .059f - i / 3 * .063f;
            Shape(t, "Tecla", new(x, y, -.056f), new(.066f, .051f, .019f), "MetalOscuro");
            Text(t, keys[i].ToString(), new(x, y, -.067f), 0, .049f, .042f, Ivory);
        }
        Sign(t, signText, .12f, .45f, .07f, 0, 1.07f, .35f);
        Accent(t, new(.04f, .42f, -.58f));
    }

    private static HospitalPanel Panel(Transform floor, float x, HospitalPanel previous)
    {
        bool generator = previous == null;
        string title = generator ? "01    /    GENERADOR" : "02    /    CIRCUITO";
        string clue = generator
            ? "Activa las bombas antes que las luces.\nDeja la ventilación para el final."
            : "Enciende los tres pilotos. Cada botón\ninvierte su luz y las luces vecinas.";

        var t = Group(floor, title, new(x, 1.46f, -3.12f), 180);
        var panel = t.gameObject.AddComponent<HospitalPanel>();
        Shape(t, "Gabinete", new(0, 0, -.097f), new(1.59f, 1.18f, .194f), "MetalOxidado", true);
        Shape(t, "Frente", new(0, 0, -.21f), new(1.52f, 1.105f, .04f), "EsmalteVerde");
        Shape(t, "Instrucciones", new(0, .342f, -.242f), new(1.43f, .31f, .026f), "MetalOscuro");
        Sign(t, title, 0, .813f, -.027f, 0, 1.94f, .32f);
        Text(t, clue, new(0, .345f, -.26f), 0, 1.37f, .256f, Ivory);

        string[] labels = { "VENTILACIÓN", "BOMBAS", "LUCES" };
        var lights = new Renderer[3];
        for (int i = 0; i < 3; i++)
        {
            float offset = (i - 1) * .465f;
            var channel = Group(t, $"Canal {i + 1}", new(offset, 0, -.23f));
            Shape(channel, "Aro del piloto", new(0, .07f, -.012f), new(.138f, .138f, .048f), "AceroMedico", false, PrimitiveType.Sphere);
            lights[i] = Shape(channel, "Piloto", new(0, .07f, -.028f), new(.102f, .102f, .075f), "GomaNegra", false, PrimitiveType.Sphere).GetComponent<Renderer>();
            Shape(channel, "Bisel", new(0, -.174f, -.02f), new(.31f, .261f, .04f), "GomaNegra");
            Shape(channel, "Pulsador", new(0, -.174f, -.059f), new(.257f, .21f, .058f), generator ? "RojoMedico" : "AzulMedico");
            Text(channel, (i + 1).ToString(), new(0, -.174f, -.092f), 0, .214f, .182f, Ivory);
            Shape(channel, "Etiqueta", new(0, -.415f, -.009f), new(.437f, .118f, .02f), "MetalOscuro");
            Text(channel, generator ? labels[i] : $"LÍNEA  0{i + 1}", new(0, -.415f, -.023f), 0, .412f, .095f, Ivory);

            // Basta apuntar al boton, su etiqueta o su piloto para accionar ese canal.
            var hit = channel.gameObject.AddComponent<BoxCollider>();
            hit.center = new(0, -.168f, -.047f);
            hit.size = new(.44f, .638f, .095f);
            channel.gameObject.AddComponent<PanelButton>().Configure(panel, i);
        }
        panel.Configure(previous, lights, Mat("GomaNegra"), Mat("LedVerde"),
            Sound("TypewriterKeyRE"), Sound("Unlock"), Sound("Error"));
        Accent(t, new(0, .64f, -1.01f));
        return panel;
    }

    private static void KeyCabinet(Transform floor, HospitalPanel circuit, DoorController ward)
    {
        var box = Group(floor, "Custodia de llaves", new(0, 1.46f, 3.12f));
        Sign(box, "LLAVE   /   PISO  03", 0, .603f, -.027f, 0, 1.63f, .287f);
        Shape(box, "Respaldo", new(0, 0, -.049f), new(.69f, .816f, .098f), "RojoMedico", true);
        Shape(box, "Fondo", new(0, 0, -.107f), new(.578f, .704f, .021f), "GomaNegra");
        foreach (int side in new[] { -1, 1 })
        {
            Shape(box, "Costado", new(side * .307f, 0, -.145f), new(.056f, .768f, .122f), "MetalOxidado");
            Shape(box, "Reborde", new(0, side * .365f, -.145f), new(.57f, .046f, .122f), "RojoMedico");
        }
        Shape(box, "Gancho", new(0, .215f, -.178f), new(.036f, .036f, .132f), "AceroMedico");
        Text(box, "SEGURO ELÉCTRICO", new(0, -.276f, -.126f), 0, .515f, .071f, Ivory);

        var key = Group(box, "Llave de Pediatría", new(0, 0, -.199f));
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI / 4;
            var rim = Shape(key, "Aro", new(-.084f * Mathf.Sin(angle), .16f + .084f * Mathf.Cos(angle), 0),
                new(.08f, .034f, .027f), "PilaAmarilla");
            rim.transform.localRotation = Quaternion.Euler(0, 0, 45 * i);
        }
        Shape(key, "Vástago", new(0, -.052f, 0), new(.039f, .26f, .033f), "PilaAmarilla");
        Shape(key, "Diente largo", new(.046f, -.148f, 0), new(.086f, .039f, .028f), "PilaAmarilla");
        Shape(key, "Diente corto", new(.032f, -.088f, 0), new(.048f, .034f, .028f), "PilaAmarilla");
        key.gameObject.AddComponent<BoxCollider>().size = new(.555f, .679f, .104f);
        key.gameObject.AddComponent<WardKey>().Configure(circuit, ward, Sound("ItemPickupRE"));
        Accent(box, new(.09f, .36f, -.704f));
    }

    private static void Accent(Transform t, Vector3 position)
    {
        var light = Group(t, "Luz de servicio", position).gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, .785f, .53f);
        light.range = 2.3f;
        light.intensity = 1.25f;
        light.shadows = LightShadows.None;
    }
}
