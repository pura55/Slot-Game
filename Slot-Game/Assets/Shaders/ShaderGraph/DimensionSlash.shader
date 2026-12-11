Shader "Custom/DimensionSlash"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}

        [HDR] _EdgeColor ("Edge Color", Color) = (0.8, 0.3, 1, 1)
        _CoreColor ("Core Color", Color) = (0.01, 0, 0.03, 1)

        _Width ("Width", Range(0.01, 0.3)) = 0.12
        _Jagged ("Jagged", Range(0, 0.15)) = 0.06
        _Frequency ("Frequency", Range(1, 50)) = 18

        _GlowSize ("Glow Size", Range(0.01, 0.3)) = 0.08
        _GlowStrength ("Glow Strength", Range(0, 10)) = 3
        _Progress ("Progress", Range(0, 1)) = 1
        _Speed ("Speed", Range(0, 10)) = 2
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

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

            float4 _EdgeColor;
            float4 _CoreColor;

            float _Width;
            float _Jagged;
            float _Frequency;
            float _GlowSize;
            float _GlowStrength;
            float _Progress;
            float _Speed;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float random(float x)
            {
                return frac(sin(x * 127.1) * 43758.5453);
            }

            float noise(float x)
            {
                float i = floor(x);
                float f = frac(x);

                return lerp(random(i), random(i + 1), f);
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // éaåÇÇÃêLÇ—ÇÈîÕàÕ
                if (_Progress <= 0 || uv.x > _Progress)
                    discard;

                // óºí[ÇâsÇ≠Ç∑ÇÈ
                float taper = pow(saturate(sin(uv.x * UNITY_PI)), 0.6);

                // ÉMÉUÉMÉUÇµÇΩíÜêSê¸
                float jagged =
                    (noise(uv.x * _Frequency) - 0.5)
                    * _Jagged;

                float center = 0.5 + jagged;

                // óÙÇØñ⁄ÇÃëæÇ≥
                float width = _Width * taper;

                float distance = abs(uv.y - center);

                // çïÇ¢óÙÇØñ⁄
                float core = 1.0 - smoothstep(
                    width,
                    width + 0.005,
                    distance
                );

                // óÙÇØñ⁄ÇÃâè
                float edgeDistance = abs(distance - width);

                float edge = 1.0 - smoothstep(
                    0.002,
                    0.015,
                    edgeDistance
                );

                // é¸àÕÇÃî≠åı
                float glow = exp(
                    -edgeDistance / max(_GlowSize, 0.001)
                );

                float pulse =
                    0.85 + sin(_Time.y * _Speed * 5
                    + uv.x * 30) * 0.15;

                float3 color = lerp(
                    _EdgeColor.rgb * _GlowStrength * pulse,
                    _CoreColor.rgb,
                    core
                );

                color += edge * _EdgeColor.rgb * 2;

                float alpha = saturate(
                    core + edge + glow * 0.5
                );

                alpha *= smoothstep(0, 0.04, taper);

                return float4(color, alpha);
            }

            ENDCG
        }
    }
}