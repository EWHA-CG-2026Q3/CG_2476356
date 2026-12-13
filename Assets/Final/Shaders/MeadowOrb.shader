Shader "LilacCafe/Meadow Orbs" {
 Properties {
 _Pink("Resting pink",Color)=(1,.43,.67,1)
 _Gold("Nearby yellow",Color)=(1,.90,.025,1)
 _Near("Full glow radius (m)",Range(.1,4))=1.25
 _Far("Glow begins (m)",Range(.2,8))=3
 _Intensity("Yellow emission",Range(0,5))=1.35
 }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass { Tags {"LightMode"="UniversalForwardOnly"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half4 _Pink, _Gold;
 float _Near, _Far, _Intensity;
 CBUFFER_END
 struct App { float4 vertex:POSITION; float3 normal:NORMAL; float2 flowerCenter:TEXCOORD1; };
 struct Vary { float4 position:SV_POSITION; half3 normal:TEXCOORD0; half glow:TEXCOORD1; half fog:TEXCOORD2; };
 Vary vert(App v) {
  Vary o;
  o.position=TransformObjectToHClip(v.vertex.xyz);
  o.normal=TransformObjectToWorldNormal(v.normal);
  float3 center=TransformObjectToWorld(float3(v.flowerCenter.x,0,v.flowerCenter.y));
  float distanceOnGround=distance(_WorldSpaceCameraPos.xz,center.xz);
  o.glow=1-smoothstep(_Near,max(_Near+.05,_Far),distanceOnGround);
  o.fog=ComputeFogFactor(o.position.z); return o;
 }
 half4 frag(Vary i):SV_Target {
  Light sun=GetMainLight();
  half light=saturate(dot(normalize(i.normal),sun.direction)*.5+.5);
  half3 surface=lerp(_Pink.rgb,_Gold.rgb,i.glow)*(.38+.62*light*sun.color);
  return half4(MixFog(surface+_Gold.rgb*i.glow*_Intensity,i.fog),1);
 }
 ENDHLSL
 } } }
