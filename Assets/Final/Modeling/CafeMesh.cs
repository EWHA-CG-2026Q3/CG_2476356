using System.Collections.Generic;
using UnityEngine;

namespace LilacCafe
{
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class CafeMesh : MonoBehaviour
    {
        public enum Shape { Shelf, Wheel, Cake, Page, Creek }
        public Shape shape;
        [Range(4, 48)] public int divisions = 16;
        [Range(0, 1)] public float pagePhase;
        public float turnOffset;
        Mesh mesh;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly List<int> indices = new List<int>();
        bool dirty;
        void OnValidate() { dirty = true; }
        void OnEnable() { dirty = true; }
        void OnDisable() {
            if (!mesh) return;
            GetComponent<MeshFilter>().sharedMesh = null;
            if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh);
        }
        void Update() {
            if (Application.isPlaying && shape == Shape.Page) {
                pagePhase = Mathf.Clamp01(Mathf.Repeat(Time.time * .48f - turnOffset, 1.6f));
                dirty = true;
            }
            if (dirty) Rebuild();
        }
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) {
            int k = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            uv.Add(Vector2.zero); uv.Add(Vector2.right); uv.Add(Vector2.one); uv.Add(Vector2.up);
            indices.Add(k); indices.Add(k+1); indices.Add(k+2);
            indices.Add(k); indices.Add(k+2); indices.Add(k+3);
        }
        void Board(Vector3 center, Vector3 size) {
            Vector3 x = Vector3.right * size.x / 2, y = Vector3.up * size.y / 2, z = Vector3.forward * size.z / 2;
            Quad(center-x-y-z, center-x+y-z, center+x+y-z, center+x-y-z);
            Quad(center+x-y+z, center+x+y+z, center-x+y+z, center-x-y+z);
            Quad(center-x+y-z, center-x+y+z, center+x+y+z, center+x+y-z);
            Quad(center-x-y+z, center-x-y-z, center+x-y-z, center+x-y+z);
            Quad(center-x-y+z, center-x+y+z, center-x+y-z, center-x-y-z);
            Quad(center+x-y-z, center+x+y-z, center+x+y+z, center+x-y+z);
        }
        Vector3 CakeEdge(float t) {
            float x = (t-.5f)*.54f;
            float bite = Mathf.Sqrt(Mathf.Max(0, .095f*.095f - (x-.075f)*(x-.075f)));
            return new Vector3(x, 0, -.16f + bite);
        }
        Vector3 Sheet(float u, float v) {
            float angle = Mathf.PI * (pagePhase + .24f * Mathf.Sin(Mathf.PI*pagePhase)*u);
            return new Vector3(.49f*u*Mathf.Cos(angle), .49f*u*Mathf.Sin(angle) + .022f*Mathf.Sin(Mathf.PI*u), (v-.5f)*.65f);
        }
        static Vector3 Bank(float t, float side) {
            float z = -16+32*t;
            return new Vector3(3.25f + .65f*Mathf.Sin(z*.48f) + side*(.64f+.12f*Mathf.Cos(z)), 0, z);
        }
        public void Rebuild() {
            dirty = false;
            if (!mesh) {
                mesh = new Mesh { name = shape.ToString(), hideFlags = HideFlags.DontSave };
                GetComponent<MeshFilter>().sharedMesh = mesh;
            }
            mesh.Clear(); vertices.Clear(); uv.Clear(); indices.Clear();
            int count = Mathf.Clamp(divisions, 4, 48);
            if (shape == Shape.Shelf) {
                for (int i=0; i<count; i++) Board(new Vector3(0,.12f+i*.53f,0), new Vector3(2.42f,.07f,.48f));
                float height = .2f+(count-1)*.53f;
                foreach (float x in new[]{-1.23f,1.23f}) Board(new Vector3(x,height/2,0),new Vector3(.09f,height,.52f));
            } else for (int i=0; i<count; i++) {
                float a = (float)i/count, b = (float)(i+1)/count;
                if (shape == Shape.Page) {
                    Quad(Sheet(a,0),Sheet(a,1),Sheet(b,1),Sheet(b,0));
                    Quad(Sheet(b,0),Sheet(b,1),Sheet(a,1),Sheet(a,0));
                    int start=uv.Count-8;
                    for(int k=0;k<8;k++) {
                        bool right=k==2 || k==3 || k==4 || k==5;
                        uv[start+k]=new Vector2(right?b:a,(k==1 || k==2 || k==5 || k==6)?1:0);
                    }
                } else if (shape == Shape.Creek) Quad(Bank(a,-1),Bank(b,-1),Bank(b,1),Bank(a,1));
                else if (shape == Shape.Wheel) {
                    Vector3 p = new Vector3(Mathf.Cos(2*Mathf.PI*a),Mathf.Sin(2*Mathf.PI*a),0);
                    Vector3 q = new Vector3(Mathf.Cos(2*Mathf.PI*b),Mathf.Sin(2*Mathf.PI*b),0);
                    Vector3 depth = Vector3.forward*.034f;
                    Quad(.15f*p-depth,.15f*q-depth,.15f*q+depth,.15f*p+depth);
                    Quad(.075f*q-depth,.075f*p-depth,.075f*p+depth,.075f*q+depth);
                    Quad(.075f*p+depth,.15f*p+depth,.15f*q+depth,.075f*q+depth);
                    Quad(.075f*q-depth,.15f*q-depth,.15f*p-depth,.075f*p-depth);
                } else {
                    Vector3 p=CakeEdge(a), q=CakeEdge(b), r=new Vector3(p.x,0,.16f), s=new Vector3(q.x,0,.16f);
                    Vector3 h=Vector3.up*.17f;
                    Quad(p+h,r+h,s+h,q+h); Quad(q,s,r,p);
                    Quad(p,p+h,q+h,q); Quad(s,s+h,r+h,r);
                    if(i==0) Quad(r,r+h,p+h,p);
                    if(i==count-1) Quad(q,q+h,s+h,s);
                    // Continuous planar coordinates across the strips; separate vertices keep icing edges sharp.
                    for(int j=uv.Count-(i==0 || i==count-1 ? 20:16);j<uv.Count;j++) {
                        Vector3 v=vertices[j];
                        int face=(j-(vertices.Count-(i==0 || i==count-1 ? 20:16)))/4;
                        uv[j]=face<2 ? new Vector2(v.x/.54f+.5f,v.z/.32f+.5f) :
                            new Vector2(face==4 ? v.z/.32f+.5f : v.x/.54f+.5f,v.y/.17f);
                    }
                }
            }
            mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
        }
    }
}
