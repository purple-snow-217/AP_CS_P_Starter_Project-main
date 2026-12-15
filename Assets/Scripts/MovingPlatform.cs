using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public bool moving = true;
    [SerializeField] List<Transform>movementnumbers = new List<Transform>();
    int currentpoint = 0;
    Transform target;
    int speed = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = movementnumbers[currentpoint];
    }

    // Update is called once per frame
    void Update()
    {
            target = movementnumbers[currentpoint];
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, movementnumbers[currentpoint].position) <0.001f)
            {
                currentpoint++;
                if (currentpoint >= movementnumbers.Count)
                {
                    currentpoint = 0;
                }
            }
    }
}
