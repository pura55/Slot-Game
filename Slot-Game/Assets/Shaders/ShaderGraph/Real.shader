Shader "Custom/ReelFrameGlow"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}

        [HDR] _GlowColor ("Glow Color", Color) = (1, 0.7, 0, 1)

        _Thickness ("Frame Thickness", Range(0.001, 0.2)) = 0.02
        _GlowWidth ("Glow Width", Range(0.001, 0.3)) = 0.06
        _GlowStrength ("Glow Strength", Range(0, 10)) = 2

        _PulseSpeed ("Pulse Speed", Range(0, 20)) = 3
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.3

        _Opacity ("Opacity", Range(0, 1)) = 1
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
        ZTest Always

        Blend SrcAlpha One

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float4 _GlowColor;

            float _Thickness;
            float _GlowWidth;
            float _GlowStrength;

            float _PulseSpeed;
            float _PulseAmount;
            float _Opacity;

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

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // äOògÇ‹Ç≈ÇÃãóó£
                float2 edge = min(i.uv, 1.0 - i.uv);

                float dist = min(edge.x, edge.y);

                // ògÇÃíÜêSê¸
                float frame = 1.0 - smoothstep(
                    0.0,
                    _Thickness,
                    dist
                );

                // åıÇÃçLÇ™ÇË
                float glow = 1.0 - smoothstep(
                    0.0,
                    _GlowWidth,
                    dist
                );

                // ì_ñ≈
                float pulse = 1.0 -
                    _PulseAmount *
                    (0.5 + 0.5 * sin(_Time.y * _PulseSpeed));

                float intensity =
                    (frame + glow * _GlowStrength)
                    * pulse;

                float3 color =
                    _GlowColor.rgb * intensity;

                return float4(
                    color,
                    _Opacity * _GlowColor.a
                );
            }

            ENDCG
        }
    }
}