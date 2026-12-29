using UnityEngine;
using UnityEngine.UI;

// ロゴの文字の上を明るく、下を濃くして、つやのあるシールに見せる。
internal sealed class NotebookLogoInk : BaseMeshEffect
{
    private static readonly Color Top = NotebookArt.Ink(0xff8bc0);
    private static readonly Color Bottom = NotebookArt.Ink(0xda2d75);

    public override void ModifyMesh(VertexHelper vertices)
    {
        if (!IsActive() || vertices.currentVertCount == 0)
            return;

        UIVertex vertex = default;
        float bottom = float.PositiveInfinity;
        float top = float.NegativeInfinity;
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertex, i);
            bottom = Mathf.Min(bottom, vertex.position.y);
            top = Mathf.Max(top, vertex.position.y);
        }

        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertex, i);
            Color32 ink = Color.Lerp(Bottom, Top, Mathf.InverseLerp(bottom, top, vertex.position.y));
            ink.a = vertex.color.a;
            vertex.color = ink;
            vertices.SetUIVertex(vertex, i);
        }
    }
}
