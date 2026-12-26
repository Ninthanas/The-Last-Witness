using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace TLW {
public partial class Office {
    string focus,prompt,reviewText;
    string inspectionHeader,inspectAction,inspectReturn;
    string frontText,backText;
    bool advancing;
    Camera examine;
    Transform stage;
    float turn,tilt,zoom;
    readonly Dictionary<string,GameObject> exhibits=new();
    GameObject current;
    bool inspectingBack=>stage && stage.forward.z>0;
    string inspectionText=>inspectingBack?backText:frontText;
    bool canReviewModel=>open!=null&&open.evidence!="";

    void RegisterTarget(GameObject obj,string id){
        if(id is "Door" or "Parcel" or "Tape" or "Phone" or "Photo" or "Radio" or "Desk" or "Notebook" or "Calendar" or "Writer")
            obj.AddComponent<OfficeTarget>().Bind(id);
    }

    string Prompt(string id){

        return id switch {
            "Door" when step==1=>"Mở cửa",
            "Parcel" when step==2&&parcelHit.enabled=>"Kiểm tra kiện hàng",
            "Tape" when step==5=>"Phát băng cassette",
            "Phone" when step==6=>"Nhấc điện thoại",
            "Tape"=>"Xem máy cassette", "Phone"=>"Xem điện thoại",
            "Photo"=>"Xem ảnh gia đình", "Radio"=>"Nghe đài",
            "Notebook" or "Desk"=>"Đọc tài liệu", "Calendar"=>"Xem lịch",
            "Writer"=>"Xem máy chữ", _=>null
        };
    }
    public bool ResumeItem(){
        if(state!="walk"||(step!=3&&step!=4))return false;
        View(order[step]);
        return true;
    }
    public void Act(string id){
        if(state!="walk"||Prompt(id)==null)return;
        if(id=="Radio"){reply=id;Set("note");Fx("paper");return;}
        if(id=="Door"){Fx("door");SaveStep();return;}
        if(id=="Tape"&&step==5){Fx("insert");Play("tape");return;}
        if(id=="Phone"&&step==6){Play("call");return;}
        View(id);
    }
    void Review(Entry e){
        open=e;
        reviewText=e.id=="Phone"?string.Join("\n",script["call"].Select(x=>woman&&!string.IsNullOrEmpty(x.female)?x.female:x.vi)):
            e.id=="Tape"&&step<6?"Đừng nghe nếu vẫn còn tin cha mình.":e.Text(profile);
        Set("review");
    }
    void ReviewModel()=>View(open.id=="Tape"?"Cassette":open.id=="Letter"?"Victim":open.id);
    void HidePreview(){
        if(examine)examine.enabled=false;
        if(current)current.SetActive(false);
    }
    public void ExitInspection(){
        if(state=="inspect")Set(inspectReturn);
    }
    public void Accept(){
        if(state!="inspect")return;
        if(!advancing){ExitInspection();return;}
        if(reply=="Letter"){View("Victim");return;}
        SaveStep();
    }

    void CreateStage(){
        stage=new GameObject("Evidence pivot").transform;
        stage.position=new Vector3(0,100,0);
        examine=new GameObject("Inspection camera").AddComponent<Camera>();
        examine.transform.position=stage.position-Vector3.forward*2;
        examine.orthographic=true;
        examine.nearClipPlane=.1f;examine.farClipPlane=4;
        examine.clearFlags=CameraClearFlags.SolidColor;
        examine.backgroundColor=new Color(.085f,.108f,.117f);
        examine.rect=new Rect(0,0,.5f,1);
        examine.depth=view.depth+1;
        LightAt(stage.position+new Vector3(-.8f,.8f,-1.3f),new Color(1,.86f,.71f),3,4);
        LightAt(stage.position+new Vector3(1,.2f,.6f),new Color(.59f,.75f,1),2,3);
    }

    public void View(string id){
        inspectReturn=state=="review"?"review":"walk";
        advancing=inspectReturn=="walk"&&((step==2&&id=="Parcel")||(step==3&&(id=="Letter"||id=="Victim"))||(step==4&&id=="Cassette"));
        Set("inspect");reply=id;Fx("paper");
        inspectAction=!advancing?"Trở lại":id=="Letter"?"Xem ảnh trong bì":id=="Parcel"?"Nhận kiện hàng":"Ghi nhận";
        (inspectionHeader,frontText,backText)=id switch{
            "Parcel"=>("Kiện gửi riêng","Phòng điều tra • Vĩnh An\nKhông ghi tên người gửi.","Biên giao đóng dấu 22 giờ 30. Dưới lớp giấy có mười phong bì và một cuộn băng."),
            "Letter"=>("Phong bì 01","Chỉ phong bì đầu tiên đã mở.\nCác bì 02 đến 10 còn nguyên niêm.","Một góc ảnh thò ra. Mép giấy còn vết hằn của kẹp sắt."),
            "Victim"=>("Ảnh trong bì",data.entries.First(e=>e.id=="Letter").body,"Nét bút chì ở mặt sau ghi ngày hôm nay, 12 tháng 11."),
            "Cassette"=>("Băng cassette","“Đừng nghe nếu vẫn còn tin cha mình.”","Không đề tên. Băng đã được tua về đầu."),
            "Tape"=>("Máy cassette","Phím phát đã mòn. Máy vẫn còn cắm điện.","Mặt sau có dòng chữ của phòng trực."),
            "Phone"=>("Điện thoại","Máy bàn của phòng trực. Đường dây vẫn yên lặng.","Dây xoắn đã ngả màu ở đoạn gần ống nghe."),
            "Photo"=>("Ảnh gia đình",data.entries.First(e=>e.id=="Photo").Text(profile),"“Còn Minh là sáng suốt.”"),
            "Calendar"=>("Lịch trực","Vĩnh An, ngày 12 tháng 11 năm 1998.","Ca đêm. Mưa chưa dứt."),
            "Writer"=>("Máy chữ","Trang giấy đang viết dở một bản bàn giao.","Mực trên ruy băng đã nhạt."),
            _=>("Sổ bàn giao","Đêm 12 tháng 11. Chưa có tin gì mới từ bến phà.","Người trực ca trước dặn để máy điện thoại thông suốt.")
        };
        if(!stage)CreateStage();
        var key=id=="Desk"?"Notebook":id=="Letter"?"LetterOpen":id;
        stage.rotation=Quaternion.identity;
        if(!exhibits.TryGetValue(key,out current)){
            current=key is "Calendar" or "Notebook" ? Stationery(key) : Model(key,0,100,0,0,1,false);
            current.transform.SetParent(stage,true);
            var bounds=current.GetComponentInChildren<Renderer>().bounds;
            current.transform.position+=stage.position-bounds.center;
            current.transform.localPosition/=bounds.size.magnitude;
            current.transform.localScale/=bounds.size.magnitude;
            exhibits.Add(key,current);
        }
        current.SetActive(true);
        turn=180;tilt=key=="Phone"?-32:-8;zoom=1;
        stage.rotation=Quaternion.Euler(tilt,turn,0);
        examine.enabled=true;FramePreview();
    }
    GameObject Stationery(string id){
        bool calendar=id=="Calendar";
        string red="7B3027",ivory="EAD8AE",gold="DFB35B";
        var book=new GameObject(id+" preview");
        book.transform.position=stage.position;
        void Layer(float x,float y,float z,float w,float h,float d,string color,string map=""){
            var part=GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.GetComponent<Collider>().enabled=false;
            part.transform.SetParent(book.transform,false);
            part.transform.localPosition=new Vector3(x,y,z);
            part.transform.localScale=new Vector3(w,h,d);
            part.GetComponent<Renderer>().sharedMaterial=Finish(color,map,.16f);
        }
        void Type(string label,float y,float z,float size,string color){
            var mesh=new GameObject("Imprint").AddComponent<TextMesh>();
            mesh.transform.SetParent(book.transform,false);
            mesh.transform.localPosition=new Vector3(0,y,z);
            mesh.transform.localRotation=Quaternion.Euler(0,180,0);
            mesh.anchor=TextAnchor.MiddleCenter;
            mesh.fontSize=96;mesh.characterSize=size/9.6f;
            mesh.text=label;mesh.color=Hex(color);
        }
        if(calendar){
            Layer(0,0,0,.55f,.76f,.04f,ivory,"Paint");
            Layer(0,.325f,0,.56f,.11f,.052f,red);
            Layer(0,-.207f,.021f,.41f,.006f,.001f,red);
            Type("11   /   1998",.325f,.028f,.058f,ivory);
            Type("12",.026f,.023f,.32f,"29201D");
            Type("12.11.1998",-.283f,.023f,.045f,red);
        }else{
            Layer(0,0,0,.33f,.21f,.04f,ivory,"Paint");
            foreach(int side in new[]{-1,1})Layer(0,0,side*.023f,.34f,.22f,.006f,red,"Cloth");
            Layer(.16f,0,0,.028f,.22f,.054f,"472B25","Cloth");
            Layer(0,.032f,.0265f,.204f,.064f,.001f,gold);
            Layer(0,.032f,.0275f,.199f,.059f,.001f,red);
            Type("VA    /    1998",.032f,.029f,.022f,gold);
            Layer(0,-.043f,.0265f,.156f,.002f,.001f,gold);
            Layer(-.108f,-.086f,0,.017f,.064f,.002f,"A58C45");
        }
        return book;
    }
    void FramePreview(){
        examine.orthographicSize=.57f/(Mathf.Min(1,examine.aspect)*zoom);
    }
    void InspectInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){ExitInspection();return;}
        if(Input.GetKeyDown(KeyCode.F))turn+=180;
        if(Input.GetMouseButton(0)&&Input.mousePosition.x<Screen.width*.5f){
            turn+=Input.GetAxisRaw("Mouse X")*4;
            tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*4,-87,87);
        }
        zoom=Mathf.Clamp(zoom+Input.mouseScrollDelta.y*.11f,.65f,2.2f);
        FramePreview();
        stage.rotation=Quaternion.Slerp(stage.rotation,Quaternion.Euler(tilt,turn,0),1-Mathf.Exp(-18*Time.unscaledDeltaTime));
    }
}
}
