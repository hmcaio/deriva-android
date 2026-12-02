// SPDX-License-Identifier: GPL-3.0-or-later
using UnityEngine;

// Draws the glow that the built-in light halo gave in 2014; URP does not draw halos.
[ExecuteAlways]
[RequireComponent(typeof(Light))]
public class LightHalo : MonoBehaviour
{
    // The 2014 scenes' halo strength: halo radius = light range * strength.
    const float Strength = 0.5f;
    static readonly int HaloColor = Shader.PropertyToID("_HaloColor");
    static Mesh quad;

    public Material material;

    private Light source;
    private MaterialPropertyBlock block;

    void OnEnable()
    {
        source = GetComponent<Light>();
        block = new MaterialPropertyBlock();
    }

    void LateUpdate()
    {
        if (material == null || !source.enabled)
            return;

        // The light color follows the music, so it is read every frame.
        block.SetColor(HaloColor, source.color);
        var size = Vector3.one * (source.range * Strength * 2f);
        Graphics.DrawMesh(Quad(), Matrix4x4.TRS(transform.position, Quaternion.identity, size),
            material, gameObject.layer, null, 0, block, false, false);
    }

    static Mesh Quad()
    {
        if (quad == null)
        {
            quad = new Mesh { name = "Halo quad", hideFlags = HideFlags.HideAndDontSave };
            quad.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) };
            quad.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            // The shader turns the quad to the camera, so cull by a cube.
            quad.bounds = new Bounds(Vector3.zero, Vector3.one);
        }
        return quad;
    }
}
