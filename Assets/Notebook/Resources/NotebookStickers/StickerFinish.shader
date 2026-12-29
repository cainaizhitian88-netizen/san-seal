Shader "Notebook/StickerFinish"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Finish ("Sticker finish", Float) = 1
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Vertex
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                float4 surface : TEXCOORD1;
                float4 motion : TEXCOORD2;
                fixed4 color : COLOR;
            };

            struct Fragment
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 localPosition : TEXCOORD1;
                float4 surface : TEXCOORD2;
                float4 motion : TEXCOORD3;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float _Finish;

            Fragment vert(Vertex v)
            {
                Fragment output;
                output.position = UnityObjectToClipPos(v.position);
                output.localPosition = v.position.xy;
                output.uv = v.uv;
                output.surface = v.surface;
                output.motion = v.motion;
                output.color = v.color * _Color;
                return output;
            }

            float Star(float2 offset)
            {
                float2 axisDistance = abs(offset);
                return 1 - smoothstep(0.19, 0.29, max(axisDistance.x, axisDistance.y) + 2.9 * min(axisDistance.x, axisDistance.y));
            }

            float Hash(float2 cell)
            {
                return frac(sin(dot(cell, float2(83.1, 42.7))) * 4375.9);
            }

            float BrightSweep(float2 uv, float progress)
            {
                float stripe = abs(uv.x + 0.5 * uv.y - lerp(-0.34, 1.84, progress));
                return 1 - smoothstep(0.045, 0.24, stripe);
            }

            fixed4 Aurora(fixed4 original, float2 uv, float sweep)
            {
                float diagonal = uv.x * 0.83 + uv.y * 0.46;
                fixed3 sheen = lerp(fixed3(1, 0.64, 0.86), fixed3(0.70, 0.77, 1), smoothstep(0.28, 0.69, diagonal));
                sheen = lerp(sheen, fixed3(1, 0.91, 0.64), smoothstep(0.75, 1.09, diagonal));
                // 目や輪郭の濃いところは残して、オーロラの光を重ねる。
                float detail = smoothstep(0.18, 0.60, dot(original.rgb, float3(0.30, 0.59, 0.11)));
                float shineDistance = (diagonal - 0.67) * 7.5;
                float broadShine = exp(-shineDistance * shineDistance);
                float2 grid = uv * 7;
                float stars = step(0.68, Hash(floor(grid))) * Star(frac(grid) - 0.5);
                original.rgb = lerp(original.rgb, sheen, detail * 0.63);
                original.rgb = lerp(original.rgb, fixed3(1, 0.99, 1),
                    saturate(detail * (0.35 * broadShine + 0.70 * BrightSweep(uv, sweep) + 0.92 * stars)));
                return original;
            }

            fixed4 Water(fixed4 original, Fragment input)
            {
                float2 uv = input.surface.xy;
                float tilt = input.surface.z;
                float wave = input.surface.w;
                float phase = input.motion.x;
                float level = 0.56 + tilt * (uv.x - 0.5) * 0.60 + sin(uv.x * 7.4 + phase) * wave * 0.12;
                float liquid = 1 - smoothstep(-0.010, 0.010, uv.y - level);
                float meniscus = 1 - smoothstep(0.004, 0.017, abs(uv.y - level));

                // 輪郭だけを拾い、ガラスの縁を描く。透明な部分には色を塗らない。
                float2 edge = input.motion.zw * 0.023;
                float inside = min(
                    min(tex2D(_MainTex, input.uv + float2(edge.x, 0)).a, tex2D(_MainTex, input.uv - float2(edge.x, 0)).a),
                    min(tex2D(_MainTex, input.uv + float2(0, edge.y)).a, tex2D(_MainTex, input.uv - float2(0, edge.y)).a));
                float rim = saturate((original.a - inside) * 1.25);
                float gloss = exp(-dot((uv - float2(0.25, 0.77)) * float2(4.4, 12.9),
                    (uv - float2(0.25, 0.77)) * float2(4.4, 12.9)));

                float2 flow = float2(tilt * 0.17 + sin(phase + uv.y * 8) * wave * 0.075,
                    cos(phase + uv.x * 6) * wave * 0.082);
                float2 grid = (uv - flow) * 12;
                float seed = Hash(floor(grid));
                float2 fleckOffset = frac(grid) - 0.5 - (seed - 0.5) * float2(0.37, -0.44);
                float stars = step(0.40, seed) * Star(fleckOffset);
                float dots = (1 - step(0.40, seed)) * (1 - smoothstep(0.053, 0.105, length(fleckOffset)));
                float glitter = saturate(stars + dots) * liquid;
                float2 bubbleGrid = uv * 8;
                float bubbles = step(0.71, Hash(floor(bubbleGrid))) *
                    (1 - smoothstep(0.023, 0.069, abs(length(frac(bubbleGrid) - 0.5) - 0.19))) * (1 - liquid);

                fixed3 pinkWater = lerp(fixed3(0.77, 0.54, 0.99), fixed3(1, 0.43, 0.76), saturate(uv.y * 1.88));
                fixed3 glass = lerp(fixed3(1, 0.80, 0.94), pinkWater, liquid);
                // 顔などの濃い線を残し、元の色は透けるガラスに薄く反映する。
                float ink = 1 - smoothstep(0.34, 0.70, dot(original.rgb, float3(0.30, 0.59, 0.11)));
                glass = lerp(glass, original.rgb, 0.13 + ink * 0.68);
                fixed3 confetti = lerp(fixed3(0.93, 0.91, 1), fixed3(1, 0.97, 0.73), seed);
                glass = lerp(glass, confetti, glitter * 0.94);
                float bright = max(max(gloss * 0.55, rim * 0.83), max(meniscus * 0.73, bubbles * 0.49));
                bright = max(bright, BrightSweep(uv, input.motion.y) * 0.43);
                glass = lerp(glass, fixed3(1, 0.97, 1), saturate(bright));

                float opacity = lerp(0.15, 0.55, liquid);
                opacity = max(opacity, ink * 0.87);
                opacity = max(opacity, max(bright * 0.95, glitter * 0.91));
                return fixed4(glass, original.a * opacity);
            }

            fixed4 frag(Fragment input) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, input.uv) + _TextureSampleAdd;
                color = _Finish > 1.5 ? Water(color, input) : Aurora(color, input.surface.xy, input.motion.y);
                color *= input.color;
                #ifdef UNITY_UI_CLIP_RECT
                    color.a *= UnityGet2DClipping(input.localPosition, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(color.a - 0.001);
                #endif
                return color;
            }
            ENDCG
        }
    }
}
