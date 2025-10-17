using UnityEngine;
using static UnityEditor.PlayerSettings;

public abstract class BaseEnemy : MonoBehaviour
{
    private bool _spottedPlyr = false;
    protected bool SpottedPlyr { get => _spottedPlyr; }
    
    [SerializeField]
    private float _maxJumpHeight = 8f;
    protected float MaxJumpHeight { get => _maxJumpHeight; }

    private Collider2D _player;
    protected Collider2D Player { get => _player; }

    [SerializeField]
    private Vector2 _groundCheckOffset = Vector2.zero;
    protected Vector2 GroundCheckOffset { get => _groundCheckOffset; }

    [SerializeField]
    private Vector2 _groundCheckSize = Vector2.one;
    protected Vector2 GroundCheckSize { get => _groundCheckSize; }

    [SerializeField]
    private LayerMask _groundLayer;
    protected LayerMask GroundLayer { get => _groundLayer; }

    private Rigidbody2D _rb;
    protected Rigidbody2D RB { get => _rb; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _player = PlayerHealth.CurPlayer.GetComponent<Collider2D>();
    }

    protected void Jump(float height, float angle = 0f)
    {
        float jumpMag = Mathf.Sqrt(2f * 9.8f * Mathf.Clamp(height, 0f, _maxJumpHeight));
        _rb.linearVelocity = new Vector2(jumpMag * Mathf.Cos(angle), jumpMag * Mathf.Sin(angle));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _spottedPlyr = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _spottedPlyr = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + (Vector3)GroundCheckOffset, GroundCheckSize);
    }
}
