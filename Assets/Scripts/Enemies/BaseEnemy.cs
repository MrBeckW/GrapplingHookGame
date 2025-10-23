using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
    private bool _spottedPlyr = false;
    protected bool SpottedPlyr { get => _spottedPlyr; }

    private float _curHealth;

    [SerializeField]
    private float _spotRadius = 16f;

    [SerializeField]
    private float _maxHealth = 25f;

    [SerializeField]
    private float _lethalImpactMag = 8f;

    [SerializeField]
    private float _impactDamageScalar = 1f;

    [SerializeField]
    private Collider2D _player;
    protected Collider2D Player { get => _player; }

    [SerializeField]
    private Vector2 _groundCheckOffset = Vector2.zero;
    protected Vector2 GroundCheckOffset { get => _groundCheckOffset; }

    [SerializeField]
    private Vector2 _groundCheckSize = Vector2.one;
    protected Vector2 GroundCheckSize { get => _groundCheckSize; }

    private Vector2 _prevVel = Vector2.zero;

    [SerializeField]
    private LayerMask _groundLayer;
    protected LayerMask GroundLayer { get => _groundLayer; }

    private Rigidbody2D _rb;
    protected Rigidbody2D RB { get => _rb; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _curHealth = _maxHealth;
        _rb = GetComponent<Rigidbody2D>();

        if (!_player)
            _player = PlayerHealth.CurPlayer.GetComponent<Collider2D>();
    }

    protected virtual void Update()
    {
        _spottedPlyr = Vector2.Distance(transform.position, _player.transform.position) <= _spotRadius;
    }

    private void FixedUpdate()
    {
        _prevVel = _rb.linearVelocity;
    }

    public void AddHealth(float amount)
    {
        _curHealth = Mathf.Clamp(_curHealth + amount, 0f, _maxHealth);
        
        if (_curHealth == 0f)
        {
            GrappleHook hook = transform.GetComponentInChildren<GrappleHook>();

            if (hook)
                hook.transform.parent = null;

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _spottedPlyr = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _spottedPlyr = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float impactMag = _prevVel.magnitude;
        GrappleHook hook = collision.gameObject.GetComponent<GrappleHook>();
        
        if (!hook && impactMag >= _lethalImpactMag)
            AddHealth(-(impactMag - _lethalImpactMag) * _impactDamageScalar);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + (Vector3)GroundCheckOffset, GroundCheckSize);
    }

    public virtual void Hook()
    {

    }

    public virtual void Unhook()
    {

    }
}
