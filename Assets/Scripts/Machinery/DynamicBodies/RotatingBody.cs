using UnityEngine;

public class RotatingBody : MonoBehaviour
{
    [SerializeField]
    private float _rotSpeed = 90f;

    private Rigidbody2D _rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _rb.MoveRotation(_rb.rotation + _rotSpeed * Time.deltaTime);
    }
}
