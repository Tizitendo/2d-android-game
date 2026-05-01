using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Trail : MonoBehaviour
{
    public GameObject trail, Trailing;
    private Vector2[] LastPosition = new Vector2[20];
    private Rigidbody2D tigidbody2D;
    private float x, y;
    public int TrailCount;
    private GameObject Player;
    int LifeSpan = 0;
    // Start is called before the first frame update
    
    void Start()
    {
        /*
        if(TrailCount > 0 && trail != null)
        {
            trail = Instantiate(trail, transform.position, quaternion.identity).GetComponent<Trail>().AddTrail(TrailCount - 1, gameObject);
        }
        */
        Player = GameObject.FindGameObjectWithTag("Player");
        tigidbody2D = GetComponent<Rigidbody2D>();
        AddTrail(TrailCount, Trailing);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Trailing == null)
        {
            DestroyImmediate(gameObject);
        }
        if(Trailing != null && Trailing != this.gameObject)
        {
            tigidbody2D.position = LastPosition[0];
        for(int i = 0; i < 19; i++)
        {
            LastPosition[i] = LastPosition[i + 1];
        }
        LastPosition[2] = Trailing.transform.position;
        }
        if(LifeSpan < 10)
        {
            LifeSpan++;
        }
    }

    public GameObject AddTrail(int Count, GameObject trailing)
    {
        
        //TrailCount = Count;
        Trailing = trailing;
        if(Count > 0)
        {
            Instantiate(trail, transform.position, quaternion.identity).GetComponent<Trail>().AddTrail(Count - 1, gameObject);
        }
        
        return this.gameObject;
        
    }

    public void TakeDamage(int Damage)
    {
        //Trailing.tag != "EditorOnly"
        if(LifeSpan > 5)
        {
            if(Trailing != gameObject)
        {
            Trailing.GetComponent<Trail>().TakeDamage(Damage);
        } else {
            gameObject.GetComponent<CharacterController2D>().TakeDamage(Damage);
        }
        }
        
    }
}
