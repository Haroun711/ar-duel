using UnityEngine;
using ARDuel.Bootstrap;

namespace ARDuel.Gameplay
{
    /// <summary>
    /// Places the cover crates. The positions are fixed constants in shared-origin
    /// space, so every phone builds an identical field without any networking.
    /// </summary>
    public static class CoverField
    {
        public static readonly Vector3[] Slots =
        {
            new Vector3(2.4f, 0f, 0.2f),
            new Vector3(-2.2f, 0f, 1.1f),
            new Vector3(0.4f, 0f, 2.6f),
            new Vector3(-0.6f, 0f, -2.5f),
            new Vector3(2.0f, 0f, -2.0f),
            new Vector3(-2.6f, 0f, -0.6f)
        };

        public static void Build(Transform parent)
        {
            Material material = SceneFactory.MakeLitMaterial(new Color(0.58f, 0.53f, 0.46f));

            for (int i = 0; i < Slots.Length; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "Cover " + i;
                go.transform.SetParent(parent, false);
                go.transform.localPosition = Slots[i] + Vector3.up * 0.5f;
                go.transform.localRotation = Quaternion.Euler(0f, 12f + i * 47f, 0f);
                go.transform.localScale = new Vector3(1.1f, 1f, 0.55f);

                var renderer = go.GetComponent<Renderer>();
                if (renderer != null) renderer.sharedMaterial = material;

                go.AddComponent<CoverProp>();
            }
        }
    }
}
