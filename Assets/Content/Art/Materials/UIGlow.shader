Shader "UI/Glow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        // HDR gives the colour picker an Intensity slider; above 1 is what bloom picks up
        [HDR] _Color ("Glow Colour", Color) = (1, 0.45, 1, 1)
        _Detail ("Keep Sprite Shading", Range(0, 1)) = 1
        [Toggle] _UseSpriteColor ("Use Sprite's Own Colours", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
 
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
 
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
 
            sampler2D _MainTex;
            float4 _Color;
            float _Detail;
            float _UseSpriteColor;
 
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }
 
            float4 frag(v2f i) : SV_Target
            {
                float4 tex = tex2D(_MainTex, i.uv);
                // Brightness of the sprite, so its own colours never show, only light and dark
                float shade = lerp(1.0, dot(tex.rgb, float3(0.299, 0.587, 0.114)), _Detail);
                float3 base = lerp(shade.xxx, tex.rgb, _UseSpriteColor);
                return float4(_Color.rgb * base, tex.a * i.color.a * _Color.a);
            }
            ENDCG
        }
    }
}
 