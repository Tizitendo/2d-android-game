using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public class Spawner : MonoBehaviour
{
    public int Credits, Level, Scaling;
    private int timer;
    private bool Up;
    public GameObject enemy;
    GameObject Player, Parent;
    List<GameObject> Enemies = new List<GameObject>();
    List<GameObject> Possible = new List<GameObject>();
    List<Item> CommonItems = new List<Item>();
    List<Item> RareItems = new List<Item>();
    List<Item> LegendaryItems = new List<Item>();
    private GameObject PickUps;
    void Start()
    {
        Parent = GameObject.Find("InGame");
        PickUps = GameObject.Find("CommonItems");
        foreach (Transform child in PickUps.transform)
        {
            CommonItems.Add(child.GetComponent<Item>());
        }
        PickUps = GameObject.Find("RareItems");
        foreach (Transform child in PickUps.transform)
        {
            RareItems.Add(child.GetComponent<Item>());
        }
        PickUps = GameObject.Find("LegendaryItems");
        foreach (Transform child in PickUps.transform)
        {
            LegendaryItems.Add(child.GetComponent<Item>());
        }
        foreach (Transform child in enemy.transform)
        {
            Enemies.Add(child.gameObject);
        }

        Player = GameObject.FindGameObjectWithTag("Player");
        Parent = GameObject.Find("Enemies");
        InvokeRepeating("Director", 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void Director()
    {
        Credits += Level;
        timer++;
        if (timer >= 10)
        {
            while (Credits > 5 && Parent.transform.childCount < 40)
            {
                for (int i = 0; i < Enemies.Count; i++)
                {
                    if (Enemies[i].GetComponent<Enemy>().Credits < Credits && Enemies[i].GetComponent<Enemy>().Credits > Credits / 100)
                    {
                        Possible.Add(Enemies[i]);
                    }
                }
                GameObject chosen = Possible[Random.Range(0, Possible.Count)];
                float Randomx = (Random.Range(0, 2) * 2 - 1) * (Random.Range(30, 80));
                Transform temp = null;
                RaycastHit2D hit;
                if (Up)
                {
                    hit = Physics2D.Raycast(new(Player.transform.position.x + Randomx, Player.transform.position.y + 200), Vector2.down, 500, 8);
                    if (hit)
                    {
                        temp = Instantiate(chosen.transform, new(hit.point.x, hit.point.y + 1), Quaternion.identity, Parent.transform);
                        Credits -= chosen.GetComponent<Enemy>().Credits;
                    }
                }
                else
                {
                    hit = Physics2D.Raycast(new(Player.transform.position.x + Randomx, Player.transform.position.y - 200), Vector2.up, 500, 8);
                    if (hit)
                    {
                        temp = Instantiate(chosen.transform, hit.point, Quaternion.identity, Parent.transform);
                        Credits -= chosen.GetComponent<Enemy>().Credits;
                    }
                }
                if (hit)
                {
                    if (Random.Range(0, 100) < 20 && Credits >= 20)
                    {
                        temp.GetComponent<CharacterController2D>().Inventory[CommonItems[Random.Range(0, CommonItems.Count)].name] += 1;
                    }
                    if (Random.Range(0, 100) < 10 && Credits >= 30)
                    {
                        temp.GetComponent<CharacterController2D>().Inventory[RareItems[Random.Range(0, RareItems.Count)].name] += 1;
                    }
                    if (Random.Range(0, 100) < 10 && Credits >= 30)
                    {
                        temp.GetComponent<CharacterController2D>().Inventory[LegendaryItems[Random.Range(0, LegendaryItems.Count)].name] += 1;
                    }
                    temp.GetComponent<CharacterController2D>().Items();
                }
                Up = !Up;
                Possible.Clear();
            }
            timer = 0;
        }
    }
}
