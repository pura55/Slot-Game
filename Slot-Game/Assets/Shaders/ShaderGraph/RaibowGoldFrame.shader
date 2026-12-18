
Shader "Custom/RainbowGoldFrame"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Rainbow)]
        _Speed ("Rainbow Speed", Range(0,5)) = 0.5
        _Frequency ("Rainbow Frequency", Range(0,10)) = 1.5
        _Saturation ("Saturation", Range(0,1)) = 1
        _Brightness ("Brightness", Range(0,3)) = 1.3
        _Strength ("Rainbow Strength", Range(0,1)) = 1
        _Angle ("Rainbow Angle", Range(0,360)) = 45

        [Header(Black Mask)]
        _BlackThreshold ("Black Threshold", Range(0,0.5)) = 0.12
        _MaskSoftness ("Mask Softness", Range(0.001,0.2)) = 0.03

        [Header(Glow)]
        _GlowStrength ("Glow Strength", Range(0,5)) = 1.5
        _GlowSize ("Glow Size", Range(0,20)) = 6
        _PulseSpeed ("Pulse Speed", Range(0,10)) = 2
        _PulseAmount ("Pulse Amount", Range(0,1)) = 0.2
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _Color;

            float _Speed;
            float _Frequency;
            float _Saturation;
            float _Brightness;
            float _Strength;
            float _Angle;

            float _BlackThreshold;
            float _MaskSoftness;

            float _GlowStrength;
            float _GlowSize;
            float _PulseSpeed;
            float _PulseAmount;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;

                return o;
            }

            // 虹色の生成
            float3 Rainbow(float hue)
            {
                float3 rgb = saturate(
                    abs(
                        frac(hue + float3(0, 0.6667, 0.3333))
                        * 6.0 - 3.0
                    ) - 1.0
                );

                return lerp(
                    float3(1,1,1),
                    rgb,
                    _Saturation
                );
            }

            // 黒色以外を判定
            float GetMask(float4 col)
            {
                float brightness =
                    max(col.r, max(col.g, col.b));

                return smoothstep(
                    _BlackThreshold,
                    _BlackThreshold + _MaskSoftness,
                    brightness
                ) * col.a;
            }

            float4 frag(v2f i) : SV_Target
            {
                float4 col = tex2D(_MainTex, i.uv);

                // 黒色以外を取得
                float mask = GetMask(col);

                // 元画像の明るさ
                float lightness =
                    max(col.r, max(col.g, col.b));

                // 虹色の流れる方向
                float angle = radians(_Angle);

                float2 direction = float2(
                    cos(angle),
                    sin(angle)
                );

                float hue =
                    dot(i.uv, direction) * _Frequency
                    - _Time.y * _Speed;

                float3 rainbow = Rainbow(hue);

                // 発光の脈動
                float pulse =
                    1.0 + sin(_Time.y * _PulseSpeed)
                    * _PulseAmount;

                // 虹色の基本カラー
                float3 rainbowColor =
                    rainbow
                    * lightness
                    * _Brightness
                    * pulse;

                // 白っぽい金属光沢を追加
                float highlight =
                    pow(lightness, 6.0) * 0.4;

                rainbowColor += highlight;

                // 周囲の発光を取得
                float2 offset =
                    _MainTex_TexelSize.xy * _GlowSize;

                float glow = 0;

                glow += GetMask(tex2D(
                    _MainTex, i.uv + float2(offset.x, 0)));

                glow += GetMask(tex2D(
                    _MainTex, i.uv - float2(offset.x, 0)));

                glow += GetMask(tex2D(
                    _MainTex, i.uv + float2(0, offset.y)));

                glow += GetMask(tex2D(
                    _MainTex, i.uv - float2(0, offset.y)));

                glow += GetMask(tex2D(
                    _MainTex, i.uv + offset));

                glow += GetMask(tex2D(
                    _MainTex, i.uv - offset));

                glow += GetMask(tex2D(
                    _MainTex,
                    i.uv + float2(offset.x, -offset.y)));

                glow += GetMask(tex2D(
                    _MainTex,
                    i.uv + float2(-offset.x, offset.y)));

                glow /= 8.0;

                // 虹色への変更
                float3 finalColor = lerp(
                    col.rgb,
                    rainbowColor,
                    mask * _Strength
                );

                // 発光を追加
                finalColor +=
                    rainbow
                    * glow
                    * _GlowStrength
                    * pulse
                    * 0.3
                    * _Strength;

                // 発光部分の透明度
                float alpha = max(
                    col.a,
                    saturate(
                        glow * _GlowStrength
                        * 0.3 * _Strength
                    )
                );

                return float4(
                    finalColor,
                    alpha
                ) * i.color;
            }

            ENDCG
        }
    }
}
