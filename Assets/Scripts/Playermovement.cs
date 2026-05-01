using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playermovement : MonoBehaviour
{

    public CharacterController2D controller;
    public Joystick MoveStick, ShootStick;
    Vector2 MoveDirection = new(0,0);
    bool jump = false;
    private Vector2 Shooting;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MoveDirection = new (0, 0);
        MoveDirection = new (Input.GetAxisRaw("Horizontal"), 0);

        if(MoveStick.Horizontal > 0.2)
        {
            MoveDirection = new (1, 0);
        } else if (MoveStick.Horizontal < -0.2)
        {
            MoveDirection = new(-1, 0);
        }

        if((Input.GetButton("Jump") || (MoveStick.Vertical > 0.5)))
        {
            jump = true;
        }

        if(ShootStick.Vertical > 0.2 || ShootStick.Vertical < -0.2 || ShootStick.Horizontal > 0.2 || ShootStick.Horizontal < -0.2)
        {
            Shooting = ShootStick.Direction;
        }
    }

    void FixedUpdate()
    {
        StartCoroutine(controller.Move(MoveDirection * Time.fixedDeltaTime, jump, Shooting));
        jump = false;
    }
}
