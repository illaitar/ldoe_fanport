// PORTED_GLSL: decompile/shaders_glsl_all/Hidden__SceneViewSelected.glsl
Shader "Hidden/SceneViewSelected"
{
Properties {
		_MainTex ("Main Texture", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.01
	}
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Cull Off
            ZWrite Off
            Offset -0.02, 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float _Cutoff;
            float _DoClip;
            float4 _MainTex_ST;
            float _ObjectId;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float4 u_xlat0;
                float u_xlat16_0;
                bool u_xlatb0;
                float u_xlat16_1;
                u_xlatb0 = float4(0.0, 0.0, 0.0, 0.0)!=((float4)(_DoClip));
                if(u_xlatb0){
                    u_xlat16_0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.vs_TEXCOORD0.xy).w;
                    u_xlat16_1 = u_xlat16_0 + (-_Cutoff);
                    u_xlatb0 = u_xlat16_1<0.0;
                    if(u_xlatb0){discard;}
                }
                u_xlat0.x = _ObjectId;
                u_xlat0.y = ((float)(1.0));
                u_xlat0.z = ((float)(1.0));
                u_xlat0.w = ((float)(1.0));
                svTarget0 = u_xlat0;
                return svTarget0;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Cull Off
            ZWrite Off
            Offset -0.02, 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float _Cutoff;
            float _DoClip;
            float4 _MainTex_ST;
            float _ObjectId;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float4 u_xlat0;
                float u_xlat16_0;
                bool u_xlatb0;
                float u_xlat16_1;
                u_xlatb0 = float4(0.0, 0.0, 0.0, 0.0)!=((float4)(_DoClip));
                if(u_xlatb0){
                    u_xlat16_0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.vs_TEXCOORD0.xy).w;
                    u_xlat16_1 = u_xlat16_0 + (-_Cutoff);
                    u_xlatb0 = u_xlat16_1<0.0;
                    if(u_xlatb0){discard;}
                }
                u_xlat0.x = _ObjectId;
                u_xlat0.y = ((float)(1.0));
                u_xlat0.z = ((float)(1.0));
                u_xlat0.w = ((float)(1.0));
                svTarget0 = u_xlat0;
                return svTarget0;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Blend One One
            BlendOp Max
            Cull Off
            ZWrite Off
            ZTest Always
            ColorMask GBA
            Offset -0.02, 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float _Cutoff;
            float _DoClip;
            float4 _MainTex_ST;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float u_xlat16_0;
                bool u_xlatb0;
                float u_xlat16_1;
                u_xlatb0 = float4(0.0, 0.0, 0.0, 0.0)!=((float4)(_DoClip));
                if(u_xlatb0){
                    u_xlat16_0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.vs_TEXCOORD0.xy).w;
                    u_xlat16_1 = u_xlat16_0 + (-_Cutoff);
                    u_xlatb0 = u_xlat16_1<0.0;
                    if(u_xlatb0){discard;}
                }
                svTarget0 = float4(0.0, 0.0, 1.0, 1.0);
                return svTarget0;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Blend One One
            BlendOp Max
            Cull Off
            ZWrite Off
            ZTest Always
            ColorMask GBA
            Offset -0.02, 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float _Cutoff;
            float _DoClip;
            float4 _MainTex_ST;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float u_xlat16_0;
                bool u_xlatb0;
                float u_xlat16_1;
                u_xlatb0 = float4(0.0, 0.0, 0.0, 0.0)!=((float4)(_DoClip));
                if(u_xlatb0){
                    u_xlat16_0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.vs_TEXCOORD0.xy).w;
                    u_xlat16_1 = u_xlat16_0 + (-_Cutoff);
                    u_xlatb0 = u_xlat16_1<0.0;
                    if(u_xlatb0){discard;}
                }
                svTarget0 = float4(0.0, 0.0, 1.0, 1.0);
                return svTarget0;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off
            ZTest Always
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float4 _MainTex_TexelSize;
            float4 _OutlineColor;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float2 u_xlat0;
                bool2 u_xlatb0;
                float u_xlat16_1;
                float2 u_xlat2;
                float3 u_xlat16_2;
                bool2 u_xlatb2;
                float u_xlat4;
                bool u_xlatb4;
                float u_xlat6;
                u_xlat0.xy = (-_MainTex_TexelSize.xy) * float2(2.0, 2.0) + input.vs_TEXCOORD0.xy;
                u_xlatb0.xy = ((u_xlat0.xyxx) < (float4(0.0, 0.0, 0.0, 0.0))).xy;
                u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
                u_xlat2.xy = _MainTex_TexelSize.xy * float2(2.0, 2.0) + input.vs_TEXCOORD0.xy;
                u_xlatb2.xy = ((float4(1.0, 1.0, 0.0, 0.0)) < (u_xlat2.xyxx)).xy;
                u_xlatb2.x = u_xlatb2.y || u_xlatb2.x;
                u_xlatb0.x = u_xlatb2.x || u_xlatb0.x;
                u_xlat0.x = (u_xlatb0.x) ? 1.0 : _OutlineColor.w;
                u_xlat16_2.xyz = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.vs_TEXCOORD0.xy).yzw;
                u_xlat16_1 = u_xlat16_2.y * 10.0;
                u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
                u_xlatb4 = 0.899999976<u_xlat16_2.z;
                u_xlatb2.x = 0.0>=u_xlat16_2.x;
                u_xlat0.x = (u_xlatb4) ? u_xlat0.x : u_xlat16_1;
                u_xlat6 = u_xlat0.x * 0.300000012;
                u_xlat4 = (u_xlatb4) ? 0.0 : u_xlat6;
                u_xlat0.x = (u_xlatb2.x) ? u_xlat4 : u_xlat0.x;
                svTarget0.w = u_xlat0.x;
                svTarget0.xyz = _OutlineColor.xyz;
                return svTarget0;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Cull Off
            ZWrite Off
            ZTest Always
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float2 _BlurDirection;
            float4 _MainTex_TexelSize;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float4 ImmCB_0[9];
                float2 u_xlat0;
                float4 u_xlat1;
                float4 u_xlat16_1;
                int u_xlati2;
                float4 u_xlat16_3;
                bool u_xlatb6;
                float2 u_xlat8;
            ImmCB_0[0] = float4(0.0, 0.0204001982, 0.0, 0.0);
            ImmCB_0[1] = float4(0.0, 0.0577929579, 0.0, 0.0);
            ImmCB_0[2] = float4(0.0, 0.121591687, 0.0, 0.0);
            ImmCB_0[3] = float4(0.0, 0.189985856, 0.0, 0.0);
            ImmCB_0[4] = float4(1.0, 0.220458597, 0.0, 0.0);
            ImmCB_0[5] = float4(0.0, 0.189985856, 0.0, 0.0);
            ImmCB_0[6] = float4(0.0, 0.121591687, 0.0, 0.0);
            ImmCB_0[7] = float4(0.0, 0.0577929579, 0.0, 0.0);
            ImmCB_0[8] = float4(0.0, 0.0204001982, 0.0, 0.0);
                u_xlat0.xy = _BlurDirection.xy * _MainTex_TexelSize.xy;
                u_xlat0.xy = (-u_xlat0.xy) * float2(4.0, 4.0) + input.vs_TEXCOORD0.xy;
                u_xlat8.xy = u_xlat0.xy;
                u_xlat16_1.x = ((float)(0.0));
                u_xlat16_1.y = ((float)(0.0));
                u_xlat16_1.z = ((float)(0.0));
                u_xlat16_1.w = ((float)(0.0));
                u_xlati2 = 0;
                while(true){
                    u_xlatb6 = u_xlati2>=9;
                    if(u_xlatb6){break;}
                    u_xlat16_3 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat8.xy);
                    u_xlat1 = u_xlat16_3 * ImmCB_0[u_xlati2].xyyx + u_xlat16_1;
                    u_xlat8.xy = _MainTex_TexelSize.xy * _BlurDirection.xy + u_xlat8.xy;
                    u_xlati2 = u_xlati2 + 1;
                    u_xlat16_1 = u_xlat1;
                }
                svTarget0 = u_xlat16_1;
                return svTarget0;
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "RenderType" = "Opaque" }
            Cull Off
            ZWrite Off
            ZTest Always
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }
            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }

            float4 _MainTex_TexelSize;

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 in_POSITION0 : POSITION;
                float4 in_TEXCOORD0 : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 vs_TEXCOORD0 : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float4 u_xlat0;
                float4 u_xlat1;
                u_xlat0 = input.in_POSITION0.yyyy * _col(UNITY_MATRIX_M, 1);
                u_xlat0 = _col(UNITY_MATRIX_M, 0) * input.in_POSITION0.xxxx + u_xlat0;
                u_xlat0 = _col(UNITY_MATRIX_M, 2) * input.in_POSITION0.zzzz + u_xlat0;
                u_xlat0 = u_xlat0 + _col(UNITY_MATRIX_M, 3);
                u_xlat1 = u_xlat0.yyyy * _col(UNITY_MATRIX_VP, 1);
                u_xlat1 = _col(UNITY_MATRIX_VP, 0) * u_xlat0.xxxx + u_xlat1;
                u_xlat1 = _col(UNITY_MATRIX_VP, 2) * u_xlat0.zzzz + u_xlat1;
                output.positionCS = _col(UNITY_MATRIX_VP, 3) * u_xlat0.wwww + u_xlat1;
                output.vs_TEXCOORD0.xy = input.in_TEXCOORD0.xy;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 svTarget0 = float4(0, 0, 0, 1);
                float4 u_xlat16_0;
                float4 u_xlat1;
                bool u_xlatb1;
                float4 u_xlat2;
                float2 u_xlat4;
                bool u_xlatb4;
                bool u_xlatb7;
                u_xlat16_0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.vs_TEXCOORD0.xy);
                u_xlatb1 = u_xlat16_0.x==0.0;
                if(u_xlatb1){
                    u_xlat1.x = 0.0;
                    u_xlat1.yzw = u_xlat16_0.yzw;
                    svTarget0 = u_xlat1;
                    return svTarget0;
                }
                u_xlat1.xy = input.vs_TEXCOORD0.xy + (-_MainTex_TexelSize.xy);
                u_xlat1.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat1.xy).x;
                u_xlatb4 = u_xlat1.x!=0.0;
                u_xlat1.x = (-u_xlat16_0.x) + u_xlat1.x;
                u_xlatb1 = u_xlat1.x!=0.0;
                u_xlatb1 = u_xlatb1 && u_xlatb4;
                u_xlat2 = _MainTex_TexelSize.xyxy * float4(0.0, -1.0, 1.0, -1.0) + input.vs_TEXCOORD0.xyxy;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat2.xy).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat2.zw).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat2 = _MainTex_TexelSize.xyxy * float4(-1.0, 0.0, 1.0, 0.0) + input.vs_TEXCOORD0.xyxy;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat2.xy).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat2.zw).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat2 = _MainTex_TexelSize.xyxy * float4(-1.0, 1.0, 0.0, 1.0) + input.vs_TEXCOORD0.xyxy;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat2.xy).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat2.zw).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat4.xy = input.vs_TEXCOORD0.xy + _MainTex_TexelSize.xy;
                u_xlat4.x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, u_xlat4.xy).x;
                u_xlatb7 = u_xlat4.x!=0.0;
                u_xlat4.x = (-u_xlat16_0.x) + u_xlat4.x;
                u_xlatb4 = u_xlat4.x!=0.0;
                u_xlatb4 = u_xlatb4 && u_xlatb7;
                u_xlatb1 = u_xlatb4 || u_xlatb1;
                u_xlat16_0.w = (u_xlatb1) ? 0.0 : u_xlat16_0.w;
                svTarget0 = u_xlat16_0;
                return svTarget0;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
