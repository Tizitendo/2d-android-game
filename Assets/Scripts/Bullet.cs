using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Bullet : MonoBehaviour
{
    public int BulletSpeed, LifeSpan, ExplosionType, Rotation;
    public bool Explodes, FriendlyFire, ImpactDestroy;
    [System.NonSerialized] public Vector2 ShootAt;
    [System.NonSerialized] public int Damage;
    public Rigidbody2D rb;
    public GameObject BulletsPrefab;
    private List<GameObject> BulletType = new List<GameObject>();
    [System.NonSerialized] public string Tag;
    Tilemap Map;

    // Start is called before the first frame update
    void Start()
    {
        Map = GameObject.Find("Tilemap").GetComponent<Tilemap>();
        foreach (Transform child in BulletsPrefab.transform)
        {
            BulletType.Add(child.gameObject);
        }

        if (ShootAt == new Vector2(0, 0))
        {
            ShootAt = Vector2.right;
        }

        ShootAt.Normalize();
        rb.velocity = ShootAt * BulletSpeed;
        rb.AddTorque(Rotation);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        LifeSpan--;
        if (LifeSpan <= 0)
        {
            /*
            if (Explodes)
            {
                GameObject Bull;
                Bull = Instantiate(BulletType[ExplosionType], transform.position, Quaternion.identity, GameObject.Find("Bullets").transform);
                Bull.GetComponent<Bullet>().tag = tag;
                Bull.GetComponent<Bullet>().ShootAt = ShootAt;
                Bull.GetComponent<Bullet>().Damage = Damage;
            }
            */
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CharacterController2D>() != null)
        {
            if (Tag != other.tag || FriendlyFire && other.tag != "Bullet")
            {
                if (other.GetComponent<CharacterController2D>() != null)
                {
                    other.GetComponent<CharacterController2D>().TakeDamage(Damage);
                }
                else
                {
                    Debug.Log(other);
                    //other.GetComponent<Block>().TakeDamage(Damage);
                }
                Destroy(gameObject);
            }
        }
        else if (other.tag == "World" && ImpactDestroy)
        {
            Destroy(gameObject);
        }
    }
}
