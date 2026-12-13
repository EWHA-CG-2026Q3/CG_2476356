using UnityEngine;

namespace LilacCafe
{
    public class CafeTour : MonoBehaviour
    {
        public Transform[] stops, looks;
        [Min(5)] public float seconds=35;
        static Vector3 Curve(Transform[] points,int i,float t) {
            int n=points.Length;
            Vector3 a=points[(i+n-1)%n].position,b=points[i].position,c=points[(i+1)%n].position,d=points[(i+2)%n].position;
            return .5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t);
        }
        void LateUpdate() {
            if(stops==null || looks==null || stops.Length<4 || looks.Length!=stops.Length) return;
            float u=Mathf.Repeat(Time.time/Mathf.Max(5,seconds),1)*stops.Length;
            int i=Mathf.FloorToInt(u);
            transform.position=Curve(stops,i,u-i);
            transform.LookAt(Curve(looks,i,u-i));
        }
    }
}
