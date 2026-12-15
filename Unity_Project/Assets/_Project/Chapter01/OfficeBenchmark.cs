#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using UnityEngine;
using Unity.Profiling;
using System;
using System.IO;
using System.Collections;
using System.Text;

namespace TLW {
public partial class Office {
    // Only enabled by the explicit local QA flag in a development player.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BenchmarkIfRequested(){
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-tlwOfficeProfile")<0)return;
        var office=UnityEngine.Object.FindFirstObjectByType<Office>();
        if(office)office.StartCoroutine(office.Benchmark());
    }
    IEnumerator Benchmark(){
        Application.runInBackground=true;
        yield return null;
        saveName="benchmark-"+Guid.NewGuid()+".json";
        Begin(false);
        Continue();
        while(state=="memory")Advance();
        var folder=Path.GetDirectoryName(Application.dataPath);
        // Hidden windows can skip presentation entirely. Render and read a pixel to
        // measure a completed camera pass even when the desktop is not being drawn.
        var target=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32);
        var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
        view.enabled=false;
        view.targetTexture=target;
        var frames=new long[900,8];
        var clock=new System.Diagnostics.Stopwatch();
        var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread");
        var gpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"GPU Frame Time");
        var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
        var draw=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
        var render=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Render Thread");
        for(int i=-120;i<900;i++){
            walker.transform.rotation=Quaternion.Euler(0,(i+120)*.4f,0);
            clock.Restart();
            view.Render();
            RenderTexture.active=target;
            pixel.ReadPixels(new Rect(960,540,1,1),0,0,false);
            RenderTexture.active=null;
            clock.Stop();
            yield return null;
            if(i<0)continue;
            frames[i,0]=(long)(Time.unscaledDeltaTime*1000000);
            frames[i,1]=cpu.Valid?cpu.LastValue:-1;
            frames[i,2]=gpu.Valid?gpu.LastValue:-1;
            frames[i,3]=gc.Valid?gc.LastValue:-1;
            frames[i,4]=draw.Valid?draw.LastValue:-1;
            frames[i,5]=render.Valid?render.LastValue:-1;
            frames[i,6]=state=="walk"?1:0;
            frames[i,7]=clock.Elapsed.Ticks/10;
        }
        cpu.Dispose();gpu.Dispose();gc.Dispose();draw.Dispose();render.Dispose();
        walker.transform.rotation=Quaternion.Euler(0,180,0);
        view.Render();
        RenderTexture.active=target;
        var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,1920,1080),0,0,false);
        File.WriteAllBytes(Path.Combine(folder,"OfficeCamera.png"),image.EncodeToPNG());
        RenderTexture.active=null;view.targetTexture=null;
        target.Release();Destroy(target);Destroy(pixel);Destroy(image);
        var log=new StringBuilder("frame_us,main_ns,gpu_ns,gc_bytes,draws,render_ns,walking,sync_camera_us\n");
        for(int i=0;i<900;i++){
            for(int j=0;j<8;j++){if(j>0)log.Append(',');log.Append(frames[i,j]);}
            log.AppendLine();
        }
        File.WriteAllText(Path.Combine(folder,"Offscreen-1920x1080.csv"),log.ToString());
        Debug.Log("M031 benchmark completed on "+SystemInfo.graphicsDeviceName);
        Application.Quit();
    }
}
}
#endif
