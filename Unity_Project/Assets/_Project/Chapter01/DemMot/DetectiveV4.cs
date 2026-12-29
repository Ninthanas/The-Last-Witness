using UnityEngine;

namespace TLW
{
    // Optional production art: falls back to the original scene actor when the FBX has not been installed.
    // The V4 source GLB is unrigged, so it is only a static character-selection preview for now.
    public sealed partial class NightOne
    {
        const string FemaleV4Resource = "DemMot/Detective_V4_GameReady";
        const float FemaleHeight = 1.69f;

        void AttachDetectiveV4Preview()
        {
            GameObject prefab = Resources.Load<GameObject>(FemaleV4Resource);
            if (!prefab)
            {
                Debug.LogWarning("Detective V4 FBX missing; keeping the original Hạ Minh Nguyệt preview. " + FemaleV4Resource);
                return;
            }

            Transform anchor = P("Nguyet");
            GameObject visual = Instantiate(prefab, anchor);
            visual.name = "Hạ Minh Nguyệt - Detective V4 (visual only, unrigged)";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            visual.transform.localScale = Vector3.one;

            Renderer[] meshRenderers = visual.GetComponentsInChildren<Renderer>(true);
            if (meshRenderers.Length == 0)
            {
                Destroy(visual);
                Debug.LogWarning("Detective V4 FBX has no renderers; keeping the original preview.");
                return;
            }

            Bounds bounds = meshRenderers[0].bounds;
            for (int i = 1; i < meshRenderers.Length; i++) bounds.Encapsulate(meshRenderers[i].bounds);
            if (bounds.size.y < .2f || bounds.size.y > 100f)
            {
                Destroy(visual);
                Debug.LogWarning("Detective V4 has unexpected dimensions; keeping the original preview.");
                return;
            }

            // Scale the model to the established female height and place feet on the actor pivot.
            visual.transform.localScale = Vector3.one * (FemaleHeight / bounds.size.y);
            bounds = meshRenderers[0].bounds;
            for (int i = 1; i < meshRenderers.Length; i++) bounds.Encapsulate(meshRenderers[i].bounds);
            visual.transform.position += Vector3.up * (anchor.position.y - bounds.min.y);

            // Hide only old proxy geometry, not actor pivots used by existing narrative logic.
            string[] proxyParts = {
                "Nguyet", "NguyetHead", "NguyetLegL", "NguyetLegR",
                "NguyetArmL", "NguyetArmR", "NguyetForeL", "NguyetForeR"
            };
            foreach (string part in proxyParts)
            {
                var proxy = P(part).GetComponent<MeshRenderer>();
                if (proxy) proxy.enabled = false;
            }
            Debug.Log("Detective V4 preview loaded for Hạ Minh Nguyệt (static art, not rigged).");
        }
    }
}
