using UnityEngine;
using UnityEngine.SceneManagement;

public class Hole : MonoBehaviour
{
    [SerializeField] int xdestination;
    [SerializeField] int ydestination;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    void OnTriggerEnter2D(Collider2D other) 
    {
        SceneManager.LoadScene("Platformer");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
