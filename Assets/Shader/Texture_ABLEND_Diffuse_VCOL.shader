Shader "Griptonite/Texture/ABLEND/Diffuse_VCOL" 
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _MainTexInt ("Base Intensity", Range(0,4)) = 1
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 200
    
    CGPROGRAM
    #pragma surface surf SoftLambert nolightmap noforwardadd novertexlights alpha:fade
    
    sampler2D _MainTex;
    fixed4 _Color;
    float _MainTexInt;
    
    struct Input {
        float2 uv_MainTex;
    };

    inline fixed4 LightingSoftLambert (SurfaceOutput s, fixed3 lightDir, fixed atten)
    {
        fixed diff = max(0, dot(s.Normal, lightDir));
        fixed3 col = s.Albedo * min(_LightColor0.rgb, fixed3(0.85, 0.85, 0.85)) * (diff * atten);
        return fixed4(col, s.Alpha);
    }
    
    void surf (Input IN, inout SurfaceOutput o) {
        fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
        o.Albedo = min(c.rgb * _MainTexInt, fixed3(1, 1, 1));
        o.Alpha = c.a;
    }
    ENDCG
    }
    Fallback "Diffuse"
}