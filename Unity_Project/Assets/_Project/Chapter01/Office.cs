using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace TLW {
[System.Serializable] public class Cue {public string id,group,speaker,vi,female,en,audio,eventId;public float seconds;}
[System.Serializable] public class ScriptBook {public Cue[] lines;}

public partial class Office:MonoBehaviour {
    public GameObject desk;
    public string saveName="tlw-office-v1.json";
    public TextAsset source,scriptBook;
    public PlayerProfile profile;
    public CaseData data;
    Walker walker;
    Camera view;
    GameObject parcel,door;
    Collider parcelHit;
    Quaternion shut,opened;
    Entry open;
    string reply,saveError;
    string path=>Path.Combine(Application.persistentDataPath,"slice-"+saveName);
    public string state {get; private set;}="menu";
    public int step,index;
    public Cue[] lines;
    Dictionary<string,Cue[]> script;
    public bool woman,paused;
    bool valid;
    float elapsed,foot,fov=60;
    int focusChangeFrame=-1;
    string[] order={"Memory","Door","Parcel","Letter","Cassette","Tape","Phone"};
    string[] goals={"","Kiểm tra cửa phòng.","Nhìn xuống và nhặt kiện hàng.","[I]  Mở lại phong bì 01.","[I]  Xem lại băng cassette.","Quay lại bàn • Bật máy cassette.","Nhấc điện thoại.",""};
    string[] Evidence(int s)=>new[]{"C01-E001","C01-E003","C01-E002","C01-E004"}.Take(s>=7?4:s>=5?3:s>=4?2:s>=3?1:0).ToArray();

    PlayerProfile ReadSave(){
        try{
            if(!File.Exists(path))return null;
            string json=File.ReadAllText(path);
            var p=JsonUtility.FromJson<PlayerProfile>(json);
            if(!json.Contains("\"done\"")||p.scene!=gameObject.scene.name||
                (p.name!="Hạ Minh Phong"&&p.name!="Hạ Minh Nguyệt")||p.done.Count>7||
                !p.done.SequenceEqual(order.Take(p.done.Count))||!(p.sensitivity>=.4f&&p.sensitivity<=6)||
                !p.found.SequenceEqual(Evidence(p.done.Count))||p.verified==null||p.verified.Any(x=>!p.found.Contains(x)))return null;
            if(!(p.fov>=50&&p.fov<=85))p.fov=60;
            return p;
        }catch(System.Exception){return null;}
    }
    public bool Valid()=>ReadSave()!=null;

    void Start(){
        data=JsonUtility.FromJson<CaseData>(source.text);
        script=JsonUtility.FromJson<ScriptBook>(scriptBook.text).lines.GroupBy(c=>c.group).ToDictionary(g=>g.Key,g=>g.ToArray());
        sens=PlayerPrefs.GetFloat("TLW.look",2);fov=PlayerPrefs.GetFloat("TLW.fov",60);
        if(!(sens>=.4f&&sens<=6))sens=2;
        if(!(fov>=50&&fov<=85))fov=60;
 Box("Floor",0,-.1f,0,8,.2f,10,"685142");
 foreach(int i in new[]{-1,1}){
 Box("Wall",4*i,1.8f,0,.2f,3.6f,10,"56605A");
 Box("Wall",0,1.8f,5*i,8,3.6f,.2f,"56605A");}

 foreach(int i in new[]{-1,1})Box("Wall",2.4f*i,1.8f,3,3.2f,3.6f,.15f,"52605C");

        Interior();
        parcelHit=parcel.GetComponentInChildren<Collider>();
        shut=door.transform.rotation;opened=Quaternion.AngleAxis(-90,Vector3.up)*shut;
        walker=new GameObject("Investigator").AddComponent<Walker>();
        view=Camera.main;
        walker.eye=view.transform;
        walker.eye.SetParent(walker.transform,false);
        walker.eye.localPosition=Vector3.up*.55f;
        walker.Place(Vector3.up*1.076f,0,0);
        view.nearClipPlane=.035f;
        Soundscape();
        Menu();
    }

    void OnDestroy(){
        ReleaseUI();ReleaseSurfaces();
        foreach(var clip in cache.Values)Destroy(clip);
        if(ambience)Destroy(ambience);
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }

    public void Set(string s){
        if(state=="inspect")HidePreview();
        state=s;elapsed=0;paused=false;prompt=null;focus=null;
        bool walking=s=="walk";
        walker.Control(walking);
        Cursor.lockState=walking?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!walking;
    }
    void OnApplicationFocus(bool active){
        focusChangeFrame=Time.frameCount;
        if(!walker)return;
        if(!active&&state=="walk"){Set("journal");return;}
        if(!active&&IsFilm)paused=true;
    }
    bool IsFilm=>state=="memory"||state=="call"||state=="tape";
    public void Menu(){
        valid=Valid();Set("menu");
        walker.eye.position=new Vector3(-1.55f,1.57f,-1.32f);
        walker.eye.LookAt(new Vector3(.64f,1.14f,-2.72f));
        view.fieldOfView=57;
    }
    void RestorePose(){
        walker.eye.localPosition=Vector3.up*.55f;
        var p=profile.position;
        bool safe=profile.positioned&&Mathf.Abs(p.x)<3.65f&&Mathf.Abs(p.z)<4.6f&&
            Mathf.Abs(p.y-1.05f)<.1f&&Mathf.Abs(profile.pitch)<=82&&Mathf.Abs(profile.yaw)<=360;
        walker.Place(safe?new Vector3(p.x,1.076f,p.z):Vector3.up*1.076f,safe?profile.yaw:0,safe?profile.pitch:0);
        view.fieldOfView=fov;
    }
    void Persist(){
        profile.positioned=true;
        profile.position=walker.transform.position;
        profile.yaw=walker.transform.eulerAngles.y;
        profile.pitch=walker.Pitch;
        profile.sensitivity=sens;profile.fov=fov;
        try{profile.Save(path);saveError=null;}
        catch(System.Exception ex){saveError="Không thể lưu hồ sơ. Kiểm tra ổ đĩa và thử lại.";Debug.LogWarning(ex.GetType().Name);}
    }
    void SaveSettings(){
        // Journal progress still saves below. Flush preferences only after a change.
        if(PlayerPrefs.GetFloat("TLW.look",2)!=sens||PlayerPrefs.GetFloat("TLW.fov",60)!=fov){
            PlayerPrefs.SetFloat("TLW.look",sens);PlayerPrefs.SetFloat("TLW.fov",fov);
            PlayerPrefs.Save();
        }
        view.fieldOfView=fov;
        if(state=="journal")Persist();
        else if(state=="settings"&&valid){
            var p=ReadSave();
            if(p!=null){p.sensitivity=sens;p.fov=fov;
                try{p.Save(path);}catch(IOException){saveError="Chưa lưu được cài đặt.";}}
        }
    }
    void CloseJournal(){SaveSettings();Set(step==7?"title":"walk");}
    public void Begin(bool f){
        step=0;woman=f;
        profile=new PlayerProfile{name=f?"Hạ Minh Nguyệt":"Hạ Minh Phong",scene=gameObject.scene.name};
        RestorePose();Persist();Set("stamp");Fx("stamp");
    }
    public void Continue(){
        var loaded=ReadSave();
        if(loaded==null){Menu();return;}
        Set("loading");profile=loaded;
        woman=profile.name=="Hạ Minh Nguyệt";sens=profile.sensitivity;fov=profile.fov;
        RestorePose();Resume(true);
    }
    void SaveStep(){
        if(step>=7)return;
        profile.done.Add(order[step]);step++;
        foreach(var id in Evidence(step))profile.Add(id);
        Persist();Resume(false);
    }
    void Resume(bool restoring=false){
        step=profile.done.Count;
        if(step<2||restoring)door.transform.rotation=step<2?shut:opened;
        door.GetComponentInChildren<Collider>().enabled=step<2;
        parcel.SetActive(step==2);
        parcelHit.enabled=step==2&&door.transform.rotation==opened;
        if(step==0){Play("memory");return;}
        if(step==7){Set("title");return;}
        if(step==3||step==4){View(step==3?"Letter":"Cassette");return;}
        Set("walk");
        if(step==1&&!restoring)StartCoroutine(Knocks());
        if(step==6){Fx("ring");next=Time.time+2;}
    }
    System.Collections.IEnumerator Knocks(){
        for(int i=0;i<4&&step==1;i++){Fx("knock");yield return new WaitForSeconds(i==2?.95f:.29f);}
    }
    bool replay;
    public void Play(string group){
        replay=group=="tape"&&step>=6;
        Set(group);index=0;lines=script[group];Fx(group);
    }
    public string Caption(){var l=lines[index];return woman&&!string.IsNullOrEmpty(l.female)?l.female:l.vi;}
    public void Advance(){
        if(!IsFilm)return;
        if(index+1<lines.Length){index++;elapsed=0;return;}
        if(replay){Set("journal");return;}
        if(state=="call"){profile.Verify("C01-E003");profile.choice="answered";}
        SaveStep();
    }
    void Update(){
        // Alt+Tab must not also close the journal opened by the focus callback.
        if(!Application.isFocused||Time.frameCount==focusChangeFrame){
            if(!Application.isFocused&&state=="walk")Set("journal");
            return;
        }
        if(state=="walk"&&step>=2&&door.transform.rotation!=opened){
            door.transform.rotation=Quaternion.RotateTowards(door.transform.rotation,opened,Time.deltaTime*170);
            if(step==2&&door.transform.rotation==opened)parcelHit.enabled=true;
        }
        if(!paused)elapsed+=Time.deltaTime;
        if(state=="stamp"&&elapsed>1.1f)Resume();
        else if(IsFilm){
            if(Input.GetKeyDown(KeyCode.Space))paused=!paused;
            if(!paused&&(elapsed>=lines[index].seconds||Input.GetKeyDown(KeyCode.Return)))Advance();
        }else if(state=="walk"){
            if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.Escape)||Cursor.lockState!=CursorLockMode.Locked){Set("journal");return;}
            if(Input.GetKeyDown(KeyCode.I)&&ResumeItem())return;
            walker.Tick(sens);
            focus=walker.Focus();
            prompt=Prompt(focus);
            if(walker.Moving&&Time.time>foot){Fx("foot");foot=Time.time+.45f;}
            if(prompt!=null&&Input.GetKeyDown(KeyCode.E))Act(focus);
        }else if(state=="inspect")InspectInput();
        else if(Input.GetKeyDown(KeyCode.Escape)||(state=="journal"&&Input.GetKeyDown(KeyCode.Tab))){
            if(state=="journal")CloseJournal();
            else if(state=="review")Set("journal");
            else if(state=="note")Set("walk");
            else if(state=="select"||state=="settings")Menu();
        }
    }
}
}
