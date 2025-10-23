using UnityEngine;

#if UNITY_EDITOR
public class LocalLineEditor : MonoBehaviour
{
    [SerializeField]
    private Vector2[] points;

    private void OnValidate()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        EdgeCollider2D edge = GetComponent<EdgeCollider2D>();

        if (line && points != null)
        {
            line.positionCount = points.Length;
            Vector3[] points3D = new Vector3[points.Length];

            for (int i = 0; i < points.Length; i++)
                points3D[i] = (Vector3)points[i];

            line.SetPositions(points3D);

            if (edge)
                edge.points = points;
        }
        else
        {
            line.positionCount = 0;

            if (edge)
                edge.points = new Vector2[0];
        }
    }
}
#endif
