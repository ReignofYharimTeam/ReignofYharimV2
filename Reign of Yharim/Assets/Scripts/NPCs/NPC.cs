using System;
using System.Collections;
using UnityEngine;
using FMODUnity;
using UnityEngine.Rendering.Universal;

public abstract class NPC : MonoBehaviour, IEntity
{
    [HideInInspector] public int maxHealth;

    [SerializeField] public Rigidbody2D PhysicsRB;
    [SerializeField] public SpriteRenderer Renderer;
    [SerializeField] public Collider2D PhysicsCollider;
    [SerializeField] public EventReference[] hurtSounds;
    [SerializeField] public ParticleSystem[] damageParticles;
    [SerializeField] public int health { get; private set; } = 100;
    [SerializeField] public bool canDamagePlayer = true;
    [SerializeField] public bool invulnerable = false;
    [SerializeField] public bool dieInWater = true;
    [SerializeField] private bool playerImmunityToThisNpc = false;

    public bool parryable = false;

    private bool _affectedByGroundPhysicsLayer = true;
    [SerializeField] public bool affectedByGroundPhysicsLayer
    {
        get => _affectedByGroundPhysicsLayer;
        set
        {
            if (value)
            {
                PhysicsRB.excludeLayers = NPCManager.GroundLayer;
            }
            else
            {
                PhysicsCollider.excludeLayers = 0;
            }

            _affectedByGroundPhysicsLayer = value;
        }
    }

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

    public bool iFrameImmune { get; private set; } = false;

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

    public void damage(float damage, float XKnockback, float YKnockback, float YKnockbackJumpUp, bool crit)
    {
        if (!invulnerable)
        {
            if (!iFrameImmune)
            {
                iFrameImmune = true;

                health = Mathf.FloorToInt(health - damage);

                Vector2 knockback = (position - PlayerScript.instance.position).normalized;
                Debug.Log(knockback);
                DamageNumber.SpawnDamageNumber(position, (int)damage, 1f, crit);
                velocity = new Vector2(knockback.x * XKnockback, knockback.y * YKnockback + YKnockbackJumpUp);

                doAfterFrames(NPCManager.IFrames, () => { iFrameImmune = false; });

                if (hurtSounds.Length > 0) AudioManager.instance.PlayOneShot(hurtSounds[Mathf.FloorToInt(UnityEngine.Random.value * hurtSounds.Length)], transform.position);
                if (damageParticles.Length > 0) Instantiate(damageParticles[Mathf.FloorToInt(UnityEngine.Random.value * hurtSounds.Length)], transform);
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
            else knockback.x = -1;
            //Debug.Log(knockback);
            PlayerScript.instance.playerMovement.Knockback(new Vector2(knockback.x * XKnockback, knockback.y * YKnockback + YKnockbackJumpUp));
            playerImmunityToThisNpc = true;
            doAfterFrames(NPCManager.IFrames, () =>
            {
                playerImmunityToThisNpc = false;
            });
        }
    }

    public void doAfterFrames(int frames, Action FUNC)
    {
        StartCoroutine(beginWait(frames, FUNC));
    }

    private IEnumerator beginWait(int frames, Action FUNC)
    {
        int currentFrame = 0;
        while (currentFrame < frames)
        {
            currentFrame++;
            yield return new WaitForFixedUpdate();
        }
        
        FUNC();
    }

    public virtual void AIStart() { /*...*/ }

    public virtual void AI(float DeltaTime) { /*...*/ }

    private void Start()
    {
        AIStart();
        PhysicsRB.freezeRotation = true;
        PhysicsRB.gravityScale = 0f;
        PhysicsRB.drag = 0;
        PhysicsRB.angularDrag = 0;
        PhysicsRB.mass = 1;

        maxHealth = health;
        _affectedByGroundPhysicsLayer = affectedByGroundPhysicsLayer;
    }

    private void OnEnable()
    {
        AIStart();
    }

    private void FixedUpdate()
    {
        AI(Time.fixedDeltaTime);
        if (PhysicsCollider.IsTouchingLayers(1 << LayerMask.NameToLayer("Water")) && dieInWater) killEnemy();
    }
}