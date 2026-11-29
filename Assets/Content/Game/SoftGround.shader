Shader "Balloon Post/Soft Ground"
{
    Properties
    {
        _Color ("Soil", Color) = (0.57, 0.34, 0.17, 1)
        _Grain ("Grain", Color) = (0.73, 0.49, 0.26, 1)
        _GrainScale ("Grains per unit", Range(4, 40)) = 17
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Grain;
                float _GrainScale;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 ground : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.ground = position.xy * _GrainScale;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 cell = floor(input.ground);
                float3 hash = frac(cell.xyx * float3(0.1031, 0.1030, 0.0973));
                hash += dot(hash, hash.yzx + 33.33);
                float2 center = 0.25 + 0.5 * frac((hash.xx + hash.yz) * hash.zy);
                float distanceToGrain = length(frac(input.ground) - center);
                float edge = max(fwidth(distanceToGrain), 0.01);
                half grain = 1.0 - smoothstep(0.15 - edge, 0.15 + edge, distanceToGrain);
                return lerp(_Color, _Grain, grain);
            }
            ENDHLSL
        }
    }
}
