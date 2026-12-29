using System;
using System.Collections.Generic;
using UnityEngine;

namespace TLW
{
    public sealed partial class NightOne : MonoBehaviour
    {
        enum Step { Cast, ExitCar, Porch, Stairs, Enter, Scan, Downstairs, Talk, Choice, Quiet, Escort, Gate, Farewell, End, Error }
        Step step;
        struct Line { public string who, action, words; }
        readonly Dictionary<string, List<Line>> scenes = new Dictionary<string, List<Line>>();
        static readonly string[] ids = { "clue_01_lock", "clue_02_steam", "clue_03_mirror", "clue_04_wood" };
        static readonly string[] labels = { "Chốt cửa gỗ", "Hơi nước phòng tắm", "Chữ trên gương", "Góc khung gương" };
        static readonly Vector3[] clues = { V(-2.36f,4.31f,2.36f), V(1.4f,4.32f,7.36f),
            V(-1.415f,4.802f,4.96f), V(-.834f,3.88f,4.91f) };
        readonly HashSet<string> found = new HashSet<string>();
        bool woman, released, grounded, arrested, seated;
        float elapsed, yaw, pitch, fall, footTime, fade, blurUntil;
        int lineIndex, aim = -1;
        string sceneKey, hint, failure;
        string Hero => woman ? "Hạ Minh Nguyệt" : "Hạ Minh Phong";
        float Sight => woman ? 1.58f : 1.72f;
        bool Free => step == Step.Porch || step == Step.Stairs || step == Step.Scan ||
                     step == Step.Downstairs || step == Step.Gate;
        Line Current => scenes[sceneKey][lineIndex];
        bool Next => Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) ||
                     Input.GetMouseButtonDown(0);
        void Awake()
        {
            try
            {
                ReadLines();
                BuildEstate();
                Pose(V(-2.38f, 1.46f, -8.54f), V(-2.39f, 1.14f, -6), 45);
                State(Step.Cast);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                failure = e.Message;
                State(Step.Error);
            }
        }
        void ReadLines()
        {
            List<Line> section = null;
            foreach (var raw in Load<TextAsset>(Folder + "Dialogue").text.Split('\n'))
            {
                var s = raw.Trim();
                if (s.Length == 0) continue;
                if (s.StartsWith("[") && s.EndsWith("]"))
                {
                    section = new List<Line>();
                    scenes.Add(s.Substring(1, s.Length - 2), section);
                    continue;
                }
                var fields = s.Split('|');
                if (fields.Length != 3 || section == null) throw new FormatException(s);
                section.Add(new Line { who = fields[0], action = fields[1], words = fields[2] });
            }
        }
        void State(Step next)
        {
            step = next;
            elapsed = 0;
            hint = null;
            aim = -1;
            if (body) body.enabled = Free;
            if (torch) torch.enabled = step == Step.Scan;
            released = false;
            Capture(Free);
        }
        void Capture(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
            blurUntil = Time.unscaledTime + .13f;
        }
        void OnApplicationFocus(bool active)
        {
            if (!active && Free) { released = true; Capture(false); }
        }
        void Begin(bool female)
        {
            woman = female;
            Show("Phong", false);
            Show("Nguyet", false);
            Show("CarDoor", true);
            body.height = female ? 1.69f : 1.83f;
            body.center = Vector3.up * body.height * .5f;
            State(Step.ExitCar);
        }
        void Walk(Step destination, Vector3 ground, float heading)
        {
            body.enabled = false;
            body.transform.position = ground + Vector3.up * .04f;
            yaw = heading; pitch = 0; fall = -1; footTime = 0;
            State(destination);
            Look(0);
        }
        void Look(float bob)
        {
            eye.transform.SetPositionAndRotation(body.transform.position + Vector3.up * (Sight + bob),
                Quaternion.Euler(pitch, yaw, 0));
            eye.fieldOfView = 66;
        }
        void Update()
        {
            if (step == Step.Error || !Application.isFocused) return;
            if (Free && (released || Input.GetKeyDown(KeyCode.Escape) || Cursor.lockState != CursorLockMode.Locked))
            {
                if (!released) { released = true; Capture(false); }
                else if (Input.GetMouseButtonDown(0)) { released = false; Capture(true); }
                return;
            }
            elapsed += Time.deltaTime;
            Atmosphere();
            if (Free) { Navigate(); return; }
            switch (step)
            {
                case Step.Cast:
                    if (Input.GetKeyDown(KeyCode.Alpha1)) Begin(false);
                    else if (Input.GetKeyDown(KeyCode.Alpha2)) Begin(true);
                    break;
                case Step.Talk:
                    Perform();
                    if (elapsed >= MinDuration(Current.action) && Next) Advance();
                    break;
                case Step.Choice:
                    if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.Alpha1)) Answer(true);
                    else if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.Alpha2)) Answer(false);
                    break;
                case Step.Quiet:
                    if (elapsed >= 3)
                    {
                        rain.UnPause(); surf.UnPause();
                        Advance();
                    }
                    break;
                default: Sequence(); break;
            }
        }
        void Navigate()
        {
            if (Time.unscaledTime < blurUntil) return;
            yaw += 2.1f * Input.GetAxisRaw("Mouse X");
            pitch = Mathf.Clamp(pitch - 2.1f * Input.GetAxisRaw("Mouse Y"), -76, 76);
            Vector3 dir = V((Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0), 0,
                (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0)).normalized;
            float dt = Mathf.Min(Time.deltaTime, .05f);
            fall = body.isGrounded ? -3 : Mathf.Max(-12, fall - 21 * dt);
            var velocity = Quaternion.Euler(0, yaw, 0) * dir * 2.63f + Vector3.up * fall;
            grounded = (body.Move(velocity * dt) & CollisionFlags.Below) != 0;
            if (grounded && dir.sqrMagnitude > 0) footTime += 10 * dt;
            Look(grounded ? .014f * Mathf.Sin(footTime) : 0);
            var pos = body.transform.position;
            hint = null;
            switch (step)
            {
                case Step.Porch:
                    if (Near(pos, P("Hung").position, 1.91f)) Use("Nói chuyện với Trưởng đồn Hùng", "porch");
                    break;
                case Step.Stairs:
                    if (pos.y > 2.97f && pos.z > 2.73f && pos.x > -5.75f)
                    {
                        hint = "Mở cửa phòng ông Tấn";
                        if (Input.GetKeyDown(KeyCode.E)) State(Step.Enter);
                    }
                    break;
                case Step.Scan:
                    aim = Target();
                    if (aim >= 0) Use(labels[aim], ids[aim]);
                    break;
                case Step.Downstairs:
                    if (Near(pos, V(.35f,0,1.44f), 2.1f)) Use("Đặt bài vè lên bàn", "tea");
                    break;
                case Step.Gate:
                    Hold("Shard", V(.162f,-.141f,.418f), Quaternion.Euler(-13, 18 * Mathf.Sin(elapsed * 2), 7));
                    if (Near(pos, V(-2.766f,0,-10.65f), 2.79f)) Use("Hỏi chuyện người cầm ô", "gate");
                    break;
            }
        }
        static bool Near(Vector3 a, Vector3 b, float distance) => (a-b).sqrMagnitude <= distance*distance;
        void Use(string prompt, string section)
        {
            hint = prompt;
            if (Input.GetKeyDown(KeyCode.E)) Talk(section);
        }
        int Target()
        {
            int index = -1;
            float best = .968f;
            for (int i = 0; i < clues.Length; i++)
            {
                if (found.Contains(ids[i])) continue;
                var d = clues[i] - eye.transform.position;
                if (d.magnitude > 2.42f || Vector3.Dot(d.normalized, eye.transform.forward) < best) continue;
                if (Physics.Raycast(eye.transform.position, d.normalized, out var hit, d.magnitude - .105f)
                    && hit.collider != body) continue;
                index = i;
                best = Vector3.Dot(d.normalized, eye.transform.forward);
            }
            return index;
        }
        void Talk(string section)
        {
            sceneKey = section;
            lineIndex = 0;
            State(Step.Talk);
            Perform();
        }
        void Advance()
        {
            if (step == Step.Talk && Current.action == "step")
            {
                rain.Pause(); surf.Pause();
                State(Step.Quiet);
                return;
            }
            if (sceneKey == "room" && Current.action == "pray") Show("Inscription", true);
            if (++lineIndex < scenes[sceneKey].Count)
            {
                State(Step.Talk);
                Perform();
                return;
            }
            Show("Glove", false);
            thread.enabled = false;
            switch (sceneKey)
            {
                case "porch":
                    Show("Rhyme", false);
                    threshold.SetActive(false);
                    Place("Hung", V(-6.28f,3.2f,4.04f), -105);
                    Walk(Step.Stairs, V(-2.72f,0,-3.19f), 0);
                    break;
                case "room":
                    Show("Inscription", true);
                    barrier.SetActive(true);
                    SetSalon();
                    Walk(Step.Scan, V(-1.68f,3.21f,1.22f), 4);
                    break;
                case "tea": case "retry": State(Step.Choice); break;
                case "debunk": State(Step.Escort); siren.Play(); break;
                case "gate": State(Step.Farewell); break;
                default:
                    found.Add(sceneKey);
                    if (sceneKey == ids[3]) Show("Shard", false);
                    bool done = found.Count == 4;
                    if (done) barrier.SetActive(false);
                    State(done ? Step.Downstairs : Step.Scan);
                    Look(0);
                    break;
            }
        }
        void Answer(bool correct)
        {
            if (step != Step.Choice || found.Count != 4) return;
            Talk(correct ? "debunk" : "retry");
        }
    }
}
