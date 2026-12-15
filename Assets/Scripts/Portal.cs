using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] public int xdestination = 0;
    [SerializeField] public int ydestination = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            other.transform.position = new Vector3(xdestination, ydestination, 0);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
