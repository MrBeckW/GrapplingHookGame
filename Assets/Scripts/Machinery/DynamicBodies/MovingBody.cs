using UnityEngine;
using System.Collections.Generic;

public class MovingBody : MonoBehaviour
{
    [SerializeField]
    private bool _reverse = false;

    private int _curStep = 1;

    private int _curTarget = 1;

    private float _curProgress = 0f;

    private float _curDistTo = 0f;

    [SerializeField]
    private float _speed = 4f;

    [SerializeField]
    private Vector2[] _targets;

    private Rigidbody2D _rb;

    private List<Rigidbody2D> _riders = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        UpdateDist();
    }

    private void FixedUpdate()
    {
        _curProgress = Mathf.Clamp(_curProgress + _speed * Time.fixedDeltaTime, 0f, _curDistTo);
        Vector2 newPos = Vector2.Lerp(_targets[_curTarget - _curStep], _targets[_curTarget], _curProgress / _curDistTo);
        Vector2 moveAmount = newPos - (Vector2)transform.position;
        _rb.MovePosition(newPos);

        for (int i = 0; i < _riders.Count; i++)
        {
            _riders[i].MovePosition((Vector2)_riders[i].transform.position + moveAmount);
        }

        if (_curProgress >= _curDistTo)
        {
            _curTarget += _curStep;
            _curProgress = 0f;

            if (_curTarget >= _targets.Length || _curTarget < 0)
            {
                if (_reverse)
                {
                    _curStep *= -1;
                    _curTarget += _curStep * 2;
                }
                else
                {
                    transform.position = _targets[0];
                    _curTarget = 1;
                }
            }

            UpdateDist();
        }
    }

    private void UpdateDist() => _curDistTo = Vector2.Distance(_targets[_curTarget - _curStep], _targets[_curTarget]);

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

        if (rb)
            _riders.Add(rb);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

        if (rb)
            _riders.Remove(rb);
    }
}
