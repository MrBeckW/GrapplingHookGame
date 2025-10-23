using UnityEngine;

public class BoxCutter : BaseEnemy
{
    // Update is called once per frame
    void Update()
    {
        RaycastHit2D groundResults = Physics2D.BoxCast((Vector2)transform.position + GroundCheckOffset, GroundCheckSize, transform.eulerAngles.z, Vector2.zero, 0f, GroundLayer);
        
        if (groundResults.collider)
        {
            if (SpottedPlyr)
            {
                Vector2 plyrDisp = Player.transform.position - transform.position;
                float plyrDist = plyrDisp.magnitude;
                float plyrAngle = Mathf.Atan2(plyrDisp.y, plyrDisp.x);

                RB.linearVelocity = new Vector2(plyrDist * Mathf.Cos(plyrAngle), plyrDist * Mathf.Sin(plyrAngle));
            }
        }
    }
}
