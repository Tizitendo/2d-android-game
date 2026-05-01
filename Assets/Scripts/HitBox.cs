using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitBox : MonoBehaviour
{
    public List<Collider2D> Hitbox = new List<Collider2D>();

    void Start()
    {

    }


    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!Hitbox.Contains(other))
        {
            Hitbox.Add(other);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (Hitbox.Contains(other))
        {
            Hitbox.Remove(other);
        }
    }
}
