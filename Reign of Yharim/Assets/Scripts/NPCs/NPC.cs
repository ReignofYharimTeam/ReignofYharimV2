using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using FMODUnity;

public enum easingFunction
{
    Linear = 0,
    SmoothStep = 1,
    SmoothDamp = 2,
    CustomAnimationCurve = 3
}

public abstract class NPC : MonoBehaviour, IEntity
{
    [SerializeField] public Rigidbody2D PhysicsRB;
    [SerializeField] public SpriteRenderer Renderer;
    [SerializeField] public Collider2D PhysicsCollider;
    [SerializeField] public EventReference[] hurtSounds;
    [HideInInspector] public int maxHealth;
    [SerializeField] public int health { get; private set; } = 100;
    public bool affectedByGroundPhysicsLayer = false;
    public bool canDamagePlayer = true;
    public bool invulnerable = false;
    

    public Vector2 position
    {
        get => PhysicsRB.position;
        set => PhysicsRB.position = value;
    }
    public Vector2 velocity
    {
        get => PhysicsRB.velocity;
        set => PhysicsRB.velocity = value;
    }
    public float rotation
    {
        get => transform.rotation.eulerAngles.z;
        set => transform.rotation = Quaternion.Euler(0, 0, value);
    }

    public bool iFrameImmune { get; private set; }  = false;
    private float iFrames = 0.05f;
    private bool playerImmunityToThisNpc = false;

    SpriteRenderer IEntity.SpriteRenderer => Renderer;


    public void setHealth(float health)
    {
        if (health > maxHealth)
        {
            this.health = maxHealth;
        }
        else this.health = Mathf.FloorToInt(health);
    }

    public void killEnemy()
    {
        /* TODO: WRITE DEATH STUFF */
    }

    public virtual void damage(float damage, float XKnockback, float YKnockback, float YKnockbackJumpUp, bool crit)
    {
        if (!invulnerable)
        {
            if (!iFrameImmune)
            {
                iFrameImmune = true;
                
                health = Mathf.FloorToInt(health - damage);
                
                Vector2 knockback = (position - PlayerScript.instance.position).normalized;
                Debug.Log(knockback);
                DamageNumber.SpawnDamageNumber(position, (int) damage, 1f, crit);
                velocity = new Vector2(knockback.x * XKnockback, knockback.y * YKnockback + YKnockbackJumpUp);
                
                doAfterSeconds(iFrames, () => { iFrameImmune = false; });
                
                AudioManager.instance.PlayOneShot(hurtSounds[Mathf.FloorToInt(UnityEngine.Random.value * hurtSounds.Length)], transform.position);
                
                onDamageTaken();
            }
        }
    }

    public virtual void onDamageTaken() { /*...*/ }

    public void damagePlayer(float XKnockback, float YKnockback, float YKnockbackJumpUp, float damage)
    {
        if (!playerImmunityToThisNpc)
        {
            PlayerScript.instance.damage(damage);
            Vector2 knockback = (PlayerScript.instance.position - position).normalized;
            if (knockback.x >= 0) knockback.x = 1;
            else knockback.x = - 1;
            //Debug.Log(knockback);
            PlayerScript.instance.playerMovement.Knockback(new Vector2(knockback.x * XKnockback, knockback.y * YKnockback + YKnockbackJumpUp));
            playerImmunityToThisNpc = true;
            doAfterSeconds(iFrames, () =>
            {
                playerImmunityToThisNpc = false;
            });
        }
    }

    public void doAfterSeconds(float seconds, Action FUNC)
    {
        StartCoroutine(beginWait(seconds, FUNC));
    }

    private IEnumerator beginWait(float seconds, Action FUNC)
    {
        yield return new WaitForSeconds(seconds);
        FUNC();
    }

    public abstract void AIStart();

    public abstract void AI(float DeltaTime);

    private void Start()
    {
        AIStart();
        PhysicsRB.freezeRotation = true;
        PhysicsRB.gravityScale = 0f;
        PhysicsRB.drag = 0;
        PhysicsRB.angularDrag = 0;
        PhysicsRB.mass = 1;

        maxHealth = health;
    }

    private void OnEnable()
    {
        AIStart();
    }

    private void FixedUpdate()
    {
        AI(Time.fixedDeltaTime);
    }
}