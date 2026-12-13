using UnityEngine;

namespace LilacCafe
{
    public class CafeMotion : MonoBehaviour
    {
        public enum Mode { Lantern, Butterfly, Flower }
        public Mode mode;
        public float phase;
        public Transform observer;
        Vector3 origin;
        Quaternion initial;
        MaterialPropertyBlock properties;
        Renderer surface;
        void Awake() {
            origin=transform.localPosition; initial=transform.localRotation;
            surface=GetComponent<Renderer>(); properties=new MaterialPropertyBlock();
        }
        void Update() {
            float t=Time.time+phase;
            if(mode==Mode.Flower) {
                if(!observer || !surface) return;
                float near=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1,5,Vector3.Distance(observer.position,transform.position)));
                surface.GetPropertyBlock(properties); properties.SetFloat("_Glow",near*2.2f);
                surface.SetPropertyBlock(properties); return;
            }
            bool lamp=mode==Mode.Lantern;
            Vector3 offset=new Vector3(lamp?.07f*Mathf.Sin(t):.55f*Mathf.Cos(t), (lamp?.13f:.23f)*Mathf.Sin(t*1.3f), lamp?0:.34f*Mathf.Sin(t));
            Quaternion tilt=Quaternion.Euler(0,lamp?0:30*Mathf.Cos(t), (lamp?7:18)*Mathf.Sin(t*1.1f));
            Matrix4x4 pose=Matrix4x4.TRS(origin+offset,initial*tilt,Vector3.one);
            transform.localPosition=pose.MultiplyPoint3x4(Vector3.zero);
            transform.localRotation=pose.rotation;
        }
    }
}
