using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TLW
{
    public sealed class DetectiveV4IdlePlayback : MonoBehaviour
    {
        PlayableGraph graph;
        public void Setup(Animator animator, AnimationClip idle)
        {
            graph = PlayableGraph.Create("TLW V4 Preview");
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            var clip = AnimationClipPlayable.Create(graph, idle);
            clip.SetApplyFootIK(true);
            var output = AnimationPlayableOutput.Create(graph, "V4 Humanoid", animator);
            output.SetSourcePlayable(clip);
            graph.Play();
        }
        void OnEnable() { if (graph.IsValid()) graph.Play(); }
        void OnDisable() { if (graph.IsValid()) graph.Stop(); }
        void OnDestroy() { if (graph.IsValid()) graph.Destroy(); }
    }
}
