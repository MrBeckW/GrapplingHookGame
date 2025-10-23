using UnityEngine;

public abstract class CubieEnemy : BaseEnemy
{
    private float _moveScalar = 1f;

    protected float _moveDir = 1f;

    protected float _curMoveSpeed = 4f;

    protected float _curMoveWeight = 8f;

    [Header("Movement Variables")]
    [SerializeField]
    private float _walkSpeed = 4f;
    protected float WalkSpeed { get => _walkSpeed; }

    [SerializeField]
    private float _sprintSpeed = 8f;
    protected float SprintSpeed { get => _sprintSpeed; }

    [SerializeField]
    private float _groundMoveWeight = 8f;
    protected float GroundMoveWeight { get => _groundMoveWeight; }

    [SerializeField]
    private float _airMoveWeight = 2f;
    protected float AirMoveWeight { get => _airMoveWeight; }

    [SerializeField]
    private float _maxJumpHeight = 8f;

    [Header("Collision Checks")]

    [SerializeField]
    private Vector2 _ledgeCheckOffset = Vector2.zero;
    protected Vector2 LedgeCheckOffset { get => _ledgeCheckOffset; }

    [SerializeField]
    private Vector2 _ledgeCheckSize = new Vector2(0.1f, 0.1f);
    protected Vector2 LedgeCheckSize { get => _ledgeCheckSize; }

    [SerializeField]
    private Vector2 _wallCheckOffset = Vector2.zero;
    protected Vector2 WallCheckOffset { get => _wallCheckOffset; }

    [SerializeField]
    private Vector2 _wallCheckSize = new Vector2(0.1f, 1f);
    protected Vector2 WallCheckSize { get => _wallCheckSize; }

    protected override void Update()
    {
        base.Update();

        if (SpottedPlyr)
            Chase();
        else
            Patrol();
        
        RB.linearVelocityX = Mathf.Lerp(RB.linearVelocityX, _curMoveSpeed * _moveDir * _moveScalar, _curMoveWeight * Time.deltaTime);
    }

    private void Patrol()
    {
        _curMoveSpeed = _walkSpeed;

        RaycastHit2D ledgeResults = SurfaceCheck(_ledgeCheckOffset, _ledgeCheckSize);
        RaycastHit2D wallResults = SurfaceCheck(_wallCheckOffset, _wallCheckSize);
        RaycastHit2D groundResults = SurfaceCheck(GroundCheckOffset, GroundCheckSize);
        
        if (groundResults.collider)
        {
            _curMoveWeight = _groundMoveWeight;

            if (!ledgeResults.collider || wallResults.collider)
                _moveDir *= -1f;
        }
        else
            _curMoveWeight = _airMoveWeight;
    }

    protected void Jump(float height)
    {
        RB.linearVelocityY = Mathf.Sqrt(2f * 9.8f * Mathf.Clamp(height, 0f, _maxJumpHeight));
    }

    protected virtual void Chase()
    { }

    protected RaycastHit2D SurfaceCheck(Vector2 offset, Vector2 size)
    {
        offset.x *= _moveDir;
        return Physics2D.BoxCast(transform.position + (Vector3)offset, size, 0f, Vector2.zero, 0f, GroundLayer);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + (Vector3)_ledgeCheckOffset, _ledgeCheckSize);
        Gizmos.DrawWireCube(transform.position + (Vector3)_wallCheckOffset, _wallCheckSize);

        Vector3 oppLedgeCheckOffset = (Vector3)_ledgeCheckOffset;
        oppLedgeCheckOffset.x *= -1f;
        Vector3 oppWallCheckOffset = (Vector3)_wallCheckOffset;
        oppWallCheckOffset.x *= -1f;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + oppLedgeCheckOffset, _ledgeCheckSize);
        Gizmos.DrawWireCube(transform.position + oppWallCheckOffset, _wallCheckSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + (Vector3)GroundCheckOffset, GroundCheckSize);
    }

    public override void Hook()
    {
        base.Hook();
        _moveScalar = 0.3f;
    }

    public override void Unhook()
    {
        base.Unhook();
        _moveScalar = 1f;
    }
}
