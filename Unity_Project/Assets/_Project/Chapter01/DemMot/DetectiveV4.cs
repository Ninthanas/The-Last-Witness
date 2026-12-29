using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TLW
{
    public sealed partial class NightOne
    {
        const string RiggedV4Resource = "DemMot/Detective_V4_Rigged";
        const string StaticV4Resource = "DemMot/Detective_V4_GameReady";
        const float FemaleHeight = 1.69f;

        void AttachDetectiveV4Preview()
        {
            GameObject prefab = Resources.Load<GameObject>(RiggedV4Resource);
            bool rigged = prefab != null;
            if (!prefab) prefab = Resources.Load<GameObject>(StaticV4Resource);
            if (!prefab) return; // original proxy remains intact
            Transform anchor = P("Nguyet");
            // Capture proxy renderers BEFORE instantiation, including pivot children.
            Renderer[] original = anchor.GetComponentsInChildren<Renderer>(true);
            GameObject visual = Instantiate(prefab, anchor);
            visual.name = "Hạ Minh Nguyệt - Detective V4";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            visual.transform.localScale = Vector3.one;
            Renderer[] meshes = visual.GetComponentsInChildren<Renderer>(true);
            if (meshes.Length == 0) { Destroy(visual); return; }
            Bounds bounds = meshes[0].bounds;
            for (int i=1; i<meshes.Length; i++) bounds.Encapsulate(meshes[i].bounds);
            if (bounds.size.y < .2f || bounds.size.y > 100f) { Destroy(visual); return; }
            visual.transform.localScale = Vector3.one * (FemaleHeight / bounds.size.y);
            bounds = meshes[0].bounds;
            for (int i=1; i<meshes.Length; i++) bounds.Encapsulate(meshes[i].bounds);
            visual.transform.position += Vector3.up * (anchor.position.y - bounds.min.y);

            if (rigged)
            {
                var animator = visual.GetComponentInChildren<Animator>();
                var clips = Resources.LoadAll<AnimationClip>(RiggedV4Resource);
                var idle = Array.Find(clips, c => c.name.EndsWith("TLW_Idle", StringComparison.OrdinalIgnoreCase));
                if (!animator || !animator.avatar || !animator.avatar.isValid || !animator.avatar.isHuman || !idle || idle.legacy)
                {
                    Debug.LogWarning("V4 rig Avatar or Idle failed validation; keeping original female preview.");
                    Destroy(visual);
                    return;
                }
                // Existing first-person controller owns camera and movement; animation never applies root motion.
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                var playback = visual.AddComponent<DetectiveV4IdlePlayback>();
                playback.Setup(animator, idle);
            }
            foreach (Renderer renderer in original) if (renderer) renderer.enabled = false;
        }
    }

}
