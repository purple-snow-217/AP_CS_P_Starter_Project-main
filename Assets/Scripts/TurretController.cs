using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.Mathematics;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    private bool inRange = false;
    private float cooldown = 0f;
    private float maxCoolDown = 1.5f;
    [SerializeField] private GameObject projectile_prefab;
    [SerializeField] Transform spawnpoint;
    Transform target;
    private void Start()
    {
       
    }

    void Shoot()
    {
        print("shoot at player");
        cooldown = maxCoolDown;
        GameObject fireball = Instantiate(projectile_prefab, spawnpoint.position, quaternion.identity);
        Turret_Projectile projectile_script = fireball.GetComponent<Turret_Projectile>();
        projectile_script.target = target;
    }
    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (inRange)
        {
            if (cooldown <= 0)
            {
                Shoot();
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = true;
            print("player is now in range");
            target = other.transform;
            
        }
    }    
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = false;
            print("player is now out of range");
            target = null;
        }
    }
}