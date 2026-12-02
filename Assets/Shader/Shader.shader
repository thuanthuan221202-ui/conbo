// Unity built-in shader source. Copyright (c) 2016 Unity Technologies. MIT license (see license.txt)

Shader "Legacy Shaders/Decal" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Base (RGB)", 2D) = "white" {}
    _DecalTex ("Decal (RGBA)", 2D) = "black" {}
}

SubShader {
    Tags { "RenderType"="Opaque" }
    LOD 250

CGPROGRAM
#pragma surface surf SoftLambert nolightmap noforwardadd novertexlights

sampler2D _MainTex;
sampler2D _DecalTex;
fixed4 _Color;

struct Input {
    float2 uv_MainTex;
    float2 uv_DecalTex;
};

inline fixed4 LightingSoftLambert (SurfaceOutput s, fixed3 lightDir, fixed atten)
{
    fixed diff = max(0, dot(s.Normal, lightDir));
    fixed3 col = s.Albedo * min(_LightColor0.rgb, fixed3(0.85, 0.85, 0.85)) * (diff * atten);
    return fixed4(col, s.Alpha);
}

void surf (Input IN, inout SurfaceOutput o) {
    fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
    half4 decal = tex2D(_DecalTex, IN.uv_DecalTex);
    c.rgb = lerp (c.rgb, decal.rgb, decal.a);
    c *= _Color;
    o.Albedo = c.rgb;
    o.Alpha = c.a;
}
ENDCG
}

Fallback "Legacy Shaders/Diffuse"
}