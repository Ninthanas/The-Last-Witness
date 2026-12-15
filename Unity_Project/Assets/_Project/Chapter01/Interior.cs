using UnityEngine;
namespace TLW {
public partial class Office {
 GameObject Model(string id,float x,float y,float z,float angle=0,float scale=1,bool solid=true){
 var o=Instantiate(Resources.Load<GameObject>("OfficeKit/"+id));
 o.name=id;o.transform.position=new Vector3(x,y,z);o.transform.Rotate(0,angle,0,Space.World);
 o.transform.localScale*=scale;
 if(solid)o.GetComponentInChildren<MeshFilter>().gameObject.AddComponent<BoxCollider>().name=id;
 return o;
 }
 void LightAt(Vector3 pos,Color color,float power,float range){
 var l=new GameObject("Glow").AddComponent<Light>();l.transform.position=pos;l.color=color;l.intensity=power;l.range=range;l.type=LightType.Point;
 }
 TextMesh calendar;
 GameObject letters,letterHit;
 void Interior(){
 foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None))l.intensity=.12f;
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
 RenderSettings.ambientLight=new Color(.26f,.29f,.34f);
 LightAt(new Vector3(1.18f,1.4f,-2.27f),new Color(1,.65f,.32f),3,4);
 LightAt(new Vector3(-2,2,-1),new Color(.36f,.63f,1),2,6);
 LightAt(new Vector3(0,2.5f,1),new Color(1,.76f,.52f),1.6f,6);
 LightAt(new Vector3(0,2,4),new Color(.53f,.72f,1),2.4f,4);
 Box("Ceiling",0,3.55f,0,8,.1f,10,"414440");
 Box("Lintel",0,2.9f,3,1.6f,1.2f,.16f,"50594F");
 for(int i=0;i<32;i++)Box("Oak",i*.25f-3.875f,0,0,.246f,.02f,10,i%3==0?"49352A":"553F33");
 for(int i=-1;i<=1;i++){
 Box("Pane",i*1.05f,1.95f,-4.86f,1,2,.04f,"456987").GetComponent<Renderer>().material.SetColor("_EmissionColor",new Color(.012f,.038f,.072f));
 Box("Mullion",i*1.05f,1.95f,-4.8f,.04f,2,.08f,"211F1C");
 for(int j=0;j<4;j++)Box("Bar",i*1.05f,1+j*.63f,-4.8f,1.06f,.045f,.08f,"251E19");
 }
 for(int i=0;i<90;i++)Box("Rain",Random.Range(-1.5f,1.5f),Random.Range(1f,2.9f),-4.83f,.008f,Random.Range(.03f,.22f),.01f,"8AABC6");
 for(int i=0;i<4;i++)Model("Files",-3.42f,0,-3+i*.88f,-90);
 Model("Books",2.35f,0,-4.45f);Model("Books",-2.35f,0,-4.45f);
 Model("Chair",0,0,-3.77f);Model("Chair",2,0,-1.4f,40);
 Box("Side",3.3f,.45f,0,1,.9f,2,"432C20");
 Model("Radio",3.3f,.9f,.5f,90);Model("Writer",3.3f,.9f,-.46f,90);
 Model("Lamp",1.23f,.9f,-2.93f,0,1,false);
 Model("Tape",0,.9f,-2.48f,0,1.35f);
 Model("Phone",-.97f,.9f,-2.55f,0,1.25f);
 Model("Photo",.74f,.9f,-2.53f);
 for(int i=0;i<7;i++)Box("Desk",-.47f,.91f+i*.012f,-2.65f,.34f,.011f,.5f,"C4AC85").transform.Rotate(0,i*2,0);
 for(int i=-1;i<=1;i+=2){
 Box("Trim",2.4f*i,.16f,2.87f,3.2f,.32f,.12f,"32221A");
 Box("Frame",.85f*i,1.19f,2.87f,.1f,2.38f,.16f,"352418");}
 Box("Frame",0,2.36f,2.87f,1.8f,.12f,.16f,"352418");
 Box("Calendar",-1.72f,1.6f,2.87f,.55f,.76f,.04f,"CFBF96");
 Box("Calendar",-1.72f,1.94f,2.83f,.55f,.11f,.04f,"952E22");
 var date=calendar=new GameObject("November").AddComponent<TextMesh>();date.transform.position=new Vector3(-1.72f,1.6f,2.81f);date.anchor=TextAnchor.MiddleCenter;date.text="12";date.characterSize=.05f;date.fontSize=74;date.color=Color.black;
 for(int j=0;j<3;j++)Box("Fan",0,3.15f,0,2,.055f,.14f,"473325").transform.Rotate(0,60*j,0);
 Box("Stem",0,3.36f,0,.08f,.38f,.08f,"38251B");
 Box("Coat",3,.87f,2,.08f,1.74f,.08f,"302414");
 Box("Coat",3,1.6f,2,.58f,.05f,.06f,"302414");
 Box("Notebook",.52f,.932f,-2.27f,.33f,.05f,.21f,"652822");
 Box("Pen",.52f,.97f,-2.26f,.19f,.018f,.02f,"D6AA62");
 var clock=GameObject.CreatePrimitive(PrimitiveType.Cylinder);clock.transform.position=new Vector3(1.82f,2,2.85f);clock.transform.rotation=Quaternion.Euler(90,0,0);clock.transform.localScale=new Vector3(.54f,.04f,.54f);
 Box("Minute",1.82f,1.9f,2.79f,.018f,.22f,.02f,"141415");
 Box("Hour",1.76f,2.05f,2.79f,.15f,.022f,.02f,"141415").transform.Rotate(0,0,-34);
 door=Model("Door",-.8f,0,3,180);
 parcel=Model("Parcel",0,.01f,3.7f,180,1.5f);
 letters=new GameObject("Packets");
 for(int i=0;i<10;i++){
 var e=Model("Letter",0,.44f+i*.018f,3.7f,0,1,false);
 e.transform.Rotate(-90,0,0,Space.World);e.transform.SetParent(letters.transform,true);}
 letterHit=Box("Letter",0,.54f,3.7f,.66f,.24f,.52f,"FFFFFF");letterHit.GetComponent<Renderer>().enabled=false;
 }
}
}
