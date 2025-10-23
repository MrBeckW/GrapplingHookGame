using UnityEngine;
using System.Collections.Generic;

public class Conveyor : MonoBehaviour
{
    [SerializeField]
    private Vector2 _vel;

    private List<Rigidbody2D> _riders = new();

    // Update is called once per frame
    void FixedUpdate()
    {
        for (int i = 0; i < _riders.Count; i++)
            _riders[i].MovePosition((Vector2)_riders[i].transform.position + _vel * Time.fixedDeltaTime);
    }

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
