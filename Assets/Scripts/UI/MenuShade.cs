using UnityEngine;
using UnityEngine.UI;

// Degradado lateral en el menu para que se lea el texto sin tapar el pasillo
public class MenuShade : BaseMeshEffect
{
    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive()) return;

        var vertex = new UIVertex();
        for (int i = 0; i < mesh.currentVertCount; i++)
        {
            mesh.PopulateUIVertex(ref vertex, i);
            if (vertex.position.x > 0) vertex.color.a = 0;
            mesh.SetUIVertex(vertex, i);
        }
    }
}
