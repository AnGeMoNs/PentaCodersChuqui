using UnityEditor;
using UnityEngine;
using static HospitalKit;

// El largo de los muros se mide en X (horizontal) o en Z (vertical en el plano).
public static class HospitalShell
{
    // La textura se repite cada 3,2 m. El zocalo no se estira en tramos largos.
    public static GameObject Surface(Transform parent, string name, Vector3 center, Vector3 size,
        string material, bool solid = true)
    {
        var block = Shape(parent, name, center, size, material, solid);
        GameObjectUtility.SetStaticEditorFlags(block, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
        var filter = block.GetComponent<MeshFilter>();
        var mesh = Object.Instantiate(filter.sharedMesh);
        mesh.name = name;
        var points = mesh.vertices;
        var normals = mesh.normals;
        var uv = mesh.uv;
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 p = Vector3.Scale(points[i], size) + center;
            Vector3 n = normals[i];
            float u = n.x != 0 ? p.z : p.x;
            float v = n.y != 0 ? p.z : p.y;
            if (material == "ParedHospital" && n.y == 0) v = (points[i].y + .5f) * 3.2f;
            uv[i] = new Vector2(u, v) / 3.2f;
        }
        mesh.uv = uv;
        mesh.RecalculateTangents();
        filter.sharedMesh = mesh;
        return block;
    }

    public static void Slab(Transform t, float left, float right, float bottom, float top)
    {
        var center = new Vector3((left+right)/2, 0, (bottom+top)/2);
        var size = new Vector3(right-left, .18f, top-bottom);
        Surface(t, "Baldosas", center + Vector3.down*.09f, size, "PisoHospital");
        Surface(t, "Cielo", center + Vector3.up*3.29f, size, "TechoHospital", false);
    }

    private static void Wall(Transform parent, float x, float z, float length, float yaw)
    {
        var t = Group(parent, "Muro", new(x, 0, z), yaw);
        Surface(t, "Enlucido", new(0, 1.6f, 0), new(length, 3.2f, .16f), "ParedHospital");
        Shape(t, "Rodapié", new(0,.07f,0), new(length,.14f,.195f), "GomaNegra");
        Shape(t, "Banda protectora", new(0,.89f,0), new(length,.115f,.216f), "EsmalteVerde");
        Shape(t, "Perfil", new(0,.95f,0), new(length,.017f,.22f), "MetalOxidado");
    }

    public static void Horizontal(Transform t, float z, float from, float to)
        => Wall(t, (from+to)/2, z, to-from, 0);

    public static void Vertical(Transform t, float x, float from, float to)
        => Wall(t, x, (from+to)/2, to-from, 90);

    // Cada abertura deja un paso real. El marco y el dintel no ocupan el vano.
    private static void Opening(Transform parent, float x, float z, float yaw, float span = 6.4f, float width = 2.4f)
    {
        var t = Group(parent, "Paso", new(x,0,z), yaw);
        float half = width / 2;
        Horizontal(t, 0, -span/2, -half);
        Horizontal(t, 0, half, span/2);
        Shape(t, "Dintel", new(0,2.95f,0), new(width,.5f,.16f), "EsmalteVerde", true);
        Shape(t, "Marco", new(0,2.73f,0), new(width+.18f,.08f,.26f), "MetalOscuro");
        foreach (int side in new[]{-1,1})
            Shape(t, "Jamba", new(side*(half+.04f),1.35f,0), new(.1f,2.7f,.26f), "MetalOscuro");
    }

    public static void Admissions(Transform floor)
    {
        var t = Group(floor,"Arquitectura");
        Slab(t,-4,4,-3.2f,3.2f);
        Slab(t,4,12,-2,2);
        Slab(t,12,28,-3.2f,3.2f);
        Vertical(t,-4,-3.2f,3.2f);
        Vertical(t,28,-3.2f,3.2f);
        foreach (int side in new[]{-1,1})
        {
            Horizontal(t,3.2f*side,-4,4);
            Horizontal(t,2*side,4,12);
            Horizontal(t,3.2f*side,12,side==1?20:28);
        }
        foreach (int x in new[]{4,12,20}) Opening(t,x,0,90);
        Opening(t,24,3.2f,0,8,2);
    }

    public static void Maintenance(Transform floor)
    {
        var t = Group(floor,"Arquitectura");
        Slab(t,-4,28,-3.2f,3.2f);
        Vertical(t,-4,-3.2f,3.2f);
        Vertical(t,28,-3.2f,3.2f);
        Horizontal(t,3.2f,-4,20);
        Horizontal(t,-3.2f,-4,4);
        Horizontal(t,-3.2f,12,28);
        foreach (int x in new[]{4,12,20}) Opening(t,x,0,90);
        Opening(t,24,3.2f,0,8,2);
        Opening(t,8,-3.2f,180,8,2);
    }

    public static void Pediatrics(Transform floor)
    {
        var t = Group(floor,"Arquitectura");
        Slab(t,-4,20,-3.2f,3.2f);
        Slab(t,4,12,3.2f,10.4f);
        Slab(t,12,24,7.2f,10.4f);
        Slab(t,24,29,7.2f,19.2f);
        Slab(t,14,24,12,19.2f);
        foreach (int x in new[]{-4,20}) Vertical(t,x,-3.2f,3.2f);
        foreach (int x in new[]{4,12}) Opening(t,x,0,90);
        foreach (float z in new[]{-3.2f,3.2f})
        {
            Horizontal(t,z,-4,4);
            Horizontal(t,z,12,20);
            Opening(t,8,z,0,8,z<0?2:2.4f);
        }
        Vertical(t,4,3.2f,10.4f);
        Vertical(t,12,3.2f,7.2f);
        Horizontal(t,10.4f,4,24);
        Horizontal(t,7.2f,12,29);
        Vertical(t,29,7.2f,19.2f);
        Horizontal(t,19.2f,14,24);
        Opening(t,26.5f,19.2f,0,5f,2f);
        Vertical(t,24,10.4f,15.2f);
        Vertical(t,14,12,19.2f);
        Horizontal(t,12,14,24);
        Opening(t,24,17.2f,90,4,2);
    }

    public static void Isolation(Transform floor)
    {
        var t = Group(floor, "Arquitectura");
        Slab(t, 3, 29, 12.8f, 19.2f);
        Vertical(t, 3, 12.8f, 19.2f);
        Vertical(t, 29, 12.8f, 19.2f);
        Horizontal(t, 19.2f, 3, 24);
        Opening(t, 26.5f, 19.2f, 0, 5f, 2f);
        Opening(t, 7f, 12.8f, 180, 8f, 2f);
        Horizontal(t, 12.8f, 11, 29);
        Opening(t, 11f, 16f, 90);
        Opening(t, 23f, 16f, 90);
    }

    public static void Morgue(Transform floor)
    {
        var t = Group(floor, "Arquitectura");
        Slab(t, 3, 11, 12.8f, 19.2f);
        Slab(t, 11, 23, 14.0f, 18.0f);
        Slab(t, 23, 31, 12.8f, 19.2f);
        Vertical(t, 3, 12.8f, 19.2f);
        Vertical(t, 31, 12.8f, 19.2f);
        Horizontal(t, 19.2f, 3, 11);
        Opening(t, 7f, 12.8f, 180, 8f, 2f);
        Horizontal(t, 18.0f, 11, 23);
        Horizontal(t, 14.0f, 11, 23);
        Horizontal(t, 19.2f, 23, 31);
        Horizontal(t, 12.8f, 23, 31);
        Opening(t, 11f, 16f, 90);
        Opening(t, 23f, 16f, 90);
    }
}
