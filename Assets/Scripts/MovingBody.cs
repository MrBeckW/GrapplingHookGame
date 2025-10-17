using UnityEngine;

public class MovingBody : MonoBehaviour
{
    private int _curTarget = 0;

    [SerializeField]
    private float _speed = 4f;

    [SerializeField]
    private Vector2[] _targets;

    private Rigidbody2D _rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _rb.linearVelocity = Vector3.Normalize((Vector3)_targets[_curTarget] - transform.position) * _speed;
        
    }
}
