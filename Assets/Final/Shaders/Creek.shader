Shader "LilacCafe/Creek" {
Properties { _BaseColor("Water",Color)=(.3,.7,.7,1) }
SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _BaseColor;
CBUFFER_END
struct In {float4 p:POSITION;};
struct Out {float4 p:SV_POSITION;float3 w:TEXCOORD0;};
Out vert(In i){Out o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);return o;}
half4 frag(Out i):SV_Target {
 float phase=i.w.z*13+2*sin(i.w.x*5+i.w.z*1.4)-_Time.y*1.7;
 float glint=smoothstep(.88,1,sin(phase))*smoothstep(.1,.95,sin(i.w.x*7-i.w.z*2));
 return half4(lerp(_BaseColor.rgb,half3(.85,.98,.91),glint*.42),1);
}
ENDHLSL
} } }
