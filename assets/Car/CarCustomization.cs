using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class CarCustomization : MonoBehaviour
{
    [Header("Renderers to tint (body)")]
    public Renderer[] bodyRenderers;

    private MaterialPropertyBlock mpb;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
    }

    /// <summary>
    /// Set body color safely using MaterialPropertyBlock (no material instancing).
    /// Expects shader to have _BaseColor or _Color.
    /// </summary>
    public void SetBodyColor(Color color)
    {
        foreach (var r in bodyRenderers)
        {
            if (r == null) continue;
            mpb.Clear();
            if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseColor"))
                mpb.SetColor("_BaseColor", color);
            else if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_Color"))
                mpb.SetColor("_Color", color);
            else
                mpb.SetColor("_Color", color);
            r.SetPropertyBlock(mpb);
        }
    }
}