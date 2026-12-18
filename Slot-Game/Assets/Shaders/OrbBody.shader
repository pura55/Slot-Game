Shader "Custom/OrbBody"
{
    Properties
    {
        [HDR] _Color ("Orb Color", Color) = (1, 0.65, 0.1, 1)

        [Header(Body)]
        _Brightness ("Brightness", Range(0, 5)) = 1
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.7

        [Header(Highlight)]
        _HighlightStrength ("Highlight Strength", Range(0, 5)) = 1.5
        _HighlightPower ("Highlight Power", Range(1, 64)) = 12

        [Header(Rim Light)]
        _RimStrength ("Rim Strength", Range(0, 5)) = 1.2
        _RimPower ("Rim Power", Range(0.5, 10)) = 3

        [Header(Emission)]
        _Emission ("Emission", Range(0, 5)) = 0.3

        [Header(Pulse)]
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.05

        _LightDirection ("Light Direction", Vector) = (-0.5, 0.8, 1, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        ZWrite On
        Cull Back

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
            };

            float4 _Color;

            float _Brightness;
            float _ShadowStrength;

            float _HighlightStrength;
            float _HighlightPower;

            float _RimStrength;
            float _RimPower;

            float _Emission;

            float _PulseSpeed;
            float _PulseAmount;

            float4 _LightDirection;

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex =
                    UnityObjectToClipPos(v.vertex);

                o.worldNormal =
                    UnityObjectToWorldNormal(v.normal);

                o.worldPos =
                    mul(unity_ObjectToWorld, v.vertex).xyz;

                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // 球体の法線
                float3 normal =
                    normalize(i.worldNormal);

                // カメラの方向
                float3 viewDir =
                    normalize(UnityWorldSpaceViewDir(i.worldPos));

                // カメラ基準の光の方向
                float3 lightDir = normalize(
                    mul(
                        (float3x3)UNITY_MATRIX_I_V,
                        _LightDirection.xyz
                    )
                );

                // 球体の明暗
                float diffuse =
                    saturate(dot(normal, lightDir));

                float shading = lerp(
                    1.0 - _ShadowStrength,
                    1.0,
                    diffuse
                );

                float3 bodyColor =
                    _Color.rgb *
                    shading *
                    _Brightness;

                // 表面のハイライト
                float3 halfDir =
                    normalize(lightDir + viewDir);

                float highlight = pow(
                    saturate(dot(normal, halfDir)),
                    _HighlightPower
                );

                float3 highlightColor =
                    float3(1, 1, 1) *
                    highlight *
                    _HighlightStrength;

                // Fresnelによる縁の発光
                float fresnel = pow(
                    1.0 - saturate(dot(normal, viewDir)),
                    _RimPower
                );

                float3 rimColor =
                    _Color.rgb *
                    fresnel *
                    _RimStrength;

                // 発光の脈動
                float pulse = 1.0 +
                    sin(_Time.y * _PulseSpeed) *
                    _PulseAmount;

                float3 emissionColor =
                    _Color.rgb *
                    _Emission *
                    pulse;

                // 全ての光を合成
                float3 finalColor =
                    bodyColor +
                    highlightColor +
                    rimColor +
                    emissionColor;

                return float4(finalColor, 1);
            }

            ENDCG
        }
    }
}