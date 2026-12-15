using UnityEngine;
using System.Linq;
namespace TLW {
public partial class Office {
 float sens=2;
 Color paper=new Color(.94f,.85f,.68f),ink=new Color(.09f,.105f,.12f),gold=new Color(.88f,.63f,.32f);
 Font font;
 void R(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void T(float x,float y,float w,float h,string t,int size=22,bool dark=false){
 var style=new GUIStyle{font=font,fontSize=size,wordWrap=true,alignment=TextAnchor.MiddleLeft};
 style.normal.textColor=dark?ink:paper;
 GUI.Label(new Rect(x,y,w,h),t,style);}
 bool B(float x,float y,string t,float w=275){
 var r=new Rect(x,y,w,44);
 R(x,y,w,44,r.Contains(Event.current.mousePosition)?gold:paper);
 T(x+14,y,w-20,44,t,21,true);
 return GUI.Button(r,"",GUIStyle.none);}
 void Disk(float x,float y,float r,Color c){
 for(int i=0;i<48;i++){float z=i/24f-1;float a=r*Mathf.Sqrt(1-z*z);R(x-a,y+r*z,2*a,r/24+1,c);}}
 void Figure(float x,float y,float r,bool f){
 Disk(x,y,r,ink);if(f)Disk(x+r*.78f,y+r*.56f,r*.52f,ink);
 R(x-r*.45f,y,r*.9f,2*r,ink);Disk(x,y+r*2.5f,r*1.45f,ink);}
 void OnGUI(){
 if(!font)font=Font.CreateDynamicFontFromOSFont("Arial",30);
 float s=Mathf.Min(Screen.width/1200f,Screen.height/600f);
 GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1200*s)/2,(Screen.height-600*s)/2,0),Quaternion.identity,Vector3.one*s);
 var shade=new Color(.025f,.035f,.048f,.92f);
 if(state=="menu"){
 R(-500,-500,970,1600,shade);R(62,64,65,4,gold);
 T(62,80,390,40,"VĨNH AN     /     11     •     1998",18);
 T(60,120,410,128,"THE LAST\nWITNESS",59);
 if(B(64,288,"Trò chơi mới"))Set("select");
 if(valid){if(B(64,346,"Tiếp tục"))Continue();}else T(80,346,300,44,"Tiếp tục    —    Chưa có bản lưu",17);
 if(B(64,404,"Cài đặt"))Set("settings");
 if(B(64,462,"Thoát")){
#if UNITY_EDITOR
 UnityEditor.EditorApplication.isPlaying=false;
#else
 Application.Quit();
#endif
 }return;}
 if(state=="walk"){
 R(597,297,6,6,paper);R(24,24,470,72,shade);T(40,28,430,32,goals[step]);T(40,60,440,26,"WASD   Di chuyển     •     Tab   Sổ tay     •     E   Xem",16);
 if(focus==order[step]||focus=="Photo"||focus=="Radio"||focus=="Desk"){
 R(415,445,370,52,shade);T(440,446,340,50,"E    /    "+(data.entries.FirstOrDefault(e=>e.id==focus)?.title??"Đài phát thanh"));}
 return;}
 if(state=="inspect"){
 R(592,0,608,600,shade);T(630,70,520,50,"VẬT CHỨNG     /     12.11.98",18);
 T(630,140,510,200,reply switch{"Parcel"=>"Kiện gửi riêng • Phòng điều tra\nKhông ghi tên người gửi.","Letter"=>"01   Đã mở\n02   03   04   05   06   07   08   09   10\nChín phong bì còn niêm kín.","Victim"=>data.entries[2].body,_=>"Đừng nghe nếu vẫn còn tin cha mình."},28);
 T(630,360,530,70,"Kéo chuột để xoay • Cuộn để phóng to",18);
 if(B(630,455,reply=="Letter"?"Xem ảnh trong bì":"Ghi nhận"))Accept();return;}
 R(-800,-600,2800,1800,shade);
 if(state=="select"){
 T(110,32,900,65,"ĐỘI ĐIỀU TRA     /     CHỌN HỒ SƠ",25);
 for(int i=0;i<2;i++){
 int x=110+i*506;R(x,120,465,360,paper);R(x+28,150,120,150,gold);Figure(x+88,193,25,i==1);
 T(x+170,145,285,155,(i==0?"HẠ MINH PHONG":"HẠ MINH NGUYỆT")+"\n1972    /    26 tuổi\nĐiều tra viên hình sự\n"+(i==0?"Gió":"Trăng"),22,true);
 T(x+28,316,410,42,"VĨNH AN    •    Ảnh minh họa tạm",17,true);
 if(woman==(i==1))R(x+28,370,275,5,ink);
 if(B(x+28,389,woman==(i==1)?"Xác nhận hồ sơ":"Chọn hồ sơ")){if(woman==(i==1))Begin(woman);else woman=i==1;}
 }if(B(110,515,"Quay lại"))Menu();return;}
 if(state=="stamp"){R(300,210,600,160,paper);R(300,210,600*Mathf.Clamp01(elapsed*4),8,Color.red);T(358,210,500,160,"TIẾP NHẬN HỒ SƠ",34,true);return;}
 if(state=="memory"||state=="tape"||state=="call"){
 if(state=="memory"){
 R(-600,-300,2400,900,new Color(.11f,.21f,.29f));Disk(805,142,87,paper);Figure(485,166,72,false);Figure(655,247,46,woman);R(-500,352,2200,260,ink);
 T(85,55,500,48,"MÙA TRĂNG    /    1980");}
 T(110,355,900,44,lines[index].speaker.ToUpperInvariant(),18);
 T(110,391,990,112,Caption(),29);
 T(110,524,980,48,(paused?"Đang dừng":"Đang phát")+"    •    Space   Dừng / phát     •    Enter   Tiếp",18);return;}
 if(state=="title"){
 GUI.contentColor=new Color(1,1,1,Mathf.Clamp01(elapsed));
 T(236,120,900,60,"THE LAST WITNESS     /     CHAPTER 01");
 T(230,197,950,100,"THE DEAD MAN'S CALL",62);T(236,305,900,60,"CUỘC GỌI CỦA NGƯỜI CHẾT",29);
 GUI.contentColor=Color.white;
 if(B(236,455,"Trở về trình đơn"))Menu();if(B(530,455,"Sổ tay"))Set("journal");return;}
 if(state=="note"){
 T(160,180,800,200,reply=="Radio"?"Đêm nay, mưa còn kéo dài ở phía bến phà.":data.entries.First(e=>e.id==reply).Text(profile),30);
 if(B(160,430,"Đóng"))Set("walk");return;}
 if(state=="review"){R(55,50,1100,525,ink);T(110,80,970,365,open.id=="Phone"?string.Join("\n",JsonUtility.FromJson<ScriptBook>(scriptBook.text).lines.Where(x=>x.group=="call").Select(x=>woman&&x.female.Length>0?x.female:x.vi)):open.Text(profile));if(open.id=="Tape"&&B(300,460,"Nghe lại"))Play("tape");if(B(700,460,"Đóng"))Set("journal");return;}
 T(110,40,900,50,"ĐỘ NHẠY CHUỘT");sens=GUI.HorizontalSlider(new Rect(110,105,400,40),sens,.4f,6);
 if(state=="settings"){if(B(110,200,"Trở về"))Menu();return;}
 var q=step>=3?"Ai đã gửi kiện hàng?":"Chưa có manh mối.";
 if(step>=6)q+="\nNgười nói trong băng cassette là ai?\nChín lời khai năm 1980 liên quan đến chuyện gì?\nCha mình biết những gì về vụ án đó?";
 if(step>=7)q+="\nTại sao Thẩm Đức Viễn lại báo án trước khi qua đời?";
 T(110,145,960,180,q);
 int y=325;
 foreach(var e in data.entries.Where(e=>profile.found.Contains(e.evidence))){
 if(B(110,y,e.title+"    /    "+e.evidence,520)){Set("review");open=e;}y+=50;}
 if(B(720,385,"Lưu và trở lại")){profile.sensitivity=sens;profile.Save(path);Set(step==7?"title":"walk");}
 if(B(720,450,"Trình đơn"))Menu();
 }
}
}
