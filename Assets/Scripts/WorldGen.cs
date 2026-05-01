using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldGen : MonoBehaviour
{

    [SerializeField] int ChunkWidth, ChunkHeight, StoneHeight, SmallHeight;
    [SerializeField] GameObject Player;
    [SerializeField] Tilemap Map;
    [SerializeField] TileBase Grass, Dirt, Stone, Back_Stone;
    [SerializeField] private LayerMask WhatIsGround;
    public GameObject Items;
    private long seed;
    public float Smoothing, SmallSmooth, CaveFrequency, CaveSize;
    List<Vector3Int> ChunkCoord = new List<Vector3Int>();
    private Vector3Int CurrentChunk;
    private bool Loading;

    List<GameObject> CommonItems = new List<GameObject>();
    List<GameObject> RareItems = new List<GameObject>();
    List<GameObject> LegendaryItems = new List<GameObject>();
    TileBase[] Tower = new TileBase[1200], Dungeon = new TileBase[100000];

    void Start()
    {
        Tower = Map.GetTilesBlock(new(0, -200, 0, 24, 57, 1));
        Dungeon = Map.GetTilesBlock(new(0, -300, 0, 93, 77, 1));
        
        Transform child = Items.transform.GetChild(0);
        foreach (Transform childchild in child.transform)
        {
            CommonItems.Add(childchild.gameObject);
        }
        child = Items.transform.GetChild(1);
        foreach (Transform childchild in child.transform)
        {
            RareItems.Add(childchild.gameObject);
        }
        child = Items.transform.GetChild(2);
        foreach (Transform childchild in child.transform)
        {
            LegendaryItems.Add(childchild.gameObject);
        }

        Player = GameObject.FindGameObjectWithTag("Player");
        seed = UnityEngine.Random.Range(0, 99999);
        Player.transform.position = new(ChunkWidth / 2, ChunkHeight - 5);
        StartCoroutine(Begin());
    }

    IEnumerator Begin()
    {
        yield return new WaitForSeconds(2);
        RaycastHit2D hit = Physics2D.Raycast(new(ChunkWidth / 2, ChunkHeight), Vector2.down, 500, 8);
        if (hit)
        {
            Player.transform.position = hit.point + new Vector2(0, 2);
        }
        else
        {
            yield return new WaitForSeconds(2);
            hit = Physics2D.Raycast(new(ChunkWidth / 2, ChunkHeight), Vector2.down, 500, 8);
            Player.transform.position = hit.point + new Vector2(0, 2);
        }
    }

    void Update()
    {
        CurrentChunk = new(Mathf.RoundToInt(Player.transform.position.x / ChunkWidth - 0.5f), 
        Mathf.RoundToInt(Player.transform.position.y / ChunkHeight - 0.5f), 0);

        Vector3Int LoadChunk = new(CurrentChunk.x, CurrentChunk.y, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x + 1, CurrentChunk.y, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x - 1, CurrentChunk.y, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x, CurrentChunk.y - 1, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x + 1, CurrentChunk.y - 1, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x - 1, CurrentChunk.y - 1, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x, CurrentChunk.y + 1, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x + 1, CurrentChunk.y + 1, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }
        LoadChunk = new(CurrentChunk.x - 1, CurrentChunk.y + 1, 0);
        if (!ChunkCoord.Contains(LoadChunk))
        {
            StartCoroutine(Generate(LoadChunk.x, (int)LoadChunk.y));
            ChunkCoord.Add(LoadChunk);
        }

        for (int i = 0; i < ChunkCoord.Count; i++)
        {
            if (Mathf.Abs(ChunkCoord[i].x - CurrentChunk.x) > 1 || Mathf.Abs(ChunkCoord[i].y - CurrentChunk.y) > 1)
            {
                UnLoad(ChunkCoord[i].x, (int)ChunkCoord[i].y);
                ChunkCoord.RemoveAt(i);
            }
        }
    }

    IEnumerator Generate(double x, int y)
    {
        while (Loading)
        {
            yield return new WaitForSeconds(1f);
        }
        Loading = true;

        x *= ChunkWidth;
        y *= ChunkHeight;
        int xx = (int)x;
        int yy = y;
        int height;

        switch (y / ChunkHeight)
        {
            case 0:
            Vector2Int[] Towerplaces = new Vector2Int[1000];
            int t = 1;
                for (x += 0; x < xx + ChunkWidth; x++)
                {
                    
                    height = (int)((OpenSimplex2.Noise2_ImproveX(seed, x / Smoothing, 10) + 1) * ChunkHeight / 2);
                    height += (int)(OpenSimplex2.Noise2_ImproveX(seed + 10, x / SmallSmooth, 10) * SmallHeight);

                    for (y = yy; y < yy + height; y++)
                    {
                        if (OpenSimplex2.Noise2_ImproveX(seed + 1, x / CaveSize, y / CaveSize) + 
                        OpenSimplex2.Noise2_ImproveX(seed + 1, x / CaveSize, y / CaveSize) > CaveFrequency)
                        {
                            if (y < yy + height - StoneHeight + UnityEngine.Random.Range(-1, 1))
                            {
                                Map.SetTile(new Vector3Int((int)x, y, 0), Stone);
                            }
                            else
                            {
                                Map.SetTile(new Vector3Int((int)x, y, 0), Dirt);
                            }
                        } else {
                            Map.SetTile(new Vector3Int((int)x, y, 0), Back_Stone);
                        }
                    }
                    if (Map.GetTile(new Vector3Int((int)x, y - 1, 0)) != Back_Stone)
                    {
                        Map.SetTile(new Vector3Int((int)x, y, 0), Grass);
                    }

                    //Strukturen
                    //Turm ortsuche
                    if(UnityEngine.Random.value > 0.99f && Mathf.Abs((int) x - Towerplaces[t-1].x) > 20)
                    {
                        Towerplaces[t] = new Vector2Int((int) x, height);
                        t++;
                    }
                    yield return null;
                }
                

                //Turm Plazieren
                for(t -= 1; t > 0; t--)
                {
                    for(x = 0; x < 24; x++)
                    {
                        for(y = 0; y <  57; y++)
                    {
                        if(Tower[(int) x + y * 24] != null)
                        {
                            Map.SetTile(new Vector3Int((int) Towerplaces[t].x + (int)x, Towerplaces[t].y + y - 15, 0), Tower[(int) x + y * 24]);
                        }
                    }
                    }
                }
                break;

            case int n when n < 0:
                for (x += 0; x < xx + ChunkWidth; x++)
                {
                    for (y = yy; y < yy + ChunkHeight; y++)
                    {
                        if (OpenSimplex2.Noise2_ImproveX(seed + 1, x / CaveSize, y / CaveSize) + OpenSimplex2.Noise2_ImproveX(seed + 1, x / CaveSize, y / CaveSize) > CaveFrequency)
                        {
                            Map.SetTile(new Vector3Int((int)x, y, 0), Stone);
                        } else {
                            Map.SetTile(new Vector3Int((int)x, y, 0), Back_Stone);
                        }
                    }
                    yield return null;
                }

                if(UnityEngine.Random.value > 0.5f)
                {
                    for(x = 0; x < 93; x++)
                    {
                        for(y = 0; y <  77; y++)
                    {
                        if(Dungeon[(int) x + y * 93] != null)
                        {
                            Map.SetTile(new Vector3Int((int) UnityEngine.Random.value * ChunkWidth + 
                            (int)x, (int) UnityEngine.Random.value * ChunkHeight + y - 60, 0), Dungeon[(int) x + y * 93]);
                        }
                    }
                    }
                }

                break;
            case int n when n > 0:
                for (x += 0; x < xx + ChunkWidth; x++)
                {
                    for (y = yy; y < yy + ChunkHeight; y++)
                    {

                    }
                    yield return null;
                }
                break;
        }
        for (int i = 0; i < 10; i++)
        {
            int Randomx = (UnityEngine.Random.Range(xx, xx + ChunkWidth));
            int Randomy = (UnityEngine.Random.Range(yy, yy + ChunkHeight));
            int RandomItem;
            var clone = CommonItems[0];
            for (y = Randomy; y < ChunkHeight && Map.GetTile(new Vector3Int(Randomx, y, 0)); y++) { }
            switch (UnityEngine.Random.Range(0, 100))
            {
                case int n when n <= 60:
                    RandomItem = UnityEngine.Random.Range(0, CommonItems.Count);
                    clone = Instantiate(CommonItems[RandomItem], new(Randomx, Randomy, 0), Quaternion.identity, GameObject.Find("CommonItems").transform);
                    clone.name = CommonItems[RandomItem].name;
                    break;
                case int n when n > 90:
                    RandomItem = UnityEngine.Random.Range(0, LegendaryItems.Count);
                    clone = Instantiate(LegendaryItems[RandomItem], new(Randomx, Randomy, 0), Quaternion.identity, GameObject.Find("LegendaryItems").transform);
                    clone.name = LegendaryItems[RandomItem].name;
                    break;
                default:
                    RandomItem = UnityEngine.Random.Range(0, RareItems.Count);
                    clone = Instantiate(RareItems[RandomItem], new(Randomx, Randomy, 0), Quaternion.identity, GameObject.Find("RareItems").transform);
                    clone.name = RareItems[RandomItem].name;
                    break;
            }
        }

        Loading = false;
    }

    IEnumerator UnLoad(double x, int y)
    {
        while (Loading)
        {
            yield return new WaitForSeconds(1f);
        }
        Loading = true;

        x *= ChunkWidth;
        y *= ChunkHeight;
        int xx = (int)x;
        int yy = y;

        for (x += 0; x < xx + ChunkWidth; x++)
        {
            for (y = yy; y < yy + ChunkHeight; y++)
            {
                Map.SetTile(new Vector3Int((int)x, y, 0), null);
            }
        }

        Loading = false;
    }

    public void DeleteTile(Vector3Int Tile)
    {
        Map.SetTile(Tile , null);
    }
}
