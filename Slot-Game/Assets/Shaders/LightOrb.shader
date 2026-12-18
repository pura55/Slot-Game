Shader "Custom/OrbGlow"
{
    Properties
    {
        [HDR] _Color ("Glow Color", Color) = (1, 0.65, 0.1, 1)

        _Intensity ("Intensity", Range(0, 5)) = 0.8
        _GlowSize ("Glow Size", Range(0.1, 1)) = 0.95
        _Softness ("Softness", Range(0.5, 8)) = 2

        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2
        _PulseAmount ("Pulse Amount", Range(0, 0.5)) = 0.05
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Blend One One
        ZWrite Off
        ZTest LEqual
        Cull Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float4 _Color;

            float _Intensity;
            float _GlowSize;
            float _Softness;
            float _PulseSpeed;
            float _PulseAmount;

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv * 2.0 - 1.0;

                float dist = length(uv);

                // íÜêSÇ©ÇÁäOë§Ç÷åıÇÇ⁄Ç©Ç∑
                float glow = saturate(
                    1.0 - dist / _GlowSize
                );

                glow = pow(glow, _Softness);

                // î≠åıÇÃñ¨ìÆ
                float pulse = 1.0 +
                    sin(_Time.y * _PulseSpeed) *
                    _PulseAmount;

                float3 color =
                    _Color.rgb *
                    glow *
                    _Intensity *
                    pulse;

                return float4(color, 0);
            }

            ENDCG
        }
    }
}