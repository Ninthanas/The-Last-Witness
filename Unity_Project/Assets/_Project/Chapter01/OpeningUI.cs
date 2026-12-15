using UnityEngine;

namespace TLW
{
    public partial class Office
    {
        float sens = 2f;
        static readonly Color paper = new Color(.92f, .852f, .706f);
        static readonly Color ink = new Color(.066f, .089f, .092f);
        static readonly Color brass = new Color(.831f, .65f, .389f);
        static readonly Color seal = new Color(.525f, .19f, .12f);
        static readonly Color shade = new Color(.025f, .044f, .053f, .935f);
        static readonly Color ivory = new Color(.988f, .949f, .84f);
        static readonly Color muted = new Color(.734f, .738f, .695f);
        static readonly Color fine = new Color(.772f, .692f, .543f, .42f);
        static readonly Color ruled = new Color(.191f, .146f, .115f, .33f);
        const string PhongName = "HẠ MINH PHONG", NguyetName = "HẠ MINH NGUYỆT";
        Font uiSans, uiSerif;
        GUIStyle uiText;
        readonly GUIContent uiContent = new GUIContent();
        Texture2D dossier, portraitM, portraitF, twilight, veil;
        float leftEdge, topEdge;
        bool repaint;
        string zoomValue, speedValue;
        int displayedZoom, displayedSpeed;
        static readonly string[] questions = {
            "Chưa có manh mối.",
            "Ai đã gửi kiện hàng?",
            "Người nói trong băng cassette là ai?",
            "Chín lời khai năm 1980 liên quan đến chuyện gì?",
            "Cha mình biết những gì về vụ án đó?",
            "Tại sao Thẩm Đức Viễn lại báo án trước khi qua đời?"
        };

        // Draw the period illustrations once. Screen coordinates use a top-left origin.
        sealed class Plate
        {
            readonly int width, height;
            readonly Color32[] pixels;
            public Plate(int w, int h) { width = w; height = h; pixels = new Color32[w * h]; }
            public void Bar(int x, int y, int w, int h, Color32 c)
            {
                int endX = Mathf.Min(x+w, width), endY = Mathf.Min(y+h, height);
                for (int j = Mathf.Max(0,y); j < endY; j++)
                    for (int i = Mathf.Max(0,x); i < endX; i++)
                        pixels[(height-1-j)*width+i] = c;
            }
            public void Disc(int x, int y, int radius, Color32 c)
            {
                for (int k=-radius; k<=radius; k++) {
                    int dx = (int)Mathf.Sqrt(radius*radius-k*k);
                    Bar(x-dx, y+k, 2*dx+1, 1, c);
                }
            }
            public void Shape(Color32 c, params int[] xy)
            {
                int top=height, bottom=0;
                for(int i=1;i<xy.Length;i+=2) { top=Mathf.Min(top,xy[i]); bottom=Mathf.Max(bottom,xy[i]); }
                int[] cuts = new int[xy.Length / 2];
                for (int y=top; y<bottom; y++) {
                    int count=0;
                    for(int i=0,j=xy.Length-2; i<xy.Length; j=i,i+=2) {
                        int a=xy[i+1], b=xy[j+1];
                        if((a<=y)==(b<=y)) continue;
                        cuts[count++]=xy[i]+(xy[j]-xy[i])*(y-a)/(b-a);
                    }
                    System.Array.Sort(cuts,0,count);
                    for(int i=1;i<count;i+=2) Bar(cuts[i-1],y,cuts[i]-cuts[i-1],1,c);
                }
            }
            public Texture2D Finish(string name)
            {
                var t = new Texture2D(width,height,TextureFormat.RGBA32,true) {
                    name=name, wrapMode=TextureWrapMode.Clamp, hideFlags=HideFlags.DontSave
                };
                t.SetPixels32(pixels);
                t.Apply(true,true);
                return t;
            }
        }

        static Texture2D Portrait(bool female)
        {
            var p = new Plate(160,206);
            Color32 charcoal = new Color32(36,45,43,255);
            Color32 collar = new Color32(112,113,98,255);
            p.Bar(0,0,160,206,new Color32(180,165,133,255));
            for(int y=22; y<206; y+=27) p.Bar(0,y,160,1,new Color32(149,141,115,255));
            p.Disc(80,78,60,new Color32(206,191,154,255));
            if(female) {
                p.Shape(charcoal,24,206,30,172,57,147,66,126,44,135,40,104,37,69,44,43,64,28,91,27,110,40,116,54,108,54,109,68,106,74,116,87,108,90,107,96,103,97,106,100,103,103,101,112,93,114,86,113,84,135,115,153,131,175,143,206);
                p.Disc(45,91,19,charcoal);
                p.Shape(collar,53,149,64,136,79,153,74,163);
                p.Shape(collar,84,135,97,144,90,160,81,153);
                p.Shape(collar,36,167,49,152,67,178,59,180,79,206,48,181,56,177);
                p.Disc(72,94,2,paper);
            } else {
                p.Shape(charcoal,7,206,18,166,53,140,60,113,45,92,39,62,43,39,62,28,80,24,97,28,123,28,116,39,122,37,109,51,113,66,111,72,120,85,114,88,111,95,108,97,111,100,106,103,105,112,96,115,87,114,90,132,118,151,135,163,150,206);
                p.Shape(collar,51,138,59,125,89,151,78,166);
                p.Shape(collar,93,136,103,143,101,161,91,152);
                p.Shape(collar,22,169,46,143,64,172,56,175,88,206,47,174,57,170);
            }
            return p.Finish(female ? "Dossier Moon" : "Dossier Wind");
        }

        static Texture2D Night()
        {
            var p = new Plate(720,384);
            Color32 silhouette = new Color32(13,24,32,255);
            for(int y=0;y<384;y++)
                p.Bar(0,y,720,1,Color.Lerp(new Color(.047f,.111f,.176f),new Color(.41f,.556f,.6f),y/232f));
            p.Disc(490,99,45,new Color32(244,226,187,255));
            p.Shape(new Color32(51,81,94,255),0,152,95,137,146,150,232,133,282,152,339,148,391,159,444,150,530,163,620,142,720,149,720,201,0,201);
            var rng=new System.Random(1980);
            for(int x=0;x<720;x+=15) {
                int h=rng.Next(6,27);
                p.Bar(x,195-h,16,h,new Color32(34,55,63,255));
                if(rng.Next(3)==0) p.Bar(x+5,190-h/2,4,2,brass);
            }
            p.Bar(0,195,720,95,new Color32(48,75,83,255));
            for(int i=0;i<97;i++)p.Bar(rng.Next(455,515),rng.Next(196,278),rng.Next(2,27),1,new Color32(138,159,150,255));
            p.Bar(0,220,720,6,silhouette);
            for(int i=0;i<720;i+=64) p.Bar(i,220,5,90,silhouette);
            p.Bar(0,279,720,105,silhouette);
            p.Disc(306,143,23,silhouette);
            p.Shape(silhouette,244,283,252,197,270,182,293,174,296,149,321,151,324,176,348,186,357,207,375,219,402,213,415,221,377,236,352,232,349,283);
            p.Disc(401,194,17,silhouette);
            p.Shape(silhouette,368,281,376,221,394,208,410,205,427,225,434,283);
            p.Shape(silhouette,0,0,149,0,98,31,38,39,0,75);
            p.Bar(0,0,21,295,silhouette);
            p.Bar(674,0,46,295,silhouette);
            return p.Finish("Vinh An 1980");
        }

        void InitUI()
        {
            uiSans = Font.CreateDynamicFontFromOSFont("Arial",30);
            uiSerif = Font.CreateDynamicFontFromOSFont("Times New Roman",48);
            uiText = new GUIStyle {wordWrap=true,alignment=TextAnchor.MiddleLeft};
            portraitF=Portrait(true); portraitM=Portrait(false); twilight=Night();
            var grain=new Plate(252,190);
            var random=new System.Random(1972);
            for(int i=0;i<252;i++)for(int j=0;j<190;j++)grain.Bar(i,j,1,1,
                Color.Lerp(paper,ivory,(float)random.NextDouble()*.46f));
            dossier=grain.Finish("Letterpress paper");
            var grad=new Plate(256,1);
            for(int i=0;i<256;i++)grad.Bar(i,0,1,1,new Color(.025f,.044f,.053f,1-Mathf.SmoothStep(.02f,1f,i/256f)));
            veil=grad.Finish("Left falloff");
        }
        void ReleaseUI()
        {
            if (portraitM) Destroy(portraitM);
            if (portraitF) Destroy(portraitF);
            if (twilight) Destroy(twilight);
            if (dossier) Destroy(dossier);
            if (veil) Destroy(veil);
            if (uiSans) Destroy(uiSans);
            if (uiSerif) Destroy(uiSerif);
        }
        void R(float x,float y,float w,float h,Color c)
        {
            if (!repaint) return;
            GUI.color=c;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void T(float x,float y,float w,float h,string t,int size=22,bool dark=false,
               bool serif=false,Color? color=null,bool bold=false)
        {
            if(!repaint || string.IsNullOrEmpty(t))return;
            uiText.font=serif ? uiSerif : uiSans;
            uiText.fontSize=size;
            uiText.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            uiText.normal.textColor=color??(dark?ink:ivory);
            uiContent.text=t;
            uiText.Draw(new Rect(x,y,w,h),uiContent,false,false,false,false);
        }
        bool B(float x,float y,string t,float w=275,bool accent=false)
        {
            var rect=new Rect(x,y,w,46);
            bool hot=rect.Contains(Event.current.mousePosition);
            R(x,y,w,46,hot?brass:accent?paper:ink);
            R(x,y+45,w,1,hot?seal:fine);
            T(x+15,y,w-22,46,t,20,hot||accent,bold:accent);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }

        void OnGUI()
        {
            repaint=Event.current.type==EventType.Repaint;
            if(!repaint&&(state=="walk"||state=="call"||state=="memory"||state=="tape"||state=="stamp"))return;
            if(uiText==null)InitUI();
            float s=Mathf.Min(Screen.width/1200f, Screen.height/640f);
            if(s<=0)return;
            leftEdge=(1200-Screen.width/s)*.5f;
            topEdge=(640-Screen.height/s)*.5f;
            var original=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3(-leftEdge*s,-topEdge*s,0),Quaternion.identity,new Vector3(s,s,1));
            try {
                DrawInterface();
                if(!string.IsNullOrEmpty(saveError)&&(state=="menu"||state=="journal")) {
                    R(48,574,1104,60,ink);
                    T(67,577,1067,55,saveError,18,color:paper);
                }
            }
            finally {GUI.matrix=original;}
        }
        void DrawInterface()
        {
            switch(state){
                case "walk":
                    R(597,317,6,6,ink); R(598,318,4,4,string.IsNullOrEmpty(prompt)?paper:brass);
                    R(28,25,494,68,shade); R(28,25,3,68,brass);
                    T(46,29,465,31,goals[step],22);
                    T(46,60,470,27,"WASD   Di chuyển     /     Tab   Sổ tay     /     Esc   Dừng",16,color:muted);
                    if(!string.IsNullOrEmpty(prompt)){
                        R(396,480,408,56,shade);
                        R(407,490,39,36,brass);
                        T(419,490,27,36,"E",21,true,bold:true);
                        T(464,480,332,56,prompt,22);
                    }
                    return;
                case "menu":
                    if(repaint)GUI.DrawTexture(new Rect(leftEdge,topEdge,725-leftEdge,640-2*topEdge),veil);
                    R(60,65,68,3,brass);
                    T(61,78,400,34,"VĨNH AN     /     THÁNG 11   •   1998",17,color:brass);
                    T(55,120,450,87,"THE LAST",78,serif:true);
                    T(55,200,450,90,"WITNESS",78,serif:true);
                    if(B(61,330,"Trò chơi mới",290,true)){Set("select");return;}
                    if(valid){if(B(61,386,"Tiếp tục",290)){Continue();return;}}
                    else T(76,386,325,46,"Tiếp tục    /    Chưa có bản lưu",18,color:muted);
                    if(B(61,442,"Cài đặt",290)){Set("settings");return;}
                    if(B(61,498,"Thoát",290)){
#if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying=false;
#else
                        Application.Quit();
#endif
                    }
                    return;
                case "inspect":
                    R(606,topEdge,594-leftEdge,640-2*topEdge,shade);
                    T(655,65,510,31,"BIÊN BẢN KIỂM TRA      /      12.11.1998",17,color:brass);
                    R(655,116,475,1,fine);
                    T(655,130,500,82,inspectionHeader,37,serif:true);
                    T(655,216,478,165,inspectionText,23);
                    T(655,396,495,32,inspectingBack?"MẶT SAU":"MẶT TRƯỚC",17,color:brass);
                    T(655,428,500,35,"Kéo chuột để xoay   •   Cuộn để thu phóng   •   F lật",18);
                    if(B(655,487,inspectAction,288,true)){Accept();return;}
                    if(B(955,487,"Esc    Đặt xuống",178)){ExitInspection();return;}
                    return;
                case "memory":
                    R(leftEdge,topEdge,1200-2*leftEdge,640-2*topEdge,ink);
                    if(repaint)GUI.DrawTexture(new Rect(0,0,1200,640),twilight);
                    T(70,46,455,52,"VĨNH AN   /   1980",22);
                    DrawDialogue();
                    return;
                case "call":
                case "tape":
                    R(leftEdge,topEdge,1200-2*leftEdge,640-2*topEdge,new Color(.012f,.021f,.025f,.43f));
                    DrawDialogue();
                    return;
            }
            R(leftEdge,topEdge,1200-2*leftEdge,640-2*topEdge,shade);
            switch(state){
                case "select":
                    T(68,36,1000,57,"Hồ sơ điều tra viên",44,serif:true);
                    T(894,59,265,32,"PHÒNG HÌNH SỰ    /    1998",17,color:brass);
                    for(int i=0;i<2;i++){
                        int x=68+i*547;bool f=i==1,selected=woman==f;
                        R(x,120,202,26,selected?brass:paper);
                        if(repaint){
                            GUI.DrawTexture(new Rect(x,140,516,364),dossier);
                            GUI.DrawTexture(new Rect(x+26,171,144,186),f?portraitF:portraitM);
                        }
                        T(x+21,122,183,21,f?"VA     /     02":"VA     /     01",16,true,bold:true);
                        T(x+192,164,320,58,f?NguyetName:PhongName,27,true,true,bold:true);
                        R(x+192,227,288,1,ruled);
                        T(x+192,233,304,93,"Sinh năm 1972   •   26 tuổi\nĐiều tra viên hình sự",20,true);
                        T(x+192,324,310,32,f?"TRĂNG":"GIÓ",18,color:seal,bold:true);
                        T(x+26,360,310,35,"Chân dung minh họa",16,true);
                        if(selected)T(x+353,360,151,35,"ĐÃ CHỌN",18,color:seal,bold:true);
                        R(x+26,401,459,1,ruled);
                        if(B(x+26,425,selected?"Tiếp nhận hồ sơ":"Chọn hồ sơ",462)){
                            if(selected)Begin(f);else woman=f;
                            return;
                        }
                    }
                    if(B(68,540,"Quay lại",200))Menu();
                    return;
                case "stamp":
                    float y=218-100*Mathf.Max(0,1-elapsed*5);
                    R(300,y,600,194,paper);R(335,y+38,530,4,seal);R(335,y+151,530,4,seal);
                    T(366,y+40,502,108,"TIẾP NHẬN HỒ SƠ",46,color:seal,bold:true);
                    return;
                case "title":
                    T(205,140,940,60,"THE LAST WITNESS      /      CHAPTER 01",20,color:brass);
                    R(205,204,128,2,brass);
                    T(200,215,980,107,"THE DEAD MAN'S CALL",66,serif:true,color:Color.Lerp(ink,ivory,Mathf.Clamp01(elapsed)));
                    T(205,314,880,53,"CUỘC GỌI CỦA NGƯỜI CHẾT",26);
                    if(B(205,449,"Trở về trình đơn")){Menu();return;}
                    if(B(495,449,"Sổ tay"))Set("journal");
                    return;
                case "note":
                    string body="Đêm nay, mưa còn kéo dài ở phía bến phà.";
                    foreach(var e in data.entries)if(e.id==reply){body=e.Text(profile);break;}
                    T(155,145,875,255,body,33,serif:true);
                    if(B(155,455,"Đóng"))Set("walk");
                    return;
                case "review":
                    if(repaint)GUI.DrawTexture(new Rect(80,38,1040,550),dossier);
                    T(122,63,900,63,open.title,36,true,true);
                    R(122,136,944,1,ruled);
                    T(122,145,944,325,reviewText,22,true);
                    if(canReviewModel&&B(122,500,"Kiểm tra hiện vật")){ReviewModel();return;}
                    if(open.id=="Tape"&&step>=6&&B(424,500,"Nghe lại")){Play("tape");return;}
                    if(B(775,500,"Về sổ tay"))Set("journal");
                    return;
                case "settings":
                    T(255,75,640,80,"Cài đặt",46,serif:true);
                    DrawControls(256,195,650);
                    if(B(255,451,"Lưu và trở về",310,true)){SaveSettings();Menu();}
                    return;
                default:
                    DrawJournal();return;
            }
        }

        void DrawDialogue()
        {
            R(leftEdge,423,1200-2*leftEdge,217-topEdge,shade);
            T(101,435,898,35,lines[index].speaker,21,color:brass,bold:true);
            T(100,471,1010,103,Caption(),27);
            T(101,579,970,32,paused?"Space   Tiếp tục":"Space   Tạm dừng      /      Enter   Câu tiếp",17,color:muted);
            if(state=="tape")R(100,419,1000f*(index+1)/lines.Length,3,brass);
        }

        void DrawControls(float x,float y,float w)
        {
            if (displayedSpeed!=Mathf.RoundToInt(sens*10)) {
                displayedSpeed=Mathf.RoundToInt(sens*10);
                speedValue=sens.ToString("0.0");
            }
            if (displayedZoom!=Mathf.RoundToInt(fov)) {
                displayedZoom=Mathf.RoundToInt(fov);
                zoomValue=displayedZoom+"°";
            }
            T(x,y,w-80,34,"Độ nhạy chuột",20);
            T(x+w-62,y,62,34,speedValue,20,color:brass);
            sens=GUI.HorizontalSlider(new Rect(x,y+45,w,28),sens,.4f,6);
            T(x,y+85,w-80,34,"Góc nhìn",20);
            T(x+w-62,y+85,62,34,zoomValue,20,color:brass);
            fov=GUI.HorizontalSlider(new Rect(x,y+130,w,28),fov,50,85);
        }

        void DrawJournal()
        {
            T(64,29,850,69,"Sổ tay điều tra",46,serif:true);
            T(793,40,360,50,profile.name,22,color:brass);
            R(64,111,1074,1,fine);
            T(65,123,614,35,"CÂU HỎI ĐANG MỞ",17,color:brass);
            int last=step>=7?5:step>=6?4:step>=3?1:0;
            int start=last==0?0:1;
            for(int i=start;i<=last;i++)
                T(65,163+(i-start)*30,678,30,questions[i],20);
            T(65,317,580,38,"VẬT CHỨNG",17,color:brass);
            int y=360;
            foreach(var e in data.entries) {
                if(string.IsNullOrEmpty(e.evidence)||!profile.found.Contains(e.evidence))continue;
                T(65,y,150,45,e.evidence,17,color:muted);
                if(B(218,y,e.title,450)){Review(e);return;}
                y+=51;
            }
            if(y==360)T(65,y,590,45,"Chưa có vật chứng.",20,color:muted);
            R(745,139,1,422,fine);
            DrawControls(791,151,346);
            if(B(791,382,step==7?"Lưu và về tựa chương":"Lưu và trở lại",346,true)){CloseJournal();return;}
            if(B(791,443,"Trình đơn chính",346)){SaveSettings();Menu();}
        }
    }
}
