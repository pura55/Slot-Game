Shader "Custom/CrystalNumber"
{
    Properties
    {
        [Header(Color)]
        [HDR] _BaseColor ("Base Color", Color) = (1, 0.65, 0.05, 1)
        [HDR] _HighlightColor ("Highlight Color", Color) = (1, 0.95, 0.7, 1)
        _DarkColor ("Dark Color", Color) = (0.35, 0.12, 0.01, 1)

        [Header(Crystal)]
        _CrystalScale ("Crystal Scale", Range(1, 100)) = 25
        _CrystalDepth ("Crystal Depth", Range(0, 3)) = 1.2
        _Contrast ("Contrast", Range(0.1, 5)) = 2

        [Header(Reflection)]
        _ReflectionStrength ("Reflection Strength", Range(0, 5)) = 2
        _ReflectionSpeed ("Reflection Speed", Range(0, 10)) = 1
        _Smoothness ("Smoothness", Range(1, 100)) = 25

        [Header(Sparkle)]
        _SparkleStrength ("Sparkle Strength", Range(0, 5)) = 2
        _SparkleSpeed ("Sparkle Speed", Range(0, 10)) = 2

        [Header(Glow)]
        _RimStrength ("Rim Strength", Range(0, 5)) = 1
        _Brightness ("Brightness", Range(0, 5)) = 1.2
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
            float4 _HighlightColor;
            float4 _DarkColor;

            float _CrystalScale;
            float _CrystalDepth;
            float _Contrast;

            float _ReflectionStrength;
            float _ReflectionSpeed;
            float _Smoothness;

            float _SparkleStrength;
            float _SparkleSpeed;

            float _RimStrength;
            float _Brightness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex =
                    UnityObjectToClipPos(v.vertex);

                o.uv = v.uv;

                o.worldNormal =
                    UnityObjectToWorldNormal(v.normal);

                o.worldPos =
                    mul(unity_ObjectToWorld, v.vertex).xyz;

                return o;
            }

            // ランダム値を生成
            float2 Hash22(float2 p)
            {
                return frac(
                    sin(float2(
                        dot(p, float2(127.1, 311.7)),
                        dot(p, float2(269.5, 183.3))
                    )) * 43758.5453
                );
            }

            // 宝石の細かい面を生成
            float3 CrystalPattern(float2 uv)
            {
                float2 p = uv * _CrystalScale;

                float2 cell = floor(p);
                float2 local = frac(p);

                float minDist = 100.0;
                float2 nearestID = 0;

                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 neighbor = float2(x, y);

                        float2 id = cell + neighbor;

                        float2 randomPoint = Hash22(id);

                        float2 diff =
                            neighbor + randomPoint - local;

                        float dist = dot(diff, diff);

                        if (dist < minDist)
                        {
                            minDist = dist;
                            nearestID = id;
                        }
                    }
                }

                float2 randomValue =
                    Hash22(nearestID);

                return float3(
                    randomValue.x,
                    randomValue.y,
                    sqrt(minDist)
                );
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 crystal =
                    CrystalPattern(i.uv);

                // 面ごとの明暗
                float shade = saturate(
                    (crystal.x - 0.5)
                    * _Contrast + 0.5
                );

                float3 color = lerp(
                    _DarkColor.rgb,
                    _BaseColor.rgb,
                    shade
                );

                // 疑似的な凹凸
                float3 normal =
                    normalize(i.worldNormal);

                float3 referenceAxis =
                    abs(normal.y) > 0.99
                    ? float3(1, 0, 0)
                    : float3(0, 1, 0);

                float3 tangent = normalize(
                    cross(referenceAxis, normal)
                );

                float3 bitangent =
                    cross(normal, tangent);

                float2 bump =
                    (crystal.xy * 2.0 - 1.0)
                    * _CrystalDepth;

                float3 crystalNormal = normalize(
                    normal
                    + tangent * bump.x
                    + bitangent * bump.y
                );

                // カメラ方向
                float3 viewDir = normalize(
                    _WorldSpaceCameraPos - i.worldPos
                );

                // 動く反射光
                float time =
                    _Time.y * _ReflectionSpeed;

                float3 lightDir = normalize(
                    float3(
                        sin(time),
                        cos(time * 0.7),
                        -1.0
                    )
                );

                float3 halfDir =
                    normalize(lightDir + viewDir);

                float reflection = pow(
                    saturate(
                        dot(crystalNormal, halfDir)
                    ),
                    _Smoothness
                );

                color +=
                    _HighlightColor.rgb
                    * reflection
                    * _ReflectionStrength;

                // 面ごとにキラキラさせる
                float sparkle = sin(
                    crystal.x * 100.0
                    + crystal.y * 50.0
                    + _Time.y * _SparkleSpeed
                );

                sparkle = pow(
                    saturate(sparkle),
                    20.0
                );

                color +=
                    _HighlightColor.rgb
                    * sparkle
                    * _SparkleStrength;

                // 輪郭の光沢
                float rim = pow(
                    1.0 - saturate(
                        dot(normal, viewDir)
                    ),
                    3.0
                );

                color +=
                    _HighlightColor.rgb
                    * rim
                    * _RimStrength;

                color *= _Brightness;

                return float4(color, 1.0);
            }

            ENDCG
        }
    }
}