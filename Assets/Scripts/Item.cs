using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    //public string Name;
    public int Rarity;
    private GameObject Player;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            CharacterController2D Controll = Player.GetComponent<CharacterController2D>();
            Controll.Inventory[this.gameObject.name] += 1;
            Controll.Items();
            Destroy(this.gameObject);
        }
        else if (collision.gameObject.tag != "World")
        {
            {
                Collider2D c = GetComponent<Collider2D>();
                Physics2D.IgnoreCollision(collision.collider, c);
            }
        }
    }
}
