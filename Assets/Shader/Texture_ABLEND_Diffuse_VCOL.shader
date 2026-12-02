Shader "Griptonite/Texture/ABLEND/Diffuse_VCOL" 
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _MainTexInt ("Base Intensity", Range(0,4)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "RenderType"="Transparent" "LightMode"="ForwardBase" }
            Fog { Mode Off }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _MainTexInt;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed3 lit : TEXCOORD1;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                float3 worldN = UnityObjectToWorldNormal(v.normal);
                float ndl = saturate(dot(worldN, normalize(_WorldSpaceLightPos0.xyz + float3(0.0, 0.0001, 0.0))));
                fixed3 amb = max(UNITY_LIGHTMODEL_AMBIENT.rgb, fixed3(0.45, 0.45, 0.45));
                o.lit = saturate(amb * (0.78 + 0.28 * ndl));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * _Color;
                c.rgb = min(c.rgb * _MainTexInt, fixed3(1, 1, 1)) * i.lit;
                return c;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
