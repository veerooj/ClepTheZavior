Shader "Custom/DizzyEffectShader"
{
    Properties
    {
        _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        frequency("Frequency", Float) = 4
        shift("Shift", Float) = 0
        amplitude("Amplitude", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        LOD 100
        ZWrite Off Cull Off

        Pass
        {
            Name "DizzyBlitPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float frequency;
            float shift;
            float amplitude;
            half4 _BaseColor;

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);

                const float pi = 3.14159265;
                float2 uv = IN.texcoord;

           
                uv.y += sin(frequency * 2.0 * pi * uv.x + shift) * amplitude;
                uv.x += cos(frequency * 1.5 * pi * uv.y + shift) * (amplitude * 0.5);
                
                uv = clamp(uv, 0.001, 0.999);

                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv) * _BaseColor;
                return color;
            }
            ENDHLSL
        }
    }
}