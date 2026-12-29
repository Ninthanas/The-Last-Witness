using UnityEngine;

namespace TLW
{
    public sealed partial class NightOne
    {
        static readonly Color night = new Color(.025f,.046f,.057f,.94f);
        static readonly Color brass = new Color(.95f,.763f,.465f);
        static readonly Color ivory = new Color(.95f,.942f,.878f);
        static readonly Color blue = new Color(.565f,.784f,.807f);
        const TextAnchor Center = TextAnchor.MiddleCenter;
        GUIStyle type;
        float Width, Height;
        void Panel(float x, float y, float w, float h, Color c)
        {
            var orig = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color = orig;
        }
        void Text(float x,float y,float w,float h,string value,int size,Color c,
            TextAnchor anchor=TextAnchor.MiddleLeft,bool bold=false)
        {
            type.fontSize = size;
            type.alignment = anchor;
            type.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            type.normal.textColor = c;
            GUI.Label(new Rect(x,y,w,h),value,type);
        }
        bool Option(float x,float y,float w,string key,string label)
        {
            var r = new Rect(x,y,w,58);
            bool hover = r.Contains(Event.current.mousePosition);
            Panel(x,y,w,58,hover ? brass : night);
            Panel(x,y,3,58,brass);
            Text(x+12,y,38,58,key,19,hover ? night : brass,Center,true);
            Text(x+64,y,w-74,58,label,20,hover ? night : ivory);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        string Speaker(string who) => who switch
        {
            "H" => "TRƯỞNG ĐỒN   /   ĐẶNG QUỐC HÙNG",
            "T" => "HOÀNG MINH TRIẾT",
            "B" => "BÀ TƯ",
            "K" => "TRẦN VĂN KHẢI",
            _ => Hero.ToUpperInvariant()
        };
        string Address(string s) => s.Replace("{Cậu/Cô}",woman?"Cô":"Cậu")
            .Replace("{cậu/cô}",woman?"cô":"cậu").Replace("{Anh/Chị}",woman?"Chị":"Anh")
            .Replace("{anh/chị}",woman?"chị":"anh");
        string Objective() => step switch
        {
            Step.Porch => "Đến mái hiên gặp Trưởng đồn Hùng",
            Step.Stairs => body.transform.position.y > 2.7f ? "Rẽ phải đến cửa phòng ngủ" : "Qua cửa chính rồi rẽ trái lên cầu thang",
            Step.Scan => "Soi hiện trường     " + found.Count + "  /  4",
            Step.Downstairs => "Trở xuống phòng khách, đến bàn trà",
            _ => "Ra cổng sắt gặp người cầm ô"
        };

        void OnGUI()
        {
            type ??= new GUIStyle(GUI.skin.label) { wordWrap=true, richText=false, padding=new RectOffset() };
            var previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
            Width = Screen.width/scale;
            Height = Screen.height/scale;
            float cx = Width*.5f, cy = Height*.5f;
            if (step==Step.Error)
                Text(40,40,Width-80,150,"Không thể dựng cảnh   /   "+failure,23,ivory);
            else if (step==Step.Cast)
            {
                Panel(0,0,Width,76,night);
                Panel(0,76,Width,2,brass);
                Text(36,0,620,76,"MƯỜI ĐÊM KHÔNG TRĂNG",26,ivory,TextAnchor.MiddleLeft,true);
                Text(Width-532,0,493,76,"ĐÊM 01     /     CẢNG SƯƠNG    ·    NHÀ HỌ HOÀNG",16,brass,TextAnchor.MiddleRight);
                Text(cx-324,Height-162,648,40,"CHỌN ĐIỀU TRA VIÊN",17,ivory,Center,true);
                if (Option(cx-361,Height-112,348,"1","Hạ Minh Phong     /    1m83")) Begin(false);
                if (Option(cx+13,Height-112,348,"2","Hạ Minh Nguyệt     /    1m69")) Begin(true);
            }
            else if (Free)
            {
                Panel(29,28,429,81,night);
                Panel(29,28,3,81,brass);
                Text(53,37,382,23,"ĐÊM 01     /     "+(step==Step.Scan ? "FOCUS SCAN" : "CẢNG SƯƠNG"),14,brass);
                Text(53,60,395,37,Objective(),19,ivory);
                Text(35,Height-55,600,30,"WASD   Di chuyển      ·      Chuột   Nhìn      ·      Esc   Thả chuột",16,ivory);
                if (released)
                {
                    Panel(cx-223,cy-35,446,70,night);
                    Text(cx-223,cy-35,446,70,"Nhấp chuột để tiếp tục",22,brass,Center);
                }
                else
                {
                    Panel(cx-2,cy-2,4,4,ivory);
                    if (step==Step.Scan)
                    {
                        for (int i=0;i<4;i++)
                        {
                            bool complete = found.Contains(ids[i]);
                            Panel(Width-284,27+39*i,254,36,night);
                            Text(Width-266,27+39*i,239,36,(complete?"✓   ":"·    ")+labels[i],17,complete?blue:ivory);
                            if (complete) continue;
                            var v = eye.WorldToViewportPoint(clues[i]);
                            if (v.z<=0 || v.x<.04f || v.x>.96f || v.y<.07f || v.y>.9f) continue;
                            float x=v.x*Width, y=(1-v.y)*Height;
                            Panel(x-5,y-5,10,10,night);
                            Panel(x-3,y-3,6,6,i==aim?ivory:brass);
                        }
                    }
                    if (hint!=null)
                    {
                        Panel(cx-224,Height-144,448,57,night);
                        Text(cx-224,Height-144,448,57,"[ E ]     "+hint,21,brass,Center);
                    }
                }
            }
            else if (step==Step.Talk)
            {
                float y=Height-199;
                Panel(0,0,Width,31,Color.black);
                Panel(0,y,Width,199,night);
                Panel(cx-513,y,123,3,brass);
                Text(cx-513,y+14,772,31,Speaker(Current.who),16,brass,TextAnchor.MiddleLeft,true);
                Text(cx-513,y+46,1026,117,Address(Current.words),22,ivory,TextAnchor.UpperLeft);
                if (elapsed>=MinDuration(Current.action))
                    Text(cx+209,y+154,304,31,"E   /   Space   /   Nhấp chuột     ›",15,blue,TextAnchor.MiddleRight);
            }
            else if (step==Step.Choice)
            {
                Panel(0,0,Width,Height,new Color(0,0,0,.54f));
                Text(cx-398,cy-137,796,39,"ĐỐI CHIẾU VẬT CHỨNG     /     PHÁ MÊ TÍN",16,brass);
                Text(cx-398,cy-94,796,58,"Vì sao chữ hiện lên trên gương?",32,ivory);
                if (Option(cx-398,cy-8,796,"A","Hơi nước nóng và vết xà phòng trên mặt gương")) Answer(true);
                if (Option(cx-398,cy+61,796,"B","Vết xước mới trên chốt cửa gỗ")) Answer(false);
            }
            if (fade>0) Panel(0,0,Width,Height,new Color(0,0,0,fade));
            if (step==Step.End)
            {
                Text(cx-350,cy-65,700,60,"ĐÊM THỨ NHẤT",36,ivory,Center);
                Text(cx-350,cy+10,700,40,"CẢNG SƯƠNG     /     MẢNH GỖ SỐ 09",17,brass,Center);
            }
            GUI.matrix = previous;
        }
    }
}
