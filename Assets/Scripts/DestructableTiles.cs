using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DestructableTiles : MonoBehaviour
{
    public Tilemap DestrucatbleTilemap;
    // Start is called before the first frame update
    void Start()
    {
        DestrucatbleTilemap = GetComponent<Tilemap>();
    }

    private void onCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Bullet"))
        {
            Vector3 HitPosition = Vector3.zero;
            foreach(ContactPoint2D hit in collision.contacts)
            {
                HitPosition.x = hit.point.x - 0.01f * hit.normal.x;
                HitPosition.y = hit.point.y - 0.01f * hit.normal.y;
                DestrucatbleTilemap.SetTile(DestrucatbleTilemap.WorldToCell(HitPosition), null);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
