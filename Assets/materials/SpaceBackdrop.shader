Shader "Rocket/Space Backdrop"
{
    Properties
    {
        _Sky ("Upper Sky", Color) = (0.05, 0.07, 0.12, 1)
        _Dust ("Horizon", Color) = (0.20, 0.24, 0.33, 1)
        _Seed ("Star Positions", Float) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry-50" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float4 _Sky, _Dust;
            float _Seed;
            CBUFFER_END

            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(float4 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position.xyz);
                output.uv = uv;
                return output;
            }

            float Scatter(float2 cell)
            {
                float3 h = frac(float3(cell.xyx) * .1031);
                h += dot(h, h.yzx + 33.33);
                return frac((h.x + h.y) * h.z);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float altitude = smoothstep(.23, .79, uv.y);
                float3 color = lerp(_Dust.rgb, _Sky.rgb, altitude);
                float2 grid = uv * float2(57, 38);
                float2 cell = floor(grid);
                float chance = Scatter(cell + (_Seed * 11));
                float2 center = .19 + .62 * float2(Scatter(cell + 18.7), Scatter(cell + 57.4));
                float radius = lerp(.025, .059, Scatter(cell + 9.6));
                float distanceToCenter = length(frac(grid) - center);
                float star = (1 - smoothstep(radius * .4, radius, distanceToCenter)) * step(.948, chance);
                color += star * smoothstep(.46, .77, uv.y) * lerp(.16, .48, chance);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
