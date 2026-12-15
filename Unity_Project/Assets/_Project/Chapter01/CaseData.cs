using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
namespace TLW {
[Serializable] public class PlayerProfile {
 public string name,scene,choice;
 public float sensitivity=2, fov=62;
 public bool positioned;
 public Vector3 position;
 public float yaw,pitch;
 public List<string> found=new(), verified=new(), done=new();
 public bool Add(string id){if(found.Contains(id))return false; found.Add(id); return true;}
 public bool Verify(string id){if(!found.Contains(id)||verified.Contains(id))return false; verified.Add(id);return true;}
 public void Save(string path){
 File.WriteAllText(path+".tmp",JsonUtility.ToJson(this));
 if(File.Exists(path))File.Replace(path+".tmp",path,null);else File.Move(path+".tmp",path);
 }
 public static PlayerProfile Load(string path)=>JsonUtility.FromJson<PlayerProfile>(File.ReadAllText(path));
}
[Serializable] public class Entry {
 public string id,title,body,female,requires,evidence;
 public string Text(PlayerProfile p)=>p.name=="Hạ Minh Nguyệt"&&!string.IsNullOrEmpty(female)?female:body;
 public bool Available(PlayerProfile p)=>string.IsNullOrEmpty(requires)||p.done.Contains(requires);
}
[Serializable] public class CaseData { public Entry[] entries; }
}
