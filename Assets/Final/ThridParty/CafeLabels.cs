using UnityEngine;

namespace LilacCafe
{
    public class CafeLabels : MonoBehaviour
    {
        public Transform[] targets;
        public string[] captions;
        public bool showLabels;
        Camera view;
        GUIStyle style;
        void Awake() { view=GetComponent<Camera>(); }
        void OnGUI() {
            var e=Event.current;
            if(e.type==EventType.KeyDown && e.keyCode==KeyCode.L) { showLabels=!showLabels; e.Use(); }
            if(!showLabels || !view || targets==null || captions==null) return;
            if(style==null) {
                style=new GUIStyle(GUI.skin.box) {fontSize=15,alignment=TextAnchor.MiddleCenter};
                style.normal.textColor=Color.white;
            }
            for(int i=0;i<Mathf.Min(targets.Length,captions.Length);i++) {
                if(!targets[i]) continue;
                var p=view.WorldToViewportPoint(targets[i].position);
                if(p.z<=0 || p.x<0 || p.x>1 || p.y<0 || p.y>1) continue;
                var size=style.CalcSize(new GUIContent(captions[i]))+new Vector2(12,4);
                GUI.Box(new Rect(Mathf.Clamp(p.x*Screen.width-size.x/2,0,Mathf.Max(0,Screen.width-size.x)),(1-p.y)*Screen.height-size.y,size.x,size.y),captions[i],style);
            }
        }
    }
}
