using UnityEngine;
namespace TLW {
public partial class Office {
 GameObject Model(string id,float x,float y,float z,float angle=0,float scale=1,bool solid=true){
    var o=Instantiate(Resources.Load<GameObject>("Recovery/"+id));
    o.name=id;
    o.transform.position=new Vector3(x,y,z);
    o.transform.Rotate(0,angle,0,Space.World);
    o.transform.localScale*=scale;
    Dress(o);
    if(solid){
        var mesh=o.GetComponentInChildren<MeshFilter>();
        var box=mesh.gameObject.AddComponent<BoxCollider>();
        box.center=mesh.sharedMesh.bounds.center;
        box.size=mesh.sharedMesh.bounds.size;
        RegisterTarget(o,id);
    }
    return o;
 }
 void LightAt(Vector3 pos,Color color,float power,float range){
    var l=new GameObject("Glow").AddComponent<Light>();
    l.transform.position=pos;l.color=color;l.intensity=power;l.range=range;
    l.type=LightType.Point;l.shadows=LightShadows.None;
 }
 void Interior(){
 foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None)){l.intensity=.1f;l.shadows=LightShadows.None;}
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
 RenderSettings.ambientSkyColor=Hex("697583");
 RenderSettings.ambientEquatorColor=Hex("494D53");
 RenderSettings.ambientGroundColor=Hex("35302B");
 LightAt(new Vector3(1.09f,1.42f,-2.62f),new Color(1,.68f,.36f),3.2f,3.5f);
 LightAt(new Vector3(-1.25f,2.45f,-3.75f),new Color(.42f,.68f,1),2.5f,5.5f);
 LightAt(new Vector3(0,2.65f,.9f),new Color(1,.79f,.59f),1.8f,6.5f);
 LightAt(new Vector3(0,2.35f,4),new Color(.53f,.72f,1),2.4f,4);
 Box("Ceiling",0,3.55f,0,8,.1f,10,"414440");
 Box("Lintel",0,2.9f,3,1.6f,1.2f,.16f,"50594F");
 Box("Pane",0,2.01f,-4.86f,3.6f,2,.04f,"456987");
 for(int i=-2;i<=2;i++)
    Box("Bar",i*.9f,2.01f,-4.81f,.06f,2.03f,.1f,"49362B");
 for(int j=0;j<4;j++)Box("Bar",0,1+j*.67f,-4.8f,3.7f,.05f,.1f,"4F372C");
 Box("Trim",0,1,-4.7f,3.86f,.08f,.32f,"74452B");
 foreach(int side in new[]{-1,1}){
    Box("Panel",side*3.88f,.53f,0,.04f,1.06f,9.8f,"436359");
    Box("Trim",side*3.84f,1.06f,0,.11f,.06f,9.8f,"613D2B");
    Box("Panel",0,.49f,side*4.88f,7.8f,.98f,.03f,"436359");
    Box("Panel",2.4f*side,.53f,2.9f,3.1f,1.06f,.05f,"436359");
    Box("Trim",2.4f*side,1.06f,2.86f,3.1f,.07f,.09f,"6C452F");
    Box("Trim",side*3.82f,.09f,0,.13f,.18f,9.8f,"553324");
    Box("Trim",side*3.82f,3.42f,0,.13f,.16f,9.8f,"553324");
 }
 Model("Desk",0,0,-2.7f);
 Contact(0,.004f,-2.7f,5.6f,3.1f);
 for(int i=0;i<4;i++){Model("Files",-3.42f,0,-3+i*.88f,90);Contact(-3.42f,.005f,-3+i*.88f,1.6f,1.65f);}
 Model("Books",2.46f,0,-4.45f);Model("Books",-2.46f,0,-4.45f);
 Model("Chair",0,0,-3.77f,180);Model("Chair",2,0,-1.4f,40);
 Contact(2,.006f,-1.4f,1.5f,1.6f);
 Box("Side",3.3f,.45f,0,1,.9f,2,"73492F");
 Model("Radio",3.3f,.9f,.5f,-90);Model("Writer",3.3f,.9f,-.46f,-90);
 Model("Lamp",1.23f,.902f,-2.93f,0,1,false);
 Model("Tape",0,.902f,-2.5f,0,1.24f);
 Model("Phone",-.97f,.902f,-2.55f,0,1.17f);
 Model("Photo",.71f,.902f,-2.53f);
 foreach(float x in new[]{1.23f,.71f,0,-.97f})Contact(x,.908f,x>1?-2.93f:-2.53f,.92f,.61f);
 for(int i=0;i<5;i++)Box("Paper",-.48f,.909f+i*.008f,-2.66f,.32f,.007f,.44f,i==4?"D2B886":"E2CAA7").transform.Rotate(0,i*3,0);
 for(int i=0;i<7;i++)Box("Line",-.48f,.947f,-2.8f+i*.031f,.205f-.02f*(i%3),.002f,.004f,"7F705C").transform.Rotate(0,12,0);
 for(int i=-1;i<=1;i+=2){
 Box("Trim",2.4f*i,.16f,2.87f,3.2f,.32f,.12f,"32221A");
 Box("Frame",.85f*i,1.19f,2.87f,.1f,2.38f,.16f,"352418");}
 Box("Frame",0,2.36f,2.87f,1.8f,.12f,.16f,"352418");
 Box("Calendar",-1.72f,1.6f,2.87f,.55f,.76f,.04f,"CFBF96");
 Box("Lip",-1.72f,1.94f,2.83f,.55f,.11f,.04f,"952E22");
 var date=new GameObject("November").AddComponent<TextMesh>();date.transform.position=new Vector3(-1.72f,1.6f,2.81f);date.anchor=TextAnchor.MiddleCenter;date.text="12";date.characterSize=.05f;date.fontSize=74;date.color=Color.black;
 for(int j=0;j<3;j++)Box("Fan",0,3.15f,0,2,.055f,.14f,"473325").transform.Rotate(0,60*j,0);
 Box("Stem",0,3.36f,0,.08f,.38f,.08f,"38251B");
 Box("Coat",3,.87f,2,.08f,1.74f,.08f,"302414");
 Box("Coat",3,1.6f,2,.58f,.05f,.06f,"302414");
 Box("Notebook",.52f,.932f,-2.27f,.33f,.05f,.21f,"652822");
 Box("Pen",.52f,.97f,-2.26f,.19f,.018f,.02f,"D6AA62");
 var clock=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
 clock.GetComponent<Collider>().enabled=false;
 clock.GetComponent<Renderer>().sharedMaterial=Finish("E6D5AE","Paint",.14f);
 for(int i=0;i<12;i++){
    float a=i*Mathf.PI/6;
    Box("Tick",1.82f+.225f*Mathf.Sin(a),2+.225f*Mathf.Cos(a),2.795f,.01f,.034f,.008f,"372F24").transform.Rotate(0,0,-30*i);
 }
 clock.transform.position=new Vector3(1.82f,2,2.85f);clock.transform.rotation=Quaternion.Euler(90,0,0);clock.transform.localScale=new Vector3(.54f,.04f,.54f);
 Box("Minute",1.82f,1.9f,2.79f,.018f,.22f,.02f,"141415");
 Box("Hour",1.76f,2.05f,2.79f,.15f,.022f,.02f,"141415").transform.Rotate(0,0,-34);
 door=Model("Door",-.8f,0,3,180);
 parcel=Model("Parcel",0,.01f,3.7f,180,1.24f);

 }
}
}
