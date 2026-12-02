Shader "Mobile/Dual Texture Blend + Vertex Color" 
{
    Properties
    {
        _MainTex ("Texture 1", 2D) = "white" {}
        _BlendTex1 ("Texture 2", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Tags { "RenderType"="Opaque" "LightMode"="ForwardBase" }
            Fog { Mode Off }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _BlendTex1;
            float4 _MainTex_ST;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 texcoord : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                fixed3 lit : TEXCOORD1;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color;
                float3 worldN = UnityObjectToWorldNormal(v.normal);
                float ndl = saturate(dot(worldN, normalize(_WorldSpaceLightPos0.xyz + float3(0.0, 0.0001, 0.0))));
                fixed3 amb = max(UNITY_LIGHTMODEL_AMBIENT.rgb, fixed3(0.45, 0.45, 0.45));
                o.lit = saturate(amb * (0.78 + 0.28 * ndl));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c1 = tex2D(_MainTex, i.uv);
                fixed4 c2 = tex2D(_BlendTex1, i.uv);
                fixed4 c = (c1 * i.color.w) + (c2 * (1.0 - i.color.w));
                c.rgb *= i.lit;
                return c;
            }
            ENDCG
        }
    }
    Fallback "Diffuse"
}
