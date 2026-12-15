# Các phép thử Office_Dev qua Unity MCP

Mở Assets/_Project/Chapter01/Office_Dev.unity ở Play Mode, game có tiêu điểm. Dùng execute_code cho từng khối riêng sau khi Office.Start chạy. Không lưu scene. Mỗi lượt tạo tên bản lưu QA riêng. Xem log sau khi đường đi hoàn thành trước khi gọi khối tiếp theo. Dừng Play sau phép thử. Các khối tác động trực tiếp đến trạng thái phiên chạy và không thay thế thao tác tay.

## Đi liên tục từ cửa đến điện thoại, đổi biến female sang true cho Nguyệt

```csharp
var o=GameObject.Find("Office Prototype").GetComponent<TLW.Office>();var w=Camera.main.GetComponentInParent<TLW.Walker>();o.enabled=true;
o.saveName="qa-route-"+System.Guid.NewGuid()+".json";
bool female=false;
o.Menu();o.Set("select");o.Begin(female);o.Continue();while(o.state=="memory")o.Advance();
int t=0,i=0,settle=0;float meters=0;string log="";
var names=new[]{"Door","Parcel","Tape","Phone"};
UnityEngine.Camera.CameraCallback cb=null;
cb=delegate(Camera cam){
 if(cam!=w.eye.GetComponent<Camera>())return;
 string error="";
 try{
 if(++t>1700)error="timeout "+o.state+" at "+w.transform.position+" "+w.Focus();
 else if(o.state=="inspect")o.Accept();
 else if(o.state=="tape"||o.state=="call")o.Advance();
 else if(o.state=="title"){
   if(o.profile.found.Count!=4||o.woman!=female||!o.Valid())error="invalid final";
   else{Debug.Log("VA98 ROUTE "+o.profile.name+" PASS "+log+" distance="+meters+" frames="+t);Camera.onPreCull-=cb;return;}
 }
 else if(o.state=="walk"&&i<4){
   var target=GameObject.Find(names[i]);
   var dir=Quaternion.LookRotation(target.GetComponentInChildren<Renderer>().bounds.center-w.eye.position).eulerAngles;
   float turn=Mathf.DeltaAngle(w.transform.eulerAngles.y,dir.y);
   float look=Mathf.DeltaAngle(w.Pitch,dir.x);
   float z=w.transform.position.z;
   bool advance=i==0?z<1.4f:i==1?z<2.28f:i==2?z> -1.10f:false;
   bool aimed=Mathf.Abs(turn)<1&&Mathf.Abs(look)<1;
   var p=w.transform.position;
   w.Drive(aimed&&advance?Vector2.up:Vector2.zero,new Vector2(Mathf.Clamp(turn,-3,3),-Mathf.Clamp(look,-3,3)),1f/60);
   meters+=Vector3.Distance(p,w.transform.position);
   if(!aimed||advance){settle=0;return;}
   if(++settle<5)return;
   var hit=w.Focus();
   if(hit!=names[i])error="expected "+names[i]+" got "+hit+" at "+w.transform.position;
   else{log+=hit+" ";o.Act(hit);settle=0;i++;}
 }
 }catch(System.Exception e){error=e.Message;}
 if(error!=""){Camera.onPreCull-=cb;Debug.Log("VA98 ROUTE FAIL "+error);}
};
Camera.onPreCull+=cb;
return "running";
```

## Kiểm tra lưu, nạp, tầm ngắm và hai nhân vật

```csharp
var o=GameObject.Find("Office Prototype").GetComponent<TLW.Office>();var w=Camera.main.GetComponentInParent<TLW.Walker>();if(!Application.isPlaying||!o)return "requires Office_Dev in Play mode";o.enabled=true;
o.saveName="qa031-"+System.Guid.NewGuid()+".json";
if(o.Valid())return "missing file";
System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath,"slice-"+o.saveName),"{}");
if(o.Valid())return "invalid accepted";
string log="";
foreach(bool f in new[]{false,true}){
 o.Menu();o.Set("select");o.Begin(f);o.Continue();log+=o.Caption().Substring(0,7);
 while(o.state=="memory")o.Advance();
 if(w.Focus()!=null)return "range";
 o.Act("Phone");if(o.step!=1||o.state!="inspect")return "skip";
 o.ExitInspection();
 foreach(string id in new[]{"Door","Parcel","Tape","Phone"}){
  o.Continue();var g=GameObject.Find(id);
  var pos=new Vector3(0,1.076f,id=="Door"?1:id=="Parcel"?2.28f:-1);
  var dir=Quaternion.LookRotation(g.GetComponentInChildren<Renderer>().bounds.center-(pos+Vector3.up*.55f)).eulerAngles;
  w.Place(pos,dir.y,Mathf.DeltaAngle(0,dir.x));Physics.SyncTransforms();
  if(w.Focus()!=id)return "focus "+id+" got "+w.Focus();
  var start=w.eye.rotation;
  o.Act(w.Focus());
  if(id=="Parcel"){
    o.ExitInspection();o.Act("Parcel");o.Accept();o.Continue();
    o.ExitInspection();o.Act("");o.Accept();o.Accept();o.Continue();o.ExitInspection();o.Act("");o.Accept();
  }
  if(id=="Phone")log+=o.Caption().Substring(0,10);
  int count=0;while((o.state=="tape"||o.state=="call")&&count++<40)o.Advance();
  if(!o.Valid())return "invalid "+id;
  o.Continue();
  if(Quaternion.Angle(start,w.eye.rotation)>.1f||Vector3.Distance(pos,w.transform.position)>.001f)return "snap "+id+" "+Quaternion.Angle(start,w.eye.rotation);
  log+=" "+id;
 }
 o.Continue();if(o.state!="title"||o.profile.found.Count!=4||o.profile.Add("C01-E001")||o.woman!=f)return "load fail";
 log+=" OK ";
}
return log+" controllers="+UnityEngine.Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None).Length;
```

## Các vật tùy chọn, xem sớm máy băng và điện thoại

```csharp
var o=GameObject.Find("Office Prototype").GetComponent<TLW.Office>();var w=Camera.main.GetComponentInParent<TLW.Walker>();o.enabled=true;o.saveName="qa-extra-"+System.Guid.NewGuid()+".json";o.Begin(true);o.Continue();while(o.state=="memory")o.Advance();
string log="";
foreach(var id in new[]{"Photo","Tape","Phone","Desk","Calendar","Writer","Notebook","Radio"}){
 var g=GameObject.Find(id);if(!g)return "missing "+id;
 var p=id=="Calendar"?new Vector3(-1.72f,1.076f,1.5f):id=="Writer"||id=="Radio"?new Vector3(1.9f,1.076f,g.transform.position.z):new Vector3(g.transform.position.x,1.076f,-1.3f);
 var d=Quaternion.LookRotation(g.GetComponentInChildren<Renderer>().bounds.center-(p+Vector3.up*.55f)).eulerAngles;
 w.Place(p,d.y,Mathf.DeltaAngle(0,d.x));Physics.SyncTransforms();
 var f=w.Focus();log+=id+"="+f+" ";
 if(f!=id)continue;
 o.Act(f);var angle=w.eye.rotation;var pos=w.transform.position;
 if(id=="Radio"){if(o.state!="note")return "radio";o.Set("walk");continue;}
 if(o.state!="inspect")return "inspect "+id;
 w.Drive(Vector2.up,Vector2.one,.016f);
 if(w.transform.position!=pos||w.eye.rotation!=angle)return "movement "+id;
 o.ExitInspection();w.Drive(Vector2.up,Vector2.zero,.016f);
 if(w.transform.position!=pos||o.state!="walk")return "stale "+id;
}
return log;
```

## Đi đều, nhả phím, chuyển trạng thái

```csharp
var o=GameObject.Find("Office Prototype").GetComponent<TLW.Office>();var w=Camera.main.GetComponentInParent<TLW.Walker>();o.saveName="qa-drive-"+System.Guid.NewGuid()+".json";o.Begin(false);o.Continue();while(o.state=="memory")o.Advance();var sb=new System.Text.StringBuilder();
o.Set("walk");
w.Place(new Vector3(0,1.076f,0),0,0);
w.Drive(Vector2.up,Vector2.zero,.03f);
if(w.transform.position.z!=0)return "stale";
foreach(int rate in new int[]{30,60,120}){
 w.Place(new Vector3(0,1.076f,0),0,0);
 w.Drive(Vector2.zero,Vector2.zero,.01f);
 for(int i=0;i<rate/2;i++)w.Drive(Vector2.up,Vector2.zero,1f/rate);
 Vector3 end=w.transform.position;
 for(int i=0;i<rate;i++)w.Drive(Vector2.zero,Vector2.zero,1f/rate);
 sb.Append(rate+"Hz:"+end.ToString("F4")+" after:"+w.transform.position.ToString("F4")+" ");
 if(Mathf.Abs(end.z-1.175f)>.001f||w.transform.position!=end)return "speed fail "+sb;
}
foreach(string state in new[]{"journal","inspect","memory","tape","call","title"}){
 o.Set(state);var pos=w.transform.position;
 w.Drive(Vector2.up,Vector2.one,1f/60);
 if(pos!=w.transform.position)return "state fail "+state;
}
o.Set("walk");w.Place(new Vector3(0,1.076f,0),0,0);
return sb.ToString();
```

## Tường và trigger, chạy sau bài đi đều

```csharp
var o=GameObject.Find("Office Prototype").GetComponent<TLW.Office>();var w=Camera.main.GetComponentInParent<TLW.Walker>();o.Set("walk");w.Place(new Vector3(0,1.076f,1),0,0);Physics.SyncTransforms();
var before=w.Focus();
var box=GameObject.CreatePrimitive(PrimitiveType.Cube);box.transform.position=new Vector3(0,1.626f,2);
Physics.SyncTransforms();var solid=w.Focus();
box.GetComponent<BoxCollider>().isTrigger=true;
Physics.SyncTransforms();var trigger=w.Focus();
box.SetActive(false);UnityEngine.Object.Destroy(box);
w.Place(new Vector3(0,1.076f,1),45,0);w.Drive(Vector2.zero,Vector2.zero,.02f);
for(int i=0;i<240;i++)w.Drive(Vector2.up,Vector2.zero,1f/60);
return "before "+before+" blocked:"+(solid??"none")+" trigger:"+trigger+" wall:"+w.transform.position+" colliders:"+UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length;
```

## Xoay camera, đặt góc và độ phóng đại để kiểm tra hiển thị, chạy sau bài tường

```csharp
var o=GameObject.Find("Office Prototype").GetComponent<TLW.Office>();var w=Camera.main.GetComponentInParent<TLW.Walker>();var p=w.transform.position;var r=w.eye.rotation;
w.Drive(Vector2.zero,new Vector2(12,7),.016f);
var angle=Quaternion.Angle(r,w.eye.rotation);
if(p!=w.transform.position||angle<1)return "look fail";
o.View("Letter");var f=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
o.GetType().GetField("turn",f).SetValue(o,360f);
o.GetType().GetField("zoom",f).SetValue(o,1.35f);
return "mouse delta "+angle+" without translation";
```
