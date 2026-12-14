using UnityEngine;
using static HospitalKit;
using static HospitalShell;

// La entrada esta en (0, 0, 0). El mismo modulo sirve para ambas orientaciones.
public static class HospitalStairs
{
    private const int Steps = 12;
    private const float Run = 4f;
    private const float Rise = 2f;
    private const float Width = 2.56f;

    public static Transform Build(Vector3 origin, float yaw, int targetFloor)
    {
        var root = Group(null, $"Escalera {targetFloor - 1} a {targetFloor}", origin, yaw);
        var shaft = Group(root, "Caja y descansos");
        Surface(shaft, "Acceso", new(0, -.1f, 1.2f), new(5.28f, .2f, 2.4f), "PisoHospital");
        Surface(shaft, "Descanso", new(0, 1.9f, 7.395f), new(5.28f, .2f, 1.99f), "PisoHospital");
        Surface(shaft, "Llegada", new(0, 3.6f, 1.2f), new(5.28f, .8f, 2.4f), "PisoHospital");
        Surface(shaft, "Cielo", new(0, 7.3f, 4.275f), new(5.6f, .2f, 8.55f), "TechoHospital");

        // El tabique central evita atajos y cierra el espacio bajo el tramo superior.
        Surface(shaft, "Fondo", new(0, 3.6f, 8.47f), new(5.28f, 7.2f, .16f), "ParedHospital");
        Surface(shaft, "Tabique", new(0, 3.6f, 4.4f), new(.16f, 7.2f, 4f), "HormigonRoto");
        Surface(shaft, "Bajo escalera", new(-1.36f, 1.6f, 2.48f), new(Width, 3.2f, .16f), "ParedHospital");
        foreach (int side in new[] { -1, 1 })
        {
            Surface(shaft, "Lateral", new(side * 2.72f, 3.6f, 4.315f), new(.16f, 7.2f, 8.47f), "ParedHospital");
            Pipe(shaft, new(side * 2.49f, 3.6f, 8.23f));
        }

        Flight(Group(root, "Primer tramo", new(1.36f, 0, 2.4f)));
        Flight(Group(root, "Segundo tramo", new(-1.36f, 2, 6.4f), 180));
        GuardRail(Group(root, "Baranda de llegada", new(1.36f, 4, 2.35f)));

        Sign(root, $"<   PISO 0{targetFloor}", 1.26f, 3.65f, 8.35f, 0, 2.06f, .46f, "EsmalteVerde");
        Sign(root, $"PISO 0{targetFloor - 1}   >", -1.26f, 3.65f, 8.35f, 0, 2.06f, .46f);
        string floorTitle = targetFloor switch
        {
            2 => "02   MANTENIMIENTO",
            3 => "03   PEDIATRÍA",
            4 => "04   AISLAMIENTO",
            5 => "05   MORGUE",
            _ => $"0{targetFloor}   PLANTA"
        };
        Sign(root, floorTitle, 0, 6.94f, .14f, 180);
        Model(root, "Vent", -1.4f, 2.35f, 0, 2.55f);
        Paper(root, new(-2.04f, .005f, 1.4f), 33);
        Paper(root, new(-2.2f, 2.005f, 7.98f), -21);
        Paper(root, new(1.88f, 4.005f, 1.62f), -73);

        var cold = new Color(.64f, .88f, .91f);
        Lamp(root, new(1.3f, 3.08f, 1.5f), cold);
        Lamp(root, new(-1.3f, 7.08f, 1.5f), cold);
        Lamp(root, new(0, 5.5f, 7.85f), new Color(1f, .65f, .33f));
        Shape(root, "Soporte de pared", new(0, 5.56f, 8.16f), new(.14f, .09f, .46f), "MetalOxidado");
        return root;
    }

    private static void Flight(Transform t)
    {
        // La superficie fisica es continua para que la camara no salte en cada peldano.
        var slope = new Vector3(0, Rise, Run);
        var ramp = Group(t, "Rampa de colisión", slope / 2);
        ramp.localRotation = Quaternion.LookRotation(slope);
        var collider = ramp.gameObject.AddComponent<BoxCollider>();
        collider.size = new(Width, .2f, slope.magnitude);
        collider.center = Vector3.down * .1f;

        float depth = Run / Steps;
        float height = Rise / Steps;
        for (int i = 0; i < Steps; i++)
        {
            float top = (i + 1) * height;
            float edge = i * depth;
            Shape(t, "Peldaño", new(0, top - height, edge + depth / 2), new(Width, height * 2, depth), "HormigonRoto");
            string trim = i == 0 || i == Steps - 1 ? "PilaAmarilla" : "MetalOscuro";
            Shape(t, "Antideslizante", new(0, top + .003f, edge + .03f), new(Width, .008f, .06f), trim);
        }

        foreach (float x in new[] { -1.12f, 1.12f })
        {
            var rail = Shape(t, "Pasamanos", slope / 2 + new Vector3(x, .98f, 0),
                new(.065f, slope.magnitude / 2, .065f), "AceroMedico", false, PrimitiveType.Cylinder);
            rail.transform.localRotation = Quaternion.FromToRotation(Vector3.up, slope);
            for (int i = 0; i <= 4; i++)
                Shape(t, "Montante", new(x, i * .5f + .48f, i), new(.045f, 1, .045f), "MetalOxidado");
        }
    }

    private static void GuardRail(Transform rail)
    {
        var barrier = rail.gameObject.AddComponent<BoxCollider>();
        barrier.center = Vector3.up * .56f;
        barrier.size = new(Width, 1.12f, .1f);
        for (int i = -5; i <= 5; i++)
            Shape(rail, "Barrote", new(i * .244f, .55f, 0), new(.035f, 1.1f, .035f), "MetalOxidado");
        Shape(rail, "Pasamanos", new(0, 1.1f, 0), new(Width, .065f, .085f), "AceroMedico");
        Shape(rail, "Base", new(0, .06f, 0), new(Width, .12f, .07f), "MetalOscuro");
    }

    private static void Pipe(Transform parent, Vector3 center)
    {
        Shape(parent, "Bajante", center, new(.15f, 3.6f, .15f), "MetalOxidado", false, PrimitiveType.Cylinder);
        for (int i = -1; i <= 1; i++)
            Shape(parent, "Unión", center + Vector3.up * (i * 1.66f), new(.2f, .055f, .2f),
                "MetalOscuro", false, PrimitiveType.Cylinder);
    }

    private static void Lamp(Transform parent, Vector3 pos, Color color)
    {
        var lamp = Group(parent, "Luz de escalera", pos);
        Shape(lamp, "Carcasa", new(0, .055f, 0), new(1.19f, .11f, .25f), "MetalOscuro");
        Shape(lamp, "Difusor", new(0, -.025f, 0), new(1.1f, .05f, .17f), "LuzFluorescente");
        var light = Group(lamp, "Luz", Vector3.down * .22f).gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = 6.5f;
        light.intensity = 5f;
    }
}
