using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TLW
{
    public sealed partial class NightOne
    {
        // Blender positions are exported in Unity order (east, up, north), in metres.
        #pragma warning disable 0649 // Public fields are populated by JsonUtility.
        [Serializable] sealed class Finish
        {
            public string key, rgb, texture;
            public float rough, metal, glow;
        }
        [Serializable] sealed class Part
        {
            public string key;
            public string[] mats;
            public float[] pos;
        }
        [Serializable] sealed class Block
        {
            public float[] pos, size;
            public float pitch;
            public string parent;
        }
        [Serializable] sealed class Lamp
        {
            public float[] pos;
            public string rgb;
            public float energy, reach;
        }
        [Serializable] sealed class SetData
        {
            public Finish[] materials;
            public Part[] parts;
            public Block[] blocks;
            public Lamp[] lights;
        }

        #pragma warning restore 0649
        readonly Dictionary<string, Transform> parts = new Dictionary<string, Transform>();
        readonly Dictionary<string, Material> finishes = new Dictionary<string, Material>();
        readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        readonly string[] actors = { "Phong", "Nguyet", "Hung", "Triet", "Tu", "Khai" };
        Camera eye;
        CharacterController body;
        Transform doorBlock;
        AudioSource rain, surf, siren, bell;
        LineRenderer thread;
        Light torch, beacon;
        GameObject threshold, barrier;
        const string Folder = "DemMot/";
        Transform P(string key) => parts[key];
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector3 V(float[] p) => V(p[0], p[1], p[2]);
        static Color Tint(string html)
        {
            if (!ColorUtility.TryParseHtmlString("#" + html, out var c)) throw new FormatException(html);
            return c;
        }
        T Own<T>(T asset) where T : UnityEngine.Object { owned.Add(asset); return asset; }
        T Load<T>(string key) where T : UnityEngine.Object
        {
            var asset = Resources.Load<T>(key);
            if (!asset) throw new InvalidOperationException("Missing " + key);
            return asset;
        }

        GameObject Node(string label, Vector3 position, Transform parent = null)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent ? parent : transform, false);
            go.transform.position = position;
            return go;
        }
        GameObject Solid(string label, Vector3 center, Vector3 size, float slope = 0)
        {
            var go = Node(label, center);
            go.transform.rotation = Quaternion.Euler(slope, 0, 0);
            go.AddComponent<BoxCollider>().size = size;
            return go;
        }
        void BuildEstate()
        {
            var layout = JsonUtility.FromJson<SetData>(Load<TextAsset>(Folder + "Estate").text);
            Transform house = Instantiate(Load<GameObject>(Folder + "HoangEstate"), transform).transform;
            foreach (MeshRenderer piece in house.GetComponentsInChildren<MeshRenderer>(true))
                parts.Add(piece.name, piece.transform);

            // Correct FBX front-axis conversion without guessing the importer's root rotation.
            Vector3 origin = P("Origin").position;
            Vector3 north = P("North").position - origin;
            Vector3 up = P("Zenith").position - origin;
            house.rotation = Quaternion.Inverse(Quaternion.LookRotation(north, up)) * house.rotation;
            house.localScale /= north.magnitude;
            house.position -= P("Origin").position;
            foreach (Finish f in layout.materials)
            {
                var m = Own(new Material(Shader.Find("Standard")));
                m.name = f.key;
                m.color = Tint(f.rgb);
                m.SetFloat("_Glossiness", 1f - f.rough);
                m.SetFloat("_Metallic", f.metal);
                if (f.texture.Length > 0) m.mainTexture = Load<Texture2D>(f.texture);
                if (f.glow > 0)
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", m.color * f.glow);
                }
                finishes.Add(f.key, m);
            }
            foreach (Part part in layout.parts)
            {
                Transform piece = P(part.key);
                if ((piece.position - V(part.pos)).sqrMagnitude > .0001f)
                    throw new InvalidOperationException("FBX axis or scale: " + part.key);
                var mesh = piece.GetComponent<MeshRenderer>();
                var slots = mesh.sharedMaterials;
                if (slots.Length != part.mats.Length)
                    throw new InvalidOperationException("Material slots: " + part.key);
                for (int j = 0; j < slots.Length; j++)
                {
                    string id = slots[j] ? slots[j].name : "";
                    var key = id.StartsWith("TLW_", StringComparison.Ordinal) ? id.Substring(4) : part.mats[j];
                    slots[j] = finishes.TryGetValue(key, out var mapped) ? mapped : finishes[part.mats[j]];
                }
                mesh.sharedMaterials = slots;
            }
            // Keep the bind pose below a world-aligned pivot, including FBX axis correction.
            foreach (var part in layout.parts)
            {
                Transform mesh = P(part.key);
                Transform joint = Node(part.key + " pivot", mesh.position).transform;
                mesh.SetParent(joint, true);
                parts[part.key] = joint;
            }
            foreach (var block in layout.blocks)
            {
                var go = Solid("Structure", V(block.pos), V(block.size), block.pitch);
                if (!string.IsNullOrEmpty(block.parent))
                {
                    go.transform.SetParent(P(block.parent), true);
                    if (block.parent == "LatchDoor") doorBlock = go.transform;
                }
            }
            if (!doorBlock) throw new InvalidOperationException("LatchDoor collider");
            threshold = Solid("Entrance", V(-2.78f, 1.2f, -2), V(2.1f, 2.4f, .1f));
            barrier = Solid("Investigation", V(-3.52f, 4.35f, 3.32f), V(.12f, 2.3f, 1.5f));
            barrier.SetActive(false);
            foreach (string n in actors)
            {
                foreach (string suffix in new[] { "Head", "LegL", "LegR", "ArmL", "ArmR" })
                    P(n + suffix).SetParent(P(n), true);
                foreach (string side in new[] { "L", "R" })
                    P(n + "Fore" + side).SetParent(P(n + "Arm" + side), true);
            }
            AttachDetectiveV4Preview();
            P("Index").SetParent(P("TrietForeR"), true);
            P("Umbrella").SetParent(P("Khai"), true);
            P("Title").SetParent(P("Rhyme"), true);
            foreach (string key in new[] { "Rhyme", "Cuffs", "Glove", "Inscription" }) Show(key, false);
            P("Khai").rotation = Quaternion.Euler(0, 180, 0);
            Show("Khai", false);
            Turn("LatchDoor", 0, -90, 0);
            Show("CarDoor", false);
            foreach (var f in layout.lights)
            {
                var l = Node("Practical", V(f.pos)).AddComponent<Light>();
                l.type = LightType.Point;
                l.color = Tint(f.rgb);
                l.range = f.reach;
                l.intensity = Mathf.Clamp(f.energy / 59f, .48f, 3.5f);
                if (f.energy >= 100 && f.pos[2] > 0) l.shadows = LightShadows.Soft;
            }
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Tint("454f5b");
            RenderSettings.fog = true;
            RenderSettings.fogColor = Tint("354c56");
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .051f;
            eye = Node("Investigator POV", V(-2.6f, 1.55f, -8.85f)).AddComponent<Camera>();
            eye.tag = "MainCamera";
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = RenderSettings.fogColor;
            eye.fieldOfView = 58;
            eye.nearClipPlane = .024f;
            eye.farClipPlane = 65;
            eye.gameObject.AddComponent<AudioListener>();
            torch = Node("Torch", eye.transform.position, eye.transform).AddComponent<Light>();
            torch.type = LightType.Spot;
            torch.spotAngle = 58;
            torch.range = 5;
            torch.color = Tint("edfbff");
            torch.intensity = 1.48f;
            torch.shadows = LightShadows.Soft;
            torch.enabled = false;
            body = Node("Investigator", V(-2.93f, .06f, -6)).AddComponent<CharacterController>();
            body.radius = .223f;
            body.skinWidth = .022f;
            body.minMoveDistance = 0;
            body.stepOffset = .21f;
            body.slopeLimit = 49;
            body.height = 1.8f;
            body.center = Vector3.up * .9f;
            body.enabled = false;
            Effects();
        }

        ParticleSystem Weather(string label, Vector3 pos, Vector3 size, bool down)
        {
            var ps = Node(label, pos).AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.startLifetime = down ? .66f : 1.85f;
            main.startSpeed = down ? 12 : .51f;
            main.startSize = down ? .011f : .186f;
            main.startColor = new Color(.74f, .85f, .9f, down ? .37f : .066f);
            main.maxParticles = down ? 3700 : 70;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ps.transform.rotation = Quaternion.Euler(down ? 87 : -88, 0, 0);
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = size;
            var emission = ps.emission;
            emission.rateOverTime = down ? 4760 : 28;
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Own(new Material(Load<Shader>(Folder + "Mist")));
            if (down)
            {
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.velocityScale = .017f;
                r.lengthScale = 1;
            }
            ps.Play();
            return ps;
        }

        void Effects()
        {
            Weather("Monsoon", V(-2, 7.6f, -10.4f), V(19, 12, .1f), true);
            Weather("Steam", V(1.43f, 4.05f, 7.23f), V(.65f, .4f, .1f), false);
            beacon = Node("Blue", V(.98f, 1.7f, -12.63f), P("Patrol")).AddComponent<Light>();
            beacon.type = LightType.Point;
            beacon.range = 6;
            thread = Node("Fishing line", Vector3.zero).AddComponent<LineRenderer>();
            thread.sharedMaterial = finishes["scratch"];
            thread.startWidth = thread.endWidth = .0024f;
            thread.positionCount = 4;
            thread.SetPositions(new[] { V(-2.12f,5.79f,2.7f), V(-2.36f,5.51f,2.421f),
                V(-2.37f,4.327f,2.39f), V(-2.42f,5.51f,2.414f) });
            thread.enabled = false;
            rain = Sound(0, 4, true);
            surf = Sound(1, 8, true);
            siren = Sound(2, 6, false);
            bell = Sound(3, 7, false);
            rain.Play();
            surf.Play();
        }

        AudioSource Sound(int kind, int seconds, bool loop)
        {
            const int rate = 24000;
            var rng = new System.Random(123 + kind);
            var samples = new float[seconds * rate];
            float low = 0, phase = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate;
                float noise = (float)rng.NextDouble() * 2 - 1;
                low += (noise - low) * .041f;
                phase += (690 + 201 * Mathf.Sin(t * 5)) * 6.283185f / rate;
                samples[i] = kind switch
                {
                    0 => .36f * noise + .32f * low,
                    1 => low * (.8f + .56f * Mathf.Sin(t * 1.570796f)),
                    2 => .23f * Mathf.Sin(phase) * Mathf.Exp(-.52f * t),
                    _ => .31f * Mathf.Exp(-.65f * t) * (Mathf.Sin(t * 603.2f) +
                        .64f * Mathf.Sin(t * 907) + .49f * Mathf.Sin(t * 1564) + .23f * Mathf.Sin(t * 2430))
                };
            }
            var clip = Own(AudioClip.Create("CangSuong" + kind, samples.Length, 1, rate, false));
            clip.SetData(samples, 0);
            var a = gameObject.AddComponent<AudioSource>();
            a.clip = clip;
            a.loop = loop;
            a.playOnAwake = false;
            return a;
        }
        void OnDestroy()
        {
            foreach (var asset in owned) if (asset) Destroy(asset);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
