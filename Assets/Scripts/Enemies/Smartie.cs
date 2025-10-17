using UnityEngine;

public class Smartie : CubieEnemy
{
    protected override void Chase()
    {
        base.Chase();
        
        Vector2 disp = Player.transform.position - transform.position;
        RaycastHit2D ledgeResults = SurfaceCheck(LedgeCheckOffset, LedgeCheckSize);
        
        if (ledgeResults.collider && Mathf.Abs(disp.x) > 0.1f)
        {
            _moveDir = Mathf.Ceil(Mathf.Clamp(disp.x, -1f, 1f));
            _targVel = SprintSpeed * _moveDir;
        }
        else
            _targVel = 0f;

        RaycastHit2D groundResults = SurfaceCheck(GroundCheckOffset, GroundCheckSize);

        if (groundResults.collider)
        {
            _curMoveWeight = GroundMoveWeight;

            if (Mathf.Abs(disp.x) <= 1.5f && disp.y >= 0f)
                Jump(disp.y);
        }
        else
            _curMoveWeight = AirMoveWeight;
    }
}
