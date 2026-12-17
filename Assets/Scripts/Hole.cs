using UnityEngine;
using UnityEngine.SceneManagement;

public class Hole : MonoBehaviour
{
    [SerializeField] int xdestination;
    [SerializeField] int ydestination;
    StatManager stats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stats = FindAnyObjectByType<StatManager>();
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        print($"Hole collided with {other}");
        if (other.CompareTag("Player")) {
            stats.locating = true;
            stats.teleportTimer = 100;
            stats.xdestination = xdestination;
            stats.ydestination = ydestination;
            print($"Destinations: ({xdestination}, {ydestination})");
            print("Now locating");

            SceneManager.LoadScene("Platformer");
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
