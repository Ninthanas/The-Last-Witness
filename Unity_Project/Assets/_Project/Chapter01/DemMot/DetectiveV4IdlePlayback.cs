using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TLW
{
    public sealed class DetectiveV4IdlePlayback : MonoBehaviour
    {
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        bool walking;
        float weight;
        public void SetWalking(bool value) => walking = value;
        void Update()
        {
            if (!mixer.IsValid()) return;
            weight = Mathf.MoveTowards(weight, walking ? 1f : 0f, Time.deltaTime * 7f);
            mixer.SetInputWeight(0, 1f - weight);
            mixer.SetInputWeight(1, weight);
        }
        public void Setup(Animator animator, AnimationClip idle, AnimationClip walk)
        {
            graph = PlayableGraph.Create("TLW V4 Preview");
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            var clip = AnimationClipPlayable.Create(graph, idle);
            clip.SetApplyFootIK(true);
            var output = AnimationPlayableOutput.Create(graph, "V4 Humanoid", animator);
            if (walk && !walk.legacy)
            {
                mixer = AnimationMixerPlayable.Create(graph, 2);
                var stride = AnimationClipPlayable.Create(graph, walk);
                stride.SetApplyFootIK(true);
                graph.Connect(clip, 0, mixer, 0);
                graph.Connect(stride, 0, mixer, 1);
                mixer.SetInputWeight(0, 1f);
                mixer.SetInputWeight(1, 0f);
                output.SetSourcePlayable(mixer);
            }
            else output.SetSourcePlayable(clip);
            graph.Play();
        }
        void OnEnable() { if (graph.IsValid()) graph.Play(); }
        void OnDisable() { if (graph.IsValid()) graph.Stop(); }
        void OnDestroy() { if (graph.IsValid()) graph.Destroy(); }
    }
}
