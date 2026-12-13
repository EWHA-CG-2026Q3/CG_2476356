Shader "LilacCafe/Petal" {
 Properties { _BaseColor("Color",Color)=(1,1,1,1) _Glow("Glow",Range(0,3))=0 }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass { Tags {"LightMode"="UniversalForwardOnly"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half4 _BaseColor;
 half _Glow;
 CBUFFER_END
 struct Input { float4 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; };
 struct Output { float4 pos:SV_POSITION; half3 normal:TEXCOORD0; float3 world:TEXCOORD1; float2 uv:TEXCOORD2; };
 Output vert(Input v) { Output o; o.world=TransformObjectToWorld(v.pos.xyz); o.pos=TransformWorldToHClip(o.world); o.normal=TransformObjectToWorldNormal(v.normal); o.uv=v.uv; return o; }
 half4 frag(Output i):SV_Target { half3 N=normalize(i.normal); Light L=GetMainLight(); half band=smoothstep(0.28,0.34,dot(N,L.direction)); half rim=pow(1-saturate(dot(N,GetWorldSpaceNormalizeViewDir(i.world))),2); half3 c=_BaseColor.rgb*(0.45+0.65*band*L.color)+(_Glow+0.14)*rim*half3(1,0.68,0.94)+_Glow*0.22*_BaseColor.rgb; return half4(c,1); }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 } }
