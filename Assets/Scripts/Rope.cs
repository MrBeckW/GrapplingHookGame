using System.Collections.Generic;
using UnityEngine;

public class Rope : MonoBehaviour
{
    [SerializeField]
    private int _segmentCount = 16;

    [SerializeField]
    private float _segmentHeight = 0.2f;

    [SerializeField]
    private Vector2 _segmentDir = Vector2.down;

    private LineRenderer _line;

    private Rigidbody2D _baseRB;

    private Transform[] _segments;

    [SerializeField]
    private GameObject _segment;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        GenerateRope();
        _baseRB = GetComponent<Rigidbody2D>();
        _line = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    private void Update()
    {
        DrawRope();
    }

    private void DrawRope()
    {
        Vector3[] _segmentPoints = new Vector3[_segmentCount];
        _segmentPoints[0] = transform.position;

        for (int i = 1; i <= _segmentCount; i++)
            _segmentPoints[i] = _segments[i - 1].position;

        _line.SetPositions(_segmentPoints);
    }

    private void GenerateRope()
    {
        _segments = new Transform[_segmentCount];
        GameObject prevSegment = GenerateSegment(0);
        prevSegment.GetComponent<HingeJoint2D>().connectedBody = _baseRB;
        _segments[0] = prevSegment.transform;

        for (int i = 1; i < _segmentCount; i++)
        {
            GameObject newSegment = GenerateSegment(i);
            HingeJoint2D hinge = newSegment.GetComponent<HingeJoint2D>();
            hinge.connectedBody = prevSegment.GetComponent<Rigidbody2D>();
            _segments[i] = newSegment.transform;
            prevSegment = newSegment;
        }
    }

    private GameObject GenerateSegment(int index)
    {
        GameObject clone = Instantiate(_segment);
        clone.transform.position = GetSegmentPos(index);
        clone.transform.parent = transform;
        return clone;
    }

    private Vector3 GetSegmentPos(int index) => transform.position + (Vector3)_segmentDir * _segmentHeight * index;

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, GetSegmentPos(_segmentCount));
    }
}
