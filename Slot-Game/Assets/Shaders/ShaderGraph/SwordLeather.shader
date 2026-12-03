Shader "Custom/SwordLeather"
{
    Properties
    {
        [Header(Leather Color)]
        _BaseColor ("Base Color", Color) = (0.48, 0.35, 0.62, 1)
        _DarkColor ("Dark Color", Color) = (0.12, 0.07, 0.18, 1)

        [Header(Leather Wrap)]
        _WrapCount ("Wrap Count", Range(1, 100)) = 12
        _WrapAngle ("Wrap Angle", Range(-5, 5)) = 1
        _SeamWidth ("Seam Width", Range(0.01, 0.3)) = 0.08
        _WrapDepth ("Wrap Depth", Range(0, 3)) = 1

        [Header(Pattern Settings)]
        _PatternScale ("Pattern Scale", Float) = 1
        _PatternOffset ("Pattern Offset", Float) = 0
        _PatternAxis ("Pattern Axis XYZ", Vector) = (0, 0, 1, 0)

        [Header(Surface Detail)]
        _GrainScale ("Grain Scale", Range(10, 300)) = 120
        _GrainStrength ("Grain Strength", Range(0, 1)) = 0.25

        [Header(Lighting)]
        _Specular ("Specular", Range(0, 1)) = 0.1
        _Smoothness ("Smoothness", Range(1, 100)) = 15
        _Brightness ("Brightness", Range(0, 3)) = 1.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            float4 _BaseColor;
            float4 _DarkColor;

            float _WrapCount;
            float _WrapAngle;
            float _SeamWidth;
            float _WrapDepth;

            float _PatternScale;
            float _PatternOffset;
            float4 _PatternAxis;

            float _GrainScale;
            float _GrainStrength;

            float _Specular;
            float _Smoothness;
            float _Brightness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 localPos : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);

                // UVÇ≈ÇÕÇ»Ç≠ÉÇÉfÉãÇÃç¿ïWÇégóp
                o.localPos = v.vertex.xyz;

                o.worldNormal =
                    UnityObjectToWorldNormal(v.normal);

                o.worldPos =
                    mul(unity_ObjectToWorld, v.vertex).xyz;

                return o;
            }

            float Hash(float3 p)
            {
                return frac(
                    sin(dot(
                        p,
                        float3(127.1, 311.7, 74.7)
                    )) * 43758.5453
                );
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 pos =
                    i.localPos * _PatternScale;

                // ävÇä™Ç≠ï˚å¸
                float3 axis = _PatternAxis.xyz;
                axis /= max(length(axis), 0.0001);

                float height = dot(pos, axis);

                // ävä™Ç´ÇÃñÕól
                float wrap = frac(
                    height * _WrapCount
                    + pos.x * _WrapAngle
                    + _PatternOffset
                );

                // ävÇÃåpÇ¨ñ⁄
                float seam = smoothstep(
                    0.0,
                    _SeamWidth,
                    min(wrap, 1.0 - wrap)
                );

                // ävÇÃä€Ç›
                float bulge = sin(
                    wrap * 3.141592
                );

                float depth = lerp(
                    1.0,
                    0.45 + bulge * 0.55,
                    saturate(_WrapDepth / 3.0)
                );

                // ävÇÃäÓñ{êF
                float3 color = lerp(
                    _DarkColor.rgb,
                    _BaseColor.rgb,
                    seam
                );

                color *= depth;

                // åpÇ¨ñ⁄ïtãﬂÇÃç◊Ç¢åıëÚ
                float edge = exp(
                    -pow(
                        (wrap - 0.12) * 15.0,
                        2.0
                    )
                );

                color +=
                    _BaseColor.rgb
                    * edge
                    * _WrapDepth
                    * 0.2;

                // ävÇÃç◊Ç©Ç¢ï\ñ ñÕól
                float grain = Hash(
                    floor(pos * _GrainScale)
                );

                color *= 1.0 +
                    (grain - 0.5)
                    * _GrainStrength;

                // ã^éóÉâÉCÉg
                float3 normal =
                    normalize(i.worldNormal);

                float3 lightDir = normalize(
                    float3(-0.6, 0.8, -1.0)
                );

                float diffuse = saturate(
                    dot(normal, lightDir)
                );

                color *= 0.85 + diffuse * 0.15;

                // çTÇ¶ÇﬂÇ»ävÇÃåıëÚ
                float3 viewDir = normalize(
                    _WorldSpaceCameraPos - i.worldPos
                );

                float3 halfDir =
                    normalize(lightDir + viewDir);

                float specular = pow(
                    saturate(dot(normal, halfDir)),
                    _Smoothness
                );

                color += specular
                    * _Specular
                    * seam;

                return float4(
                    color * _Brightness,
                    1.0
                );
            }

            ENDCG
        }
    }
}