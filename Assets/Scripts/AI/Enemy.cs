using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Enemy : MonoBehaviour
{
    private GameObject Player;
    public CharacterController2D controller;
    [SerializeField] private LayerMask WhatIsGround;
    [SerializeField] private Transform FrontHighCheck;
    const float Radius = .2f;

    Vector2 MoveDirection = new Vector2(0, 0);
    private int x, y;
    bool jump = false;
    public int Credits;
    public int Element, Type;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        switch(Type)
        {
            case 0:
            Collider2D[] colliderFrontHigh = Physics2D.OverlapCircleAll(FrontHighCheck.position, Radius, WhatIsGround);

        if(colliderFrontHigh.Length > 0)
        {
            jump = true;
        }

        if (transform.position.x > Player.transform.position.x)
        {
            x = -1;
        }
        else
        {
            x = 1;
        }

        if (transform.position.y > Player.transform.position.y)
        {
            y = -1;
        }
        else
        {
            y = 1;
        }
        MoveDirection = new (x, y);
            break;
            case 1:
            x = (int) (Player.transform.position.x - transform.position.x);
            y = (int) (Player.transform.position.y - transform.position.y);
            MoveDirection = Vector3.Normalize(new(x, y, 0));
            break;
        }


        Vector2 Aim = new Vector2(Player.transform.position.x - transform.position.x, Player.transform.position.y - transform.position.y);
        StartCoroutine(controller.Move(MoveDirection * Time.fixedDeltaTime, jump, Aim));
        jump = false;
    }
}
