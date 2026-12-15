using System;
using System.Collections.Generic;
using UnityEngine;

public class StatManager : MonoBehaviour
{
    public int health = 1000;
    public int coins = 0;
    public static StatManager original;
    public int xdestination = 0;
    public int ydestination = 0;
    public bool locating = false;
    
    List<bool> coinscollected = new List<bool>();
    
    //StatManager.coinscollected = [false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false];
    public Array keyscollected;
    void Awake()
    {
        if (original != null && original != this)
        {
            Destroy(gameObject);
            return;
        }
        original = this;
        DontDestroyOnLoad(gameObject);
    }
    // Create a function here that keeps track of coins and health, this should be public
    public void checkcoins()
    {
        if (coins == 1)
        {
            print("You got a coin! These are currently useless but may be fun to collect. Try to get some more!");
        } else if (coins == 5)
        {
            print("You got your 5th coin. There are 15 coins in total in the overworld.");
        } else {
            print("You got a coin! You have " + coins + " coins.");
        }
    }
    public void checkhealth()
    {
        print("You have " + health + " health remaining.");
    }
}
