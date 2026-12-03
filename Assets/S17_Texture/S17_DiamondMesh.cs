using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class S17_DiamondMesh : MonoBehaviour
{
    void OnEnable()
    {
        GenerateMesh();        
    }

    void GenerateMesh()
    {
        
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(0f, 0f, 0f),     // 0 (정육면체 0번, 허리띠)
            new Vector3(1f, 0f, 0f),     // 1 (정육면체 1번, 허리띠)
            new Vector3(1f, 0f, 1f),     // 2 (정육면체 5번, 허리띠)
            new Vector3(0f, 0f, 1f),     // 3 (정육면체 4번, 허리띠)
            new Vector3(0.5f, 1f, 0.5f),  // 4 (새 정점, 윗꼭짓점)
            new Vector3(0.5f, -1f, 0.5f), // 5 (새 정점, 아랫꼭짓점)
        };

        // TODO: 위쪽 삼각형 4개(정점 4 + 허리띠 인접 두 점)와
        //       아래쪽 삼각형 4개(정점 5 + 허리띠 인접 두 점)를 채우세요.
        // 힌트: 허리띠는 0→1→2→3→(다시 0) 순서로 이어짐 
        // : 아래에서 위 방향으로 봤을 때 시계 방향
        int[] triangles = new int[]
        {
            // 위쪽 4면 (정점 4 사용)
            // 위에서 아래로 볼 때는 0->3->2->1이 시계방향이다
            4, 1, 0,
            4, 0, 3,
            4, 3, 2,
            4, 2, 1,
            // 아래쪽 4면 (정점 5 사용)
            0, 1, 5,
            3, 0, 5,
            2, 3, 5,
            1, 2, 5
        };

        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.uv = new Vector2[]
        {
            new Vector2(0f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(0f, 0.5f),
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 0f)
        };

        mesh.RecalculateNormals();

        
        mesh.name = "Diamond";
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;

    }
}

