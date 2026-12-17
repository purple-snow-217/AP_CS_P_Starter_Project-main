using UnityEngine;
using UnityEngine.SceneManagement;

public class CaveExit : MonoBehaviour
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
        stats.locating = true;
        stats.xdestination = xdestination;
        stats.ydestination = ydestination;
        stats.teleportTimer = 100;
        print($"Destinations: ({xdestination}, {ydestination}");
        print("Now locating");

        SceneManager.LoadScene("Overworld");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
