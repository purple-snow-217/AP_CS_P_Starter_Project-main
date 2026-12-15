using System.Threading;
using UnityEngine;

public class Turret_Projectile : MonoBehaviour
{
    float lifetimer = 10000;
    // timer is reduced by 1000 each second
    int movetimer = 0;
    public Transform target;
    Vector3 target_position;
    float speed = 5;
    float xvector;
    float yvector;
    float xdist;
    float ydist;
    float xratio;
    float yratio;
    private void Start()
    {
        if (target)
        {
            target_position = target.position;
        }
    }


    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target_position, speed * Time.deltaTime);
        lifetimer--;
        movetimer--;
        /*
        if (movetimer <= 0)
        { 
            target_position = target.position;
            xdist = target.position.x - transform.position.x;
            ydist = target.position.y - transform.position.y;
            xratio = xdist/Mathf.Abs((xdist+ydist));
            yratio = ydist/Mathf.Abs(ydist+xdist);
            xvector += speed*xratio;
            yvector += speed*yratio;
            movetimer = 500;
        }
        transform.position += new Vector3(xvector, yvector, 0);
        // Unfortunately I had to remove this part because there were
        // too many floating point errors occuring with the projectiles */
        if (transform.position == target_position)
        {
            Destroy(gameObject);
        }
        if (lifetimer <= 0)
        {
            Destroy(gameObject);
        }
    }
}
