using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Block : MonoBehaviour
{
    public int Health;
    private WorldGen Map;

    // Start is called before the first frame update
    void Start()
    {
        Map = GameObject.Find("Worldgen").GetComponent<WorldGen>();
        //Map.DeleteTile(Vector3Int.FloorToInt(transform.position));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int Damage)
    {
        Health -= Damage;

        if (Health <= 0)
        {
            Map.DeleteTile(Vector3Int.FloorToInt(transform.position));
        }
    }
}
