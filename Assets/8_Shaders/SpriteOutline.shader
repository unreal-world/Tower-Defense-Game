Shader "Custom/SpriteOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (1, 0.88, 0.25, 1)
        _OutlineWidth ("Outline Width (Pixels)", Range(0, 64)) = 18
        _OutlineEnabled ("Outline Enabled", Float) = 1
        _AlphaThreshold ("Alpha Threshold", Range(0.05, 0.95)) = 0.5
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ PIXELSNAP_ON
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _OutlineEnabled;
            float _AlphaThreshold;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                #ifdef PIXELSNAP_ON
                OUT.vertex = UnityPixelSnap(OUT.vertex);
                #endif
                return OUT;
            }

            float SampleAlphaClamped(float2 uv)
            {
                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                    return 0.0;
                return tex2D(_MainTex, uv).a;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, IN.texcoord) * IN.color;

                if (_OutlineEnabled <= 0.5 || _OutlineWidth <= 0.01)
                {
                    return c;
                }

                float2 stepUV = _MainTex_TexelSize.xy * _OutlineWidth;

                // Nếu pixel nằm trong phần đặc của sprite
                if (c.a >= _AlphaThreshold)
                {
                    // Vẽ viền nhẹ bên trong nếu sprite chạm sát biên texture (UV 0 hoặc 1)
                    float edgeDistX = min(IN.texcoord.x, 1.0 - IN.texcoord.x);
                    float edgeDistY = min(IN.texcoord.y, 1.0 - IN.texcoord.y);
                    float borderX = stepUV.x * 0.65;
                    float borderY = stepUV.y * 0.65;

                    if (edgeDistX < borderX || edgeDistY < borderY)
                    {
                        return lerp(c, _OutlineColor, _OutlineColor.a);
                    }

                    return c;
                }

                // Pixel trong suốt bên ngoài: kiểm tra 16 hướng xung quanh (vòng ngoài + vòng giữa)
                static const float2 dirs[16] =
                {
                    float2( 1.0000,  0.0000),
                    float2( 0.9239,  0.3827),
                    float2( 0.7071,  0.7071),
                    float2( 0.3827,  0.9239),
                    float2( 0.0000,  1.0000),
                    float2(-0.3827,  0.9239),
                    float2(-0.7071,  0.7071),
                    float2(-0.9239,  0.3827),
                    float2(-1.0000,  0.0000),
                    float2(-0.9239, -0.3827),
                    float2(-0.7071, -0.7071),
                    float2(-0.3827, -0.9239),
                    float2( 0.0000, -1.0000),
                    float2( 0.3827, -0.9239),
                    float2( 0.7071, -0.7071),
                    float2( 0.9239, -0.3827)
                };

                float maxNeighborAlpha = 0.0;
                [unroll]
                for (int i = 0; i < 16; i++)
                {
                    float aOuter = SampleAlphaClamped(IN.texcoord + dirs[i] * stepUV);
                    float aInner = SampleAlphaClamped(IN.texcoord + dirs[i] * (stepUV * 0.5));
                    maxNeighborAlpha = max(maxNeighborAlpha, max(aOuter, aInner));
                }

                if (maxNeighborAlpha >= _AlphaThreshold)
                {
                    return fixed4(_OutlineColor.rgb, _OutlineColor.a);
                }

                return c;
            }
            ENDCG
        }
    }
}
