
using System;
using System.Data.Common;
using System.Runtime.Serialization;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    float speed = 4;
    float xdirection;
    float ydirection;
    float xvector;
    float yvector;
    [SerializeField]
    private Animator anim;
    private SpriteRenderer renderer;
    public float xposition = 0;
    public float yposition = 0;
    public GameObject attackbox;
    bool platforming = false;
    [SerializeField] float jumpforce = 7f;
    bool onground = true;
    Rigidbody2D rb;
    StatManager stats;
    int jumpsremaining = 1;
    bool touchingground = true;
    private void Start()
    {
        stats = FindAnyObjectByType<StatManager>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        renderer=GetComponentInChildren<SpriteRenderer>();
        Scene currentscene = SceneManager.GetActiveScene();
        if (currentscene.name == "Overworld")
        {
            platforming = false;
            rb.gravityScale=0;
        }
        else
        {
            platforming = true;
            rb.gravityScale=1;
        }
    }

        void changeCoins(int amount)
    {
        // coins += amount;
        stats.coins += amount;
        stats.checkcoins();
    }

        void changeHealth(int amount)
    {
        stats.health += amount;
        stats.checkhealth();
        if (stats.health <= 0)
        {
            print("you died");
            Destroy(gameObject);
        }
    }
        void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            changeCoins(1);
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("Spikes"))
        {
            changeHealth(-5);
            //move backward to not hit the spike next frame
            transform.position += new Vector3(-0.1f * xvector, -0.1f * yvector, 0);
        }
        else if (other.gameObject.CompareTag("Health potion"))
        {
            changeHealth(20);
            print ("You got a health potion!");
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("Projectile"))
        {
            changeHealth(-2);
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("Moving Platform"))
        {
            jumpsremaining = 1;
        }
        else if (other.gameObject.CompareTag("Ground"))
        {
            jumpsremaining = 1;
            touchingground = true;
            if (platforming == true)
            {
                yvector = 0;
            }
        }
        else if (other.gameObject.CompareTag("CaveEntrance")) 
        {
            SceneManager.LoadScene("Platformer");
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            touchingground = false;
        }
    }
    private void Update()
    {
        //get input
            xdirection = Input.GetAxisRaw("Horizontal");
            
            /* create a vector */
            xvector = xdirection*speed;
            // do the same for the y position
            ydirection = Input.GetAxisRaw("Vertical");
            yvector = ydirection*speed;
            updateAnimation();


        if (platforming == false) 
        {
            xposition += xvector;
            yposition += yvector;
            //move the player
             transform.position += new Vector3(xvector,yvector,0) *Time.deltaTime;
        }
        else
        {
            if(Input.GetKeyDown(KeyCode.UpArrow) && jumpsremaining >= 1 && onground)
            {
                yvector = jumpforce;
                rb.AddForceY(jumpforce, ForceMode2D.Impulse);
                jumpsremaining--;
            }
                //get input
            //move the player
            rb.linearVelocityX=xvector;
        }
        if (stats.locating) {
            stats.locating = false;
            print($"Set timer to {stats.teleportTimer}");
        }
        else if (stats.teleportTimer > 1) {
            stats.teleportTimer--;
            print($"Countdown to teleport: {stats.teleportTimer}");
        }
        else {
            print($"teleportTimer: {stats.teleportTimer}");
        }
        if (stats.teleportTimer == 1) {
            stats.teleportTimer = 0;
            print("No longer locating");
            transform.position = new Vector3(stats.xdestination, stats.ydestination, 0);
            print("Relocated to " + stats.xdestination + ", " + stats.ydestination + ".");
            print(transform.position);
        }
    }
    
    void updateAnimation()
    {
        bool ismoving = xvector != 0||yvector != 0;
        anim.SetBool("IsWalking", ismoving);
        if (yvector < 0)
        {
            //down
            anim.SetInteger("WalkDir", 2);
            attackbox.transform.position = transform.position + new Vector3(0, 0, 0);
        }
        else if (yvector > 0)
        {
            //up
            anim.SetInteger("WalkDir", 0);
            attackbox.transform.position = transform.position + new Vector3(0, 1, 0);
        }
        else if (xvector < 0)
        {
            //left
            anim.SetInteger("WalkDir", -1);
            attackbox.transform.position = transform.position + new Vector3(-0.5f, 0.5f, 0);
        }
        else if (xvector > 0)
        {
            //right
            anim.SetInteger("WalkDir", 1);
            attackbox.transform.position = transform.position + new Vector3(0.5f, 0.5f, 0);
        }
    }
   
}