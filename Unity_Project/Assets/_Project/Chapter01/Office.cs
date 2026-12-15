using UnityEngine;
using System.IO;
using System.Linq;
namespace TLW {
public class Office:MonoBehaviour {
 public GameObject desk;
 public string saveName="tlw-office-v1.json";
 public TextAsset source;
 public PlayerProfile profile;
 public CaseData data;
 Walker walker;
 GameObject parcel,door;
 Entry open;
 string mode="menu",reply="";
 string path=>Path.Combine(Application.persistentDataPath,saveName);
 GUIStyle label;
 Vector2 scroll;
 GameObject Box(string id,float x,float y,float z,float w,float h,float depth,string hex){
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
 o.name=id;o.transform.position=new Vector3(x,y,z);o.transform.localScale=new Vector3(w,h,depth);
 ColorUtility.TryParseHtmlString("#"+hex,out var color);
 o.GetComponent<Renderer>().material.color=color;return o;
 }
 void Start(){
 data=JsonUtility.FromJson<CaseData>(source.text);
 Box("Floor",0,-.1f,0,8,.2f,10,"685142");
 foreach(int i in new[]{-1,1}){
 Box("Wall",4*i,1.8f,0,.2f,3.6f,10,"56605A");
 Box("Wall",0,1.8f,5*i,8,3.6f,.2f,"56605A");}
 door=Box("Door",0,1.15f,3,1.6f,2.3f,.16f,"7F4831");
 foreach(int i in new[]{-1,1})Box("Wall",2.4f*i,1.8f,3,3.2f,3.6f,.15f,"52605C");
 parcel=Box("Parcel",0,.3f,3.6f,1,.6f,.7f,"C99859");
 for(int i=0;i<10;i++)Box("Letter",0,.63f+i*.024f,3.6f,.56f,.02f,.36f,"FFE6AC").transform.SetParent(parcel.transform,true);
 var table=Box("Desk",0,.45f,-2.7f,3,.9f,1,"743E25");
 if(desk){
 var art=Instantiate(desk,new Vector3(0,0,-2.7f),Quaternion.Euler(90,0,0));
 var r=art.GetComponentInChildren<Renderer>();
 r.sharedMaterial=table.GetComponent<Renderer>().sharedMaterial;
 table.GetComponent<Renderer>().enabled=false;
 }
 Box("Tape",0,1.05f,-2.7f,.8f,.3f,.5f,"373D42");
 Box("Phone",-1,1.08f,-2.7f,.55f,.36f,.44f,"242324");
 Box("Photo",1,1.16f,-2.7f,.4f,.52f,.07f,"E9BD85");
 walker=new GameObject("Investigator").AddComponent<Walker>();
 walker.transform.position=Vector3.up*1.05f;
 walker.eye=Camera.main.transform;walker.eye.SetParent(walker.transform,false);walker.eye.localPosition=Vector3.up*.55f;
 Show("menu");
 }
 void Show(string next){
 mode=next;scroll=Vector2.zero;
 Cursor.lockState=mode=="walk"?CursorLockMode.Locked:CursorLockMode.None;
 Cursor.visible=mode!="walk";
 }
 public void Begin(string person){
 profile=new PlayerProfile{name=person,scene=gameObject.scene.name};
 profile.Save(path);Resume();
 }
 void Resume(){
 door.SetActive(!profile.done.Contains("Door"));parcel.SetActive(!door.activeSelf);
 Show(profile.done.Contains("Phone")?"title":"walk");
 if(profile.done.Count==0&&knocks==0)InvokeRepeating(nameof(Knock),.2f,.36f);
 }
 int knocks;
 void Knock(){
 knocks++;if(knocks!=4)Tone(135,.12f);
 if(knocks>=5)CancelInvoke(nameof(Knock));
 }
 void Tone(float hz,float seconds){
 var clip=AudioClip.Create("cue",(int)(22050*seconds),1,22050,false);
 var samples=new float[clip.samples];
 for(int i=0;i<samples.Length;i++)samples[i]=.4f*Mathf.Sin(i*hz*6.283f/22050)*(1-i/(float)samples.Length);
 clip.SetData(samples,0);AudioSource.PlayClipAtPoint(clip,walker.eye.position);
 }
 Entry Target(){var id=walker.Focus();return data.entries.FirstOrDefault(e=>e.id==id); }
 public bool Inspect(Entry e){
 if(!e.Available(profile))return false;
 open=e;reply="";if(e.evidence!="")profile.Add(e.evidence);
 Show("read");return true;
 }
 public void Finish(){
 if(!profile.done.Contains(open.id))profile.done.Add(open.id);
 if(open.id=="Tape")Tone(790,1);
 profile.Save(path);Resume();
 }
 void Update(){
 if(mode=="walk"){
 walker.Tick(profile.sensitivity);
 if(Input.GetKeyDown(KeyCode.E)&&Target() is Entry e)Inspect(e);
 if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.Escape))Show("journal");
 }else if(mode=="journal"&&Input.GetKeyDown(KeyCode.Escape))Show("walk");
 }
 bool Button(string text)=>GUILayout.Button(text,GUILayout.Height(42));
 void OnGUI(){
 GUI.skin.button.fontSize=18;
 label??=new GUIStyle(GUI.skin.label){fontSize=20,wordWrap=true};
 if(mode=="walk"){
 GUI.Label(new Rect(Screen.width/2-5,Screen.height/2-14,30,30),"+",label);
 var t=Target();
 var goal=data.entries.Take(5).FirstOrDefault(e=>!profile.done.Contains(e.id));
 GUI.Box(new Rect(0,0,Screen.width,65),"");
 GUI.Label(new Rect(15,4,Screen.width-20,65),"WASD • Chuột • Tab Sổ tay    /    "+goal?.title+"\n"+(t==null?"":t.Available(profile)?"E   "+t.title:"Chưa đến bước này"),label);return;
 }
 GUI.Box(new Rect(0,0,Screen.width,Screen.height),"");
 GUILayout.BeginArea(new Rect(Screen.width*.16f,25,Screen.width*.68f,Screen.height-45));
 scroll=GUILayout.BeginScrollView(scroll);
 GUILayout.Label("THE LAST WITNESS    /    VĨNH AN    •    11.1998",label);
 if(mode=="menu"){
 if(Button("Chơi mới"))Show("select");
 if(File.Exists(path)&&Button("Tiếp tục")){profile=PlayerProfile.Load(path);Resume();}
 }else if(mode=="select"){
 foreach(string n in new[]{"Hạ Minh Phong","Hạ Minh Nguyệt"})if(Button(n))Begin(n);
 }else if(mode=="read"){
 GUILayout.Label(open.title+"\n"+open.Text(profile),label);
 if(open.id=="Phone"){
 if(Button("Nạn nhân là ai?")){profile.choice="victim";reply="Thẩm Đức Viễn. Thẩm phán đã nghỉ hưu.";}
 if(Button("Ai báo án?")){profile.choice="caller";reply="Chính ông ấy. Ít nhất, tên trên phiếu là tên ông ấy.";}
 GUILayout.Label(reply,label);}
 if((open.id!="Phone"||reply!="")&&Button("Ghi nhận"))Finish();
 }else if(mode=="journal"){
 GUILayout.Label(profile.name+" • Độ nhạy chuột",label);
 profile.sensitivity=GUILayout.HorizontalSlider(profile.sensitivity,.4f,6);
 foreach(var e in data.entries.Where(x=>profile.found.Contains(x.evidence))){
 GUILayout.Label(e.title+"\n"+e.Text(profile),label);
 if(e.id=="Letter"&&profile.found.Contains("C01-E001")&&Button(profile.verified.Contains(e.evidence)?"Đã kiểm tra":"Đối chiếu ảnh với phong bì 01"))profile.Verify(e.evidence);}
 if(Button("Lưu và quay lại")){profile.Save(path);Show("walk");}
 }else GUILayout.Label("CHAPTER 01 — THE DEAD MAN'S CALL\nCUỘC GỌI CỦA NGƯỜI CHẾT\nHết bản thử mở đầu",label);
 GUILayout.EndScrollView();GUILayout.EndArea();
 }
}
}
