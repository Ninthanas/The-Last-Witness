using UnityEngine;
namespace TLW {
public partial class Office {
 AudioSource fx;
 AudioClip ambience;
 AudioClip Wave(string id,float duration,float hz,float noise){
 var c=AudioClip.Create(id,(int)(22050*duration),1,22050,false);
 float[] a=new float[c.samples];float last=0;
 for(int i=0;i<a.Length;i++){
 float t=i/22050f;
 last=.78f*last+.22f*Random.Range(-1f,1f);
 a[i]=(last*noise+Mathf.Sin(t*hz*6.283f)*.18f)*(id=="rain"?1:Mathf.Exp(-4*t/duration));}
 c.SetData(a,0);return c;}
 void Soundscape(){
 fx=gameObject.AddComponent<AudioSource>();
 var rain=gameObject.AddComponent<AudioSource>();rain.loop=true;rain.volume=.14f;rain.clip=ambience=Wave("rain",4,52,1);rain.Play();
 foreach(var id in new[]{"ring","stamp","paper","knock","foot","door","tape","memory","call","insert"}) GetCue(id);}
 float next;
 void LateUpdate(){
 if(state=="walk"&&step==6&&Time.time>next){Fx("ring");next=Time.time+2;}
}
 System.Collections.Generic.Dictionary<string,AudioClip> cache=new();
 AudioClip GetCue(string id){
 if(!cache.ContainsKey(id))cache[id]=Wave(id,id=="ring"?1:.32f,id switch{"ring"=>880,"paper"=>0,"knock"=>122,"foot"=>66,"door"=>83,"stamp"=>95,"tape"=>34,_=>175},id=="paper"?1:.4f);
 return cache[id];}
 void Fx(string id){fx.PlayOneShot(GetCue(id));}
}
}
