using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    int patrolspeed = 1;
    int chasespeed = 3;
    int patrolnumber = 0;
    bool seeplayer = false;
    [SerializeField] private List<Transform> targetTransforms = new List<Transform>();
    Transform target;
    Vector3 target_position;
    public void Start()
    {
        target = targetTransforms[patrolnumber];
        target_position = target.position;
    }

    public void Update()
    {
        if(seeplayer)
        {
            target_position = target.position;
            transform.position = Vector3.MoveTowards(transform.position, target_position, chasespeed * Time.deltaTime);
        } else {
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            seeplayer = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            seeplayer = false;
        }
    }

}