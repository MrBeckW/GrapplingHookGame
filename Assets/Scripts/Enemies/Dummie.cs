using UnityEngine;

public class Dummie : CubieEnemy
{
    protected override void Chase()
    {
        base.Chase();

        Vector2 disp = Player.transform.position - transform.position;

        if (Mathf.Abs(disp.x) > 0.1f)
        {
            _moveDir = Mathf.Ceil(Mathf.Clamp(disp.x, -1f, 1f));
            _curMoveSpeed = SprintSpeed;
        }
        else
            _curMoveSpeed = 0f;
        
        RaycastHit2D groundResults = SurfaceCheck(GroundCheckOffset, GroundCheckSize);
        
        if (groundResults.collider)
        {
            _curMoveWeight = GroundMoveWeight;

            if (Mathf.Abs(disp.x) <= 1.5f && disp.y > 0f)
                Jump(disp.y + 0.1f);
        }
        else
            _curMoveWeight = AirMoveWeight;
    }
}
