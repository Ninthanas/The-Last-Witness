using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TLW {
public partial class Office {
    readonly Dictionary<string,Material> palette=new();
    Material contactMat;
    static Color Hex(string code){
        ColorUtility.TryParseHtmlString("#"+code,out var c);
        return c;
    }
    Material Finish(string color,string map="",float gloss=.24f,float metal=0,float u=1,float v=1){
        string key=color+map+gloss+":"+metal+":"+u+":"+v;
        if(palette.TryGetValue(key,out var found))return found;
        // The player strips Standard shader variants that only exist in runtime code.
        string template=map=="RainGlass"?"Rain":color=="FFDC91"?"Bulb":map!=""?"Relief":null;
        var m=template==null ? new Material(Shader.Find("Standard")) :
            new Material(Resources.Load<Material>("Surfaces/"+template));
        m.name=key;m.color=Hex(color);m.enableInstancing=true;
        m.SetFloat("_Metallic",metal);
        m.SetFloat("_Glossiness",gloss);
        if(map!=""){
            m.mainTexture=Resources.Load<Texture2D>("Surfaces/"+map);
            m.mainTextureScale=new Vector2(u,v);
            m.SetTexture("_BumpMap",Resources.Load<Texture2D>("Surfaces/"+map+"_N"));
            m.EnableKeyword("_NORMALMAP");
            m.SetFloat("_BumpScale",map=="Paint"?.38f:.65f);
        }
        if(map=="RainGlass"||color=="FFDC91"){
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",map=="RainGlass"?new Color(.66f,.85f,1f):new Color(.95f,.67f,.31f));
            if(map=="RainGlass")m.SetTexture("_EmissionMap",m.mainTexture);
        }
        palette.Add(key,m);
        return m;
    }

    Material Slot(string name){
        string slot=name.Split('.')[0].Replace("VA_","");
        return slot switch{
            "wood"=>Finish("B2744C","Wood",.38f),
            "trim"=>Finish("76432B","Wood",.37f),
            "leather"=>Finish("73402C","Cloth",.36f),
            "fabric"=>Finish("667975","Cloth"),
            "gold"=>Finish("D79F55","",.58f,.55f),
            "silver"=>Finish("ABB3AA","",.6f,.65f),
            "steel"=>Finish("546668","Paint",.4f,.18f),
            "green"=>Finish("246353","",.49f,.15f),
            "ink"=>Finish("252323","",.38f),
            "black"=>Finish("171B1D","",.47f),
            "paper"=>Finish("FFE7B4","Paint",.13f),
            "kraft"=>Finish("DAA969","Paint",.15f),
            "red"=>Finish("9D3728","",.29f),
            "glass"=>Finish("536D74","",.78f,.32f),
            "emissive"=>Finish("FFDC91"),
            _=>Finish("E5DBBB")
        };
    }

    void Dress(GameObject obj){
        foreach(var r in obj.GetComponentsInChildren<MeshRenderer>()){
            var mats=r.sharedMaterials;
            for(int i=0;i<mats.Length;i++)mats[i]=Slot(mats[i].name);
            r.sharedMaterials=mats;
            r.shadowCastingMode=ShadowCastingMode.Off;
        }
    }
    void ReleaseSurfaces(){
        foreach(var m in palette.Values)Destroy(m);
        if(contactMat)Destroy(contactMat);
    }

    // Soft contact at fixed furniture positions without a second realtime shadow map.
    void Contact(float x,float y,float z,float width,float depth){
        if(!contactMat)contactMat=new Material(Resources.Load<Shader>("Surfaces/VA98Contact"));
        var q=GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name="Contact";q.GetComponent<Collider>().enabled=false;
        q.transform.position=new Vector3(x,y,z);
        q.transform.eulerAngles=new Vector3(90,0,0);
        q.transform.localScale=new Vector3(width,depth,1);
        q.GetComponent<Renderer>().sharedMaterial=contactMat;
    }

    GameObject Box(string id,float x,float y,float z,float w,float h,float d,string hex){
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name=id;o.transform.position=new Vector3(x,y,z);o.transform.localScale=new Vector3(w,h,d);
        var renderer=o.GetComponent<Renderer>();
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.sharedMaterial=id switch {
            "Floor"=>Finish("936549","Floor",.35f,0,3,4),
            "Pane"=>Finish("FFFFFF","RainGlass",.59f),
            "Wall" or "Ceiling" or "Lintel"=>Finish("8C9180","Paint",.15f,0,3,2),
            "Panel"=>Finish("45655E","Paint",.22f,0,3,1),
            "Side" or "Trim" or "Bar" or "Frame"=>Finish(hex,"Wood",.31f),
            "Paper" or "Calendar"=>Finish(hex,"Paint",.13f),
            _=>Finish(hex)
        };
        o.GetComponent<Collider>().enabled=id is "Floor" or "Wall" or "Ceiling" or "Lintel" or "Side" or "Calendar" or "Notebook";
        if(id is "Calendar" or "Notebook")RegisterTarget(o,id);
        return o;
    }
}
}
