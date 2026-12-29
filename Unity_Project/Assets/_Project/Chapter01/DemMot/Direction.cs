using UnityEngine;

namespace TLW
{
    public sealed partial class NightOne
    {
        void Show(string name, bool show) => P(name).gameObject.SetActive(show);
        void Turn(string name, float x, float y, float z) => P(name).localRotation = Quaternion.Euler(x,y,z);
        void Place(string name, Vector3 location, float facing)
        {
            P(name).SetPositionAndRotation(location, Quaternion.Euler(0, facing, 0));
        }
        void Pose(Vector3 from, Vector3 target, float fov = 49)
        {
            eye.transform.SetPositionAndRotation(from, Quaternion.LookRotation(target - from));
            eye.fieldOfView = fov;
        }
        void Hold(string name, Vector3 offset, Quaternion rotation)
        {
            Show(name, true);
            P(name).SetPositionAndRotation(eye.transform.TransformPoint(offset), eye.transform.rotation * rotation);
        }
        float Ease(float seconds, float delay = 0) => Mathf.SmoothStep(0, 1, (elapsed-delay)/seconds);
        static float MinDuration(string action) => action switch
        {
            "arrest" or "escort" or "reveal" or "shard" or "wipe" or "question" => 1.38f,
            "tea" or "step" or "twitch" or "cup" or "glove" => .96f,
            _ => .38f
        };
        void Atmosphere()
        {
            bool inside = eye.transform.position.z > -2;
            rain.volume = inside ? .087f : .32f;
            surf.volume = inside ? .12f : .5f;
            beacon.color = Mathf.Sin(Time.time * 11) > 0 ? Color.red : Color.blue;
            beacon.intensity = step == Step.Escort ? 4 : .08f;
            float breath = Mathf.Sin(Time.time * 1.9f);
            if (step == Step.Gate || sceneKey == "gate")
            {
                Turn("KhaiArmR", 16, 0, 0);
                Turn("KhaiForeR", 77, 0, 0);
                Turn("Umbrella", 0, 10 * breath, 0);
            }
            if (step == Step.Cast || step == Step.Porch)
            {
                Turn("HungHead", 2 + breath, -9, 0);
                Turn("PhongHead", breath, -7, 0);
                Turn("NguyetHead", -breath, 8, 0);
            }
        }
        void Stride(string name, Vector3 from, Vector3 to, float t)
        {
            float swing = Mathf.Sin(t * (to-from).magnitude * 5.6f) * Mathf.Sin(t * Mathf.PI) * 25;
            var dir = from - to;
            Place(name, Vector3.Lerp(from, to, t) + Vector3.up * Mathf.Abs(swing) * .0012f,
                Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
            Turn(name+"LegL", swing,0,0);
            Turn(name+"LegR",-swing,0,0);
        }
        void Sequence()
        {
            switch (step)
            {
                case Step.ExitCar:
                    float outOfCar = Ease(1.28f);
                    Turn("CarDoor", 0, 64 * (1-Ease(.68f,.86f)), 0);
                    Pose(Vector3.Lerp(V(-3.374f,1.14f,-6.1f), V(-2.934f,Sight,-5.955f), outOfCar),
                        V(-2.37f,1.44f,-3.3f), 61);
                    if (elapsed > 1.64f) Walk(Step.Porch, V(-2.93f,0,-5.955f), 10);
                    break;
                case Step.Enter:
                    Turn("LatchDoor", 0, -90*(1-Ease(1.38f)), 0);
                    Pose(Vector3.Lerp(V(-4.74f,4.77f,3.32f), V(-2.86f,4.81f,3.35f), Ease(1.3f,.85f)),
                        V(-.72f,4.26f,3.68f), 61);
                    if (elapsed > 2.21f) Talk("room");
                    break;
                case Step.Escort:
                    Show("Phong",false);
                    if (elapsed < 2.5f)
                    {
                        Stride("Triet", V(.42f,0,2.56f), V(-2.62f,0,-1.56f), Ease(2.45f));
                        Stride("Hung", V(.93f,0,2.82f), V(-2.28f,0,-.94f), Ease(2.45f));
                        Pose(V(2,1.58f,-1.36f), P("Triet").position + Vector3.up * 1.24f);
                    }
                    else
                    {
                        Show("Triet", false); Show("Hung", false);
                        Show("Khai", true);
                        float drive = Ease(3.4f,2.51f);
                        Place("Patrol", V(.98f,0,-12.63f-19*drive),0);
                        Pose(V(-2.82f,Sight,-3.43f), V(-1.31f,1.18f,-10.63f), 48);
                        Hold("Shard", V(.147f,-.09f,.451f), Quaternion.Euler(-12, 24*Mathf.Sin(elapsed*3),0));
                        if (elapsed > 6.03f) Walk(Step.Gate, V(-2.82f,0,-3.46f), 180);
                    }
                    break;
                case Step.Farewell:
                    float away = Ease(5,.57f);
                    Stride("Khai", V(-2.766f,0,-10.65f), V(-6.76f,0,-25.81f), away);
                    if (elapsed < .57f) Turn("Khai",0,Mathf.Lerp(180,14,Ease(.57f)),0);
                    RenderSettings.fogDensity = Mathf.Lerp(.051f,.19f,away);
                    Pose(V(-2.78f, Sight, -8.47f), P("Khai").position+Vector3.up*1.35f, 48);
                    if (elapsed >= 5.26f && !bell.isPlaying) bell.Play();
                    fade = Ease(2.6f,5.5f);
                    if (elapsed > 8.2f) State(Step.End);
                    break;
                case Step.End:
                    surf.volume *= 1-Ease(3);
                    rain.volume *= 1-Ease(3);
                    break;
            }
        }

        void SetSalon()
        {
            Place("Tu", V(-.786f,-.277f,2.01f), -51);
            Turn("TuLegL", 73,0,0); Turn("TuLegR",73,0,0);
            Turn("TuHead", 13,0,0);
            Place("Triet", V(.42f,.02f,2.56f),0);
            Place("Hung", V(1.89f,0,2.878f),35);
            Turn("HungArmL",0,0,0); Turn("HungArmR",0,0,0);
            Turn("HungForeL",0,0,0); Turn("HungForeR",0,0,0);
            Turn("TrietForeR", 75,0,0);
        }
        void Perform()
        {
            string a = Current.action;
            float motion = Ease(.83f);
            float dip = Mathf.Sin(motion * Mathf.PI);
            Show("Glove", false);
            thread.enabled = a == "line";
            if (sceneKey == "porch")
            {
                Pose(V(-2.62f,Sight,-4.795f), V(-2.29f,1.365f,-3.304f), 43);
                Turn("HungHead", 6 + (a == "bow" ? 15*dip : a == "look" ? 17 : a == "sigh" ? 9*dip : 0),
                    a == "look" ? 21*motion : 8, 0);
                if (a == "paper" || a == "look")
                    Hold("Rhyme", V(-.127f,-.114f-(a=="paper" ? .3f*(1-motion) : 0),.533f),Quaternion.Euler(-15,6,-6));
                else Show("Rhyme", false);
                return;
            }
            if (sceneKey == "room")
            {
                if (a == "pray")
                {
                    Turn("TuArmL",32,0,-18); Turn("TuArmR",32,0,18);
                    Turn("TuForeL",92,0,-25); Turn("TuForeR",92,0,25);
                    Turn("TuHead",9+Mathf.Sin(elapsed*8),-14,0);
                    Show("Inscription", elapsed > .61f);
                    Pose(V(-4.556f,4.725f,3.165f), V(-5.24f,4.475f,4.88f), 39);
                }
                else if (a == "fold")
                {
                    Turn("HungArmL",31,0,-10); Turn("HungArmR",31,0,10);
                    Turn("HungForeL",52,0,-61); Turn("HungForeR",65,0,61);
                    Pose(V(-4.865f,4.81f,3.624f),V(-6.284f,4.56f,4.04f),43);
                }
                else if (a == "glove")
                {
                    Pose(V(-1.91f,4.83f,.48f),V(-.19f,4.43f,4.55f),68);
                    Hold("Glove",V(.118f,-.34f+.212f*motion,.413f),Quaternion.Euler(-22,8,7));
                }
                else Pose(V(-4.387f,4.79f,3.158f), V(-4.099f,4.555f,4.711f),39);
                return;
            }
            if (sceneKey == "gate")
            {
                Pose(V(-2.706f,Sight,-8.938f), V(-2.766f,1.445f,-10.65f), 41);
                if (a == "turn") Turn("Umbrella",0,Mathf.Lerp(-8,32,Ease(1.7f)),0);
                Turn("KhaiHead", a=="nod" || a=="salute" ? dip*13 : 2, 0, 3);
                if (a=="salute" || a=="pocket")
                    Hold("Shard",V(.14f,-.092f-(a=="pocket" ? .28f*motion : 0),.506f),Quaternion.Euler(0,15,-9));
                else Show("Shard",false);
                return;
            }
            switch (a)
            {
                case "lock": Pose(V(-2.301f,4.228f,1.969f), clues[0], 31); break;
                case "steam": Pose(V(1.219f,4.668f,6.009f),clues[1],46); break;
                case "wipe":
                    Pose(V(-1.425f,4.798f,3.919f),clues[2], 42);
                    Hold("Glove",V(-.141f+.273f*motion,-.119f+.069f*dip,.67f-.31f*motion), Quaternion.Euler(-38,0,-15));
                    break;
                case "shard":
                    Pose(V(-.743f,3.983f,4.35f),clues[3],43);
                    P("Shard").position = Vector3.Lerp(V(-.834f,3.88f,4.91f),eye.transform.TransformPoint(V(0,0,.439f)),motion);
                    Turn("Shard",0, -19*motion, 5*motion);
                    Hold("Glove",V(.057f,-.058f,.463f),Quaternion.Euler(-30,0,0));
                    break;
                default: Salon(a, motion, dip); break;
            }
        }
        void Salon(string a, float motion, float dip)
        {
            if (a == "tea")
            {
                Show("Rhyme",true);
                P("Rhyme").position = Vector3.Lerp(V(-.61f,1.17f,.342f),V(.045f,.782f,1.167f),motion);
                Turn("Rhyme",90*motion,-12,0);
            }
            if (a == "question" && !woman && !P("Phong").gameObject.activeSelf)
            {
                // Cast the investigator's silhouette without placing the head inside the POV.
                Show("Phong",true);
                Place("Phong",V(.345f,.02f,.321f),180);
                foreach (Renderer r in P("Phong").GetComponentsInChildren<Renderer>())
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
            if (a == "question" && woman)
            {
                seated = true;
                P("DetectiveSeat").position = V(.33f,.02f,.265f-.21f*motion);
            }
            if (a == "cup") Turn("TrietForeR",75-61*motion,0,0);
            if (a == "twitch")
            {
                Turn("Index",25*dip,0,0);
                Turn("TrietHead",14*dip,0,0);
            }
            if (a == "theory")
            {
                Pose(Vector3.Lerp(V(-2.62f,4.96f,1.44f),V(-2.42f,5.19f,1.84f),Ease(2)),
                    V(-2.42f,5.486f,2.54f),38);
                return;
            }
            if (a == "line") { Pose(V(-2.31f,4.69f,1.314f),V(-2.381f,4.782f,2.46f),55); return; }
            if (a == "explain") { Pose(V(-.9f,4.788f,3.097f),V(-.296f,4.68f,5.27f),64); return; }
            if (a == "reveal")
            {
                Turn("TrietArmR",55*motion,0,0);
                Turn("TrietForeR",14+72*motion,0,0);
            }
            if (a=="recoil") { Turn("TuHead",-12,0,-8); Turn("TuForeL",43,0,-14); }
            if (a=="anger") { Turn("TrietHead",8,-18,0); Turn("TrietArmR",12,0,0); Turn("TrietForeR",0,0,0); }
            if (a=="arrest")
            {
                arrested = true;
                Stride("Hung",V(1.89f,0,2.878f),V(.93f,0,2.82f),motion);
                Turn("TrietArmR",-33*motion,0,17*motion);
                Turn("TrietArmL",-33*motion,0,-17*motion);
                Turn("TrietForeR",-25*motion,0,22*motion);
                Turn("TrietForeL",-25*motion,0,-22*motion);
                Turn("HungArmR",57*motion,0,0);
                Show("Cuffs",true);
                P("Cuffs").SetParent(P("Triet"),false);
                P("Cuffs").localPosition = V(0,1.022f,.382f);
            }
            if (a=="confession") Turn("TrietHead",5,25,0);
            if (a=="finger" || a=="twitch" || a=="reveal")
            {
                var hand = P("Index").position;
                Pose(hand + V(-.151f,.055f,-.388f),hand,32);
                return;
            }
            if (arrested) Pose(V(-1.393f,1.503f,3.48f),V(.62f,1.27f,2.63f),43);
            else if (Current.who=="B" || sceneKey=="tea")
                Pose(V(-.715f,1.398f,.443f), V(-.598f,1.011f,1.95f),46);
            else if (Current.who=="H") Pose(V(.64f,1.695f,1.141f),V(1.89f,1.382f,2.878f),40);
            else
            {
                float height = seated ? Mathf.Lerp(Sight,1.147f,a=="question" ? motion : 1) : Sight;
                float depth = seated ? .174f : .626f;
                if (a=="step") depth+=motion*.412f;
                Pose(V(.341f,height,depth),V(.42f,1.46f,2.56f),seated ? 32 : 37);
            }
        }
    }
}
