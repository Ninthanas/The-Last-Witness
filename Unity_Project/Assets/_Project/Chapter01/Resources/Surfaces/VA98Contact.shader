Shader "TLW/VA98Contact"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Interpolator {float4 pos:SV_POSITION; float2 uv:TEXCOORD0;};
            Interpolator vert(appdata_base v)
            {
                Interpolator o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.texcoord.xy*2-1;
                return o;
            }
            fixed4 frag(Interpolator i):SV_Target
            {
                half a=saturate(1-dot(i.uv,i.uv));
                return fixed4(0,0,0,.68*a*a);
            }
            ENDCG
        }
    }
}
