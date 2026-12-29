Shader "TLW/DemMot/Mist"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Pixel { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 col : COLOR; };
            Pixel vert(appdata_full v)
            {
                Pixel o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy * 2 - 1;
                o.col = v.color;
                return o;
            }
            fixed4 frag(Pixel p) : SV_Target
            {
                p.col.a *= saturate(1 - dot(p.uv, p.uv));
                return p.col;
            }
            ENDCG
        }
    }
}
