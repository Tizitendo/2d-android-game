using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Collections;

public class CharacterController2D : MonoBehaviour
{
    public float BaseJump, BaseSpeed;
    public int BaseMaxHealth, BaseRegen, BasePrimaryDamage, BaseSecondaryDamage, BaseAttackDelay, BaseDefense, PrimaryAttack, SecondaryAttack, MoveType;

    private HealthBar healthBar;
    public Dictionary<string, int> Inventory = new Dictionary<string, int>();
    [System.NonSerialized] public List<GameObject> BulletType = new List<GameObject>();
    [Range(0, .3f)][SerializeField] private float MovementSmoothing = .05f;
    [SerializeField] private LayerMask WhatIsGround;
    [SerializeField] private Transform GroundCheck, CeilingCheck, FrontHighCheck, FrontLowCheck, FirePoint;
    public GameObject Bullets, PickUps;
    public LineRenderer lineRenderer;
    private int AttackTimer, GroundedTimer, ItemMaxHealth, ItemAttackDelay, JumpCount, ItemJumpCount, ItemDefense, EnemyLayer;
    private float ItemJump, ItemSpeed, ItemRegen, Health, Stun;
    [System.NonSerialized] public int ItemPrimaryDamage, ItemSecondaryDamage;
    [System.NonSerialized] public string ThisTag;
    const float GroundedRadius = .5f;
    private bool Grounded;
    const float CeilingRadius = .2f;
    private Rigidbody2D Rigidbody2D;
    private bool FacingRight = true;
    private Vector3 Velocity = Vector3.zero;
    const float FrontHighRadius = .2f;
    const float FrontLowRadius = .2f;

    [Header("Events")]
    [Space]

    public UnityEvent OnLandEvent;

    //[System.Serializable]
    //public class BoolEvent : UnityEvent<bool> { }

    private void Awake()
    {
        healthBar = GameObject.Find("Health").GetComponent<HealthBar>();
        if(gameObject.CompareTag("Player"))
        {
            healthBar.setMaxHealth(BaseMaxHealth, BaseMaxHealth);
        }
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Transform children = PickUps.transform.GetChild(0);
        foreach (Transform childchild in children.transform)
        {
            Inventory.Add(childchild.name, 0);
        }
        children = PickUps.transform.GetChild(1);
        foreach (Transform childchild in children.transform)
        {
            Inventory.Add(childchild.name, 0);
        }
        children = PickUps.transform.GetChild(2);
        foreach (Transform childchild in children.transform)
        {
            Inventory.Add(childchild.name, 0);
        }
        Inventory.Add("Invincibility", 0);
        foreach (Transform child in Bullets.transform)
        {
            BulletType.Add(child.gameObject);
        }

        if (OnLandEvent == null)
        {
            OnLandEvent = new UnityEvent();
        }
        InvokeRepeating("Timer", 1f, 1f);
        Items();
        Health = ItemMaxHealth;

        if (this.gameObject.layer == 10)
        {
            EnemyLayer = 520;
            ThisTag = "Player";
        }
        else
        {
            EnemyLayer = 1032;
            ThisTag = "Enemy";
        }
    }

    private void FixedUpdate()
    {
        bool wasGrounded = Grounded;
        Grounded = false;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(GroundCheck.position, GroundedRadius, WhatIsGround);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].gameObject != gameObject && GroundedTimer > 5)
            {
                JumpCount = 0;
                Grounded = true;
                if (!wasGrounded)
                    OnLandEvent.Invoke();
            }
        }
        GroundedTimer++;
        AttackTimer++;
        if (Stun > 0)
        {
            Stun--;
        }
    }

    public IEnumerator Move(Vector2 move, bool jump, Vector2 ShootAt)
    {
        if (Stun > 0)
        {
            move = new(0, 0);
            jump = false;
        }

        switch(MoveType)
        {
            case 0:
            Vector3 targetVelocity = new Vector2(move.x * ItemSpeed, Rigidbody2D.velocity.y);
        if(Rigidbody2D.velocity.x > -15 && Rigidbody2D.velocity.x < 15)
        {
            Rigidbody2D.velocity = Vector3.SmoothDamp(Rigidbody2D.velocity, targetVelocity, ref Velocity, MovementSmoothing);
        } else {
            Rigidbody2D.velocity = Vector3.SmoothDamp(Rigidbody2D.velocity, new(0,0,0), ref Velocity, 0.2f);
        }

            if (JumpCount < ItemJumpCount && jump && GroundedTimer > 20)
        {
            Grounded = false;
            Rigidbody2D.velocity = new Vector3(Rigidbody2D.velocity.x, ItemJump, 0);
            JumpCount++;
            GroundedTimer = 0;
        }

            if (move.x > 0 || move.x < 0)
        {
            Collider2D[] ColliderLow = Physics2D.OverlapCircleAll(FrontLowCheck.position, FrontLowRadius, WhatIsGround);
            Collider2D[] ColliderHigh = Physics2D.OverlapCircleAll(FrontHighCheck.position, FrontHighRadius, WhatIsGround);

            if (ColliderLow.Length > 0 && ColliderHigh.Length == 0 && Grounded)
            {
                if (ColliderLow[0].gameObject.tag == "World")
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y + 1.1f, 0);
                    Rigidbody2D.velocity = new Vector3(Rigidbody2D.velocity.x, 0, 0);
                }
            }

            Flip(move.x);
        }
            break;
            case 1:
            Rigidbody2D.AddForce(move * ItemSpeed);
            if(Rigidbody2D.velocity.magnitude > 30)
            {
                Rigidbody2D.velocity = Rigidbody2D.velocity.normalized * 30;
            }
            break;
        }

        if (AttackTimer > ItemAttackDelay && Stun <= 0)
        {
            Flip(ShootAt.x);
            int AttackType = 0;
            int AttackDamage = 0;
            GameObject Bull;
            for (int AttackNumber = 0; AttackNumber < 2; AttackNumber++)
            {
                switch (AttackNumber)
                {
                    case 0:
                        AttackType = PrimaryAttack;
                        AttackDamage = ItemPrimaryDamage;
                        break;
                    case 1:
                        AttackType = SecondaryAttack;
                        AttackDamage = ItemSecondaryDamage;
                        break;
                }
                switch (AttackType)
                {
                    case 1:
                        RaycastHit2D Hit = Physics2D.Raycast(FirePoint.position, ShootAt, 100, EnemyLayer);

                        if (Hit)
                        {
                            //CharacterController2D enemy = Hit.transform.GetComponent<CharacterController2D>();
                            if (Hit.transform.GetComponent<CharacterController2D>() != null && Hit.transform.tag != ThisTag)
                            {
                                Hit.transform.GetComponent<CharacterController2D>().TakeDamage(AttackDamage);
                            }
                            lineRenderer.SetPosition(0, FirePoint.position);
                            lineRenderer.SetPosition(1, Hit.point);

                        }
                        else
                        {
                            lineRenderer.SetPosition(0, FirePoint.position);
                            lineRenderer.SetPosition(1, (FirePoint.position + (Vector3)ShootAt * 100));
                        }
                        AttackTimer -= ItemAttackDelay;
                        break;
                    case 2:
                    List<Collider2D> HitBox = this.gameObject.transform.GetChild(6).GetComponent<HitBox>().Hitbox;
                        int i;
                        for (i = 0; i < HitBox.Count; i++)
                        {
                            if (HitBox[i] != null)
                            {
                                if (HitBox[i].tag == "Player")
                                {
                                    AttackTimer = 0;
                                    Stun = ItemAttackDelay;
                                    yield return new WaitForSeconds(ItemAttackDelay / 50);
                                }
                            }
                        }

                        for (i = 0; i < HitBox.Count; i++)
                        {
                            if (HitBox[i] != null)
                            {
                                if (HitBox[i].tag == "Player")
                                {
                                    HitBox[i].gameObject.GetComponent<CharacterController2D>().TakeDamage(AttackDamage);
                                }
                            }
                        }
                        break;
                    case 3:
                        Bull = Instantiate(BulletType[1], FirePoint.position, Quaternion.identity, GameObject.Find("Bullets").transform);
                        Bull.GetComponent<Bullet>().Tag = ThisTag;
                        Bull.GetComponent<Bullet>().ShootAt = ShootAt;
                        Bull.GetComponent<Bullet>().Damage = AttackDamage;

                        AttackTimer -= ItemAttackDelay;
                        break;
                    case 4:
                        Bull = Instantiate(BulletType[2], FirePoint.position, Quaternion.identity, GameObject.Find("Bullets").transform);
                        Bull.GetComponent<Bullet>().Tag = ThisTag;
                        Bull.GetComponent<Bullet>().ShootAt = ShootAt;
                        Bull.GetComponent<Bullet>().Damage = AttackDamage;

                        AttackTimer -= ItemAttackDelay;
                        break;
                    case 5:
                    List<Collider2D> HitBo = this.gameObject.transform.GetChild(6).GetComponent<HitBox>().Hitbox;
                        
                        for (i = 0; i < HitBo.Count; i++)
                        {
                            if (HitBo[i] != null)
                            {
                                if (HitBo[i].tag == "Player")
                                {
                                    AttackTimer = 0;
                                    HitBo[i].gameObject.GetComponent<CharacterController2D>().TakeDamage(AttackDamage);
                                }
                            }
                        }
                    break;
                }
            }
        }
    }

    public void Items()
    {
        ItemJump = BaseJump;
        ItemMaxHealth = BaseMaxHealth;
        ItemRegen = BaseRegen;
        ItemSpeed = BaseSpeed;
        ItemAttackDelay = BaseAttackDelay;
        ItemPrimaryDamage = BasePrimaryDamage;
        ItemSecondaryDamage = BaseSecondaryDamage;
        ItemJumpCount = 1;
        ItemDefense = BaseDefense;

        ItemSpeed += 50 * Inventory["AgilityRing"];
        ItemMaxHealth -= 5 * Inventory["AgilityRing"];

        ItemJumpCount += Inventory["Feather Cloak"];
        ItemDefense -= 3 * Inventory["Feather Cloak"];

        ItemPrimaryDamage += 5 * Inventory["Spiked Gun"];
        ItemRegen -= 0.5f * Inventory["Spiked Gun"];

        ItemPrimaryDamage += 50 * Inventory["GlassGrenade"];
        ItemRegen -= 30 * Inventory["Spiked Gun"];

        ItemRegen += 100 * Inventory["Invincibility"];

        if (ItemRegen < 0.1f)
        {
            ItemRegen = 0.1f;
        }

        if (ItemMaxHealth <= 0)
        {
            ItemMaxHealth = 1;
        }
    }

    private void Timer()
    {
        Health += ItemRegen;
        if (Health > ItemMaxHealth)
        {
            Health = ItemMaxHealth;
        }

        if(gameObject.CompareTag("Player"))
        {
            healthBar.setMaxHealth((int) Health, ItemMaxHealth);
        }
    }


    private void Flip(float move)
    {
        if (FacingRight && move < 0)
        {
            FacingRight = !FacingRight;
            transform.Rotate(0f, 180f, 0f);
        }
        else if (!FacingRight && move > 0)
        {
            FacingRight = !FacingRight;
            transform.Rotate(0f, 180f, 0f);
        }
    }

    public void TakeDamage(int Damage)
    {
            if(gameObject.GetComponent<Trail>() != null && gameObject.GetComponent<Trail>().Trailing != gameObject)
            {
                gameObject.GetComponent<Trail>().TakeDamage(Damage);
            } else {
            if (Damage > ItemDefense)
        {
            Health -= (Damage - ItemDefense);
        }
        else
        {
            Health -= 1;
        }

        if(gameObject.CompareTag("Player"))
        {
            healthBar.setHealth((int) Health);
        }

        if (Health <= 0)
        {
            Debug.Log("Killed: " + this.gameObject);
            if(gameObject.GetComponent<Trail>() != null)
            {
                
            }
            if(gameObject.CompareTag("Player"))
        {
            GameObject.Find("Canvas").transform.GetChild(4).gameObject.SetActive(true);
        }
            Destroy(this.gameObject);
        }
        }
    }
}
