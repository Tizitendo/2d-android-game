using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Border : MonoBehaviour
{
    public Spawner spawner;
    public int BorderPos;
    private int Level = 1, timer = -1;
    Rigidbody2D Player;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>();
        transform.position = new Vector3Int(BorderPos, 0, 0);
        InvokeRepeating("Timer", 1f, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            Player.velocity = new Vector3(Math.Sign(-Player.position.x) * 50, Player.velocity.y + 30, 0);
            spawner.Credits += spawner.Level * 30;
            timer = 5;
        }
    }

    void Timer()
    {
        timer -= 1;
        if(timer == 0)
        {
            Level += 1;
        }
        transform.position = new Vector3Int(BorderPos * Level, (int)(Player.gameObject.transform.position.y / 25) * 25 , 0);
    }
}
