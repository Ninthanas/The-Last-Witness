using UnityEngine;
using System.IO;
using System.Linq;
namespace TLW {
[System.Serializable] public class Cue {public string id,group,speaker,vi,female,en,audio,eventId;public float seconds;}
[System.Serializable] public class ScriptBook {public Cue[] lines;}
public partial class Office:MonoBehaviour {
 public GameObject desk;
 public string saveName="tlw-office-v1.json";
 public TextAsset source;
 public PlayerProfile profile;
 public CaseData data;
 Walker walker;
 GameObject parcel,door;
 Entry open;
 string reply="";
 string path=>Path.Combine(Application.persistentDataPath,"slice-"+saveName);
 GUIStyle label;
 Vector2 scroll;
 GameObject Box(string id,float x,float y,float z,float w,float h,float depth,string hex){
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
 o.name=id;o.transform.position=new Vector3(x,y,z);o.transform.localScale=new Vector3(w,h,depth);
 ColorUtility.TryParseHtmlString("#"+hex,out var color);
 o.GetComponent<Renderer>().material.color=color;return o;
 }

 public string state="menu";
 public int step,index;
 public Cue[] lines;
 public TextAsset scriptBook;
 public bool woman,paused;
 float elapsed,zoom=1,turn,foot;
 string[] order={"Memory","Door","Parcel","Letter","Cassette","Tape","Phone"};
 string[] goals={"","Kiểm tra cửa phòng.","Nhìn xuống và nhặt kiện hàng.","Mở phong bì 01.","Đọc nhãn băng.","Quay lại bàn • Bật máy cassette.","Nhấc điện thoại.",""};
 GameObject preview;
 Vector3 spawn;
 public bool Valid(){
 try{
 var p=PlayerProfile.Load(path);
 return File.ReadAllText(path).Contains("\"done\"")&&p!=null&&p.scene==gameObject.scene.name&&(p.name=="Hạ Minh Phong"||p.name=="Hạ Minh Nguyệt")&&p.done.Count<=7&&p.done.SequenceEqual(order.Take(p.done.Count))&&p.sensitivity>=.4f&&p.sensitivity<=6&&p.found.SequenceEqual(Evidence(p.done.Count));
 }catch{return false;}
 }
 string[] Evidence(int s)=>new[]{"C01-E001","C01-E003","C01-E002","C01-E004"}.Take(s>=7?4:s>=5?3:s>=4?2:s>=3?1:0).ToArray();
 void Start(){
 data=JsonUtility.FromJson<CaseData>(source.text);
 Box("Floor",0,-.1f,0,8,.2f,10,"685142");
 foreach(int i in new[]{-1,1}){
 Box("Wall",4*i,1.8f,0,.2f,3.6f,10,"56605A");
 Box("Wall",0,1.8f,5*i,8,3.6f,.2f,"56605A");}

 foreach(int i in new[]{-1,1})Box("Wall",2.4f*i,1.8f,3,3.2f,3.6f,.15f,"52605C");
 var table=Box("Desk",0,.45f,-2.7f,3,.9f,1,"743E25");
 if(desk){
 var art=Instantiate(desk,new Vector3(0,0,-2.7f),Quaternion.Euler(90,0,0));
 var r=art.GetComponentInChildren<Renderer>();
 r.sharedMaterial=table.GetComponent<Renderer>().sharedMaterial;
 table.GetComponent<Renderer>().enabled=false;
 }

 Interior();
 walker=new GameObject("Investigator").AddComponent<Walker>();
 walker.transform.position=Vector3.up*1.05f;
 walker.eye=Camera.main.transform;walker.eye.SetParent(walker.transform,false);walker.eye.localPosition=Vector3.up*.55f;

 Camera.main.nearClipPlane=.035f;spawn=walker.eye.localPosition;
 Soundscape();Menu();
 }
 bool valid;
 public void Menu(){valid=Valid();Set("menu");walker.eye.position=new Vector3(-1.55f,1.57f,-1.32f);walker.eye.LookAt(new Vector3(.64f,1.14f,-2.72f));}
 public void Set(string s){
 if(preview){preview.SetActive(false);Destroy(preview);}
 if(calendar)calendar.gameObject.SetActive(s!="inspect");
 state=s;elapsed=0;scroll=Vector2.zero;paused=false;
 Cursor.lockState=s=="walk"?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=s!="walk";
 }
 public void Begin(bool f){step=0;walker.transform.SetPositionAndRotation(Vector3.up*1.05f,Quaternion.identity);
 profile=new PlayerProfile{name=f?"Hạ Minh Nguyệt":"Hạ Minh Phong",scene=gameObject.scene.name,sensitivity=sens};
 profile.Save(path);woman=f;Set("stamp");Fx("stamp");
 }
 bool restoring;
 public void Continue(){
 if(!Valid()){Menu();return;}walker.transform.SetPositionAndRotation(Vector3.up*1.05f,Quaternion.identity);
 profile=PlayerProfile.Load(path);woman=profile.name.EndsWith("Nguyệt");sens=profile.sensitivity;restoring=true;Resume();restoring=false;
 }
 void SaveStep(){
 if(step>=7)return;
 profile.done.Add(order[step]);step++;
 foreach(var id in Evidence(step))profile.Add(id);
 profile.Save(path);Resume();
 }
 void Resume(){
 step=profile.done.Count;
 door.SetActive(step<2);parcel.SetActive(step==2);
 letters.SetActive(step==3);letterHit.SetActive(step==3);
 walker.eye.localPosition=spawn;walker.eye.localRotation=Quaternion.identity;
 if(step==0){Play("memory");return;}
 if(step==7){Set("title");return;}
 if(step==3||step==4){View(step==3?"Letter":"Cassette");return;}
 Set("walk");
 if(step==1&&!restoring)StartCoroutine(Knocks());
 if(step==6)Fx("ring");
 }
 System.Collections.IEnumerator Knocks(){
 for(int i=0;i<4&&step==1;i++){Fx("knock");yield return new WaitForSeconds(i==2?.95f:.29f);}
 }
 public void Play(string group){
 Set(group);index=0;lines=JsonUtility.FromJson<ScriptBook>(scriptBook.text).lines.Where(x=>x.group==group).ToArray();Fx(group);
 }
 public string Caption(){var l=lines[index];return woman&&!string.IsNullOrEmpty(l.female)?l.female:l.vi;}
 public void Advance(){
 if(++index<lines.Length){elapsed=0;return;}
 if(state=="memory")SaveStep();
 else if(state=="tape"){if(step==5){profile.done.Add("Tape");profile.Save(path);}Resume();}
 else if(state=="call"){profile.Verify("C01-E003");profile.choice="answered";SaveStep();}
 }
 public void View(string id){
 Set("inspect");reply=id;zoom=1;turn=180;Fx("paper");
 preview=Model(id,0,0,0,0,1,false);preview.transform.SetParent(walker.eye,false);
 }
 public void Act(string id){
 if(id=="Photo"||id=="Radio"||id=="Desk"){Set("note");reply=id;Fx("paper");return;}
 if(step>=7||id!=order[step])return;
 if(id=="Door"){Fx("door");SaveStep();}
 else if(id=="Parcel")View(id);
 else if(id=="Tape"){Fx("insert");Play("tape");}
 else if(id=="Phone")Play("call");
 }
 public void Accept(){
 if(reply=="Letter"){View("Victim");return;}
 SaveStep();
 }
 string focus;
 void Update(){
 if(!paused)elapsed+=Time.deltaTime;
 if(state=="inspect"&&step==2&&Input.GetKeyDown(KeyCode.Escape)){Set("walk");return;}
 if(state=="stamp"&&elapsed>1.1f)Resume();
 else if(state=="memory"||state=="call"||state=="tape"){
 if(Input.GetKeyDown(KeyCode.Space))paused=!paused;
 if(!paused&&(elapsed>=lines[index].seconds||Input.GetKeyDown(KeyCode.Return)))Advance();
 }else if(state=="walk"){
 walker.Tick(sens);focus=walker.Focus();
 if(walker.GetComponent<CharacterController>().velocity.magnitude>.4f&&Time.time>foot){Fx("foot");foot=Time.time+.45f;}
 if(Input.GetKeyDown(KeyCode.E))Act(focus);
 else if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.Escape))Set("journal");
 }else if(state=="inspect"){
 if(Input.GetMouseButton(0))turn+=Input.GetAxis("Mouse X")*4;
 zoom=Mathf.Clamp(zoom+Input.mouseScrollDelta.y*.09f,.7f,1.4f);
 preview.transform.localRotation=Quaternion.Euler(-12,turn,0);
 preview.transform.localScale=Vector3.one*zoom*(reply=="Parcel"?.43f:.65f);
 preview.transform.localPosition=new Vector3(-.18f,-.06f,.45f);
 }
 }
}
}
