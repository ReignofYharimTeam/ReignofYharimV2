using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public enum easingFunction
{
    Linear = 0,
    SmoothStep = 1,
    SmoothDamp = 2,
    CustomAnimationCurve = 3
}

public abstract class NPC : MonoBehaviour, IEntity
{
    [SerializeField]
    public Rigidbody2D RB;
    [SerializeField]
    public SpriteRenderer Renderer;
    [SerializeField]
    public Collider2D Collider;
    public int health = 100;
    public int maxHealth;
    public int damageValue;
    public float gravityTerminalVelocity = 30;
    public float gravity = 8f;
    public bool canDamagePlayer;
    public Vector2 position
    {
        get => RB.position;
        set => RB.position = value;
    }
    public Vector2 velocity
    {
        get => RB.velocity;
        set => RB.velocity = value;
    }
    public float rotation
    {
        get => transform.rotation.eulerAngles.z;
        set => transform.rotation = Quaternion.Euler(0, 0, value);
    }

    private Vector2 movingToo;
    private float movingTooSpeed;
    private easingFunction moveStyle = easingFunction.Linear;
    private bool gravityOn = true;
    private bool invulnerable = false;
    private Vector2 smoothDampVel = Vector2.zero;
    private GameObject Player;
    private Rigidbody2D PlayerRB;
    private int tick = 0;
    private bool iFrameImmune = false;
    private float iFrames = 1f;
    private bool playerImmunityToThisNpc = false;

    SpriteRenderer IEntity.SpriteRenderer => Renderer;

    public void moveToPosition(Vector2 position, float speed, easingFunction style = easingFunction.Linear)
    {
        movingToo = position;
        movingTooSpeed = speed;
        moveStyle = style;
    }

    public void Gravity(bool on)
    {
        gravityOn = on;
    }

    public void invincible(bool on)
    {
        invulnerable = on;
    }

    public void setHealth(float health)
    {
        if (health > maxHealth)
        {
            this.health = maxHealth;
        }
        else this.health = Mathf.FloorToInt(health);
    }

    public void damage(float damage, float XKnockback, float YKnockback, float YKnockbackJumpUp, bool crit)
    {
        if (!invulnerable)
        {
            if (!iFrameImmune)
            {
                health = Mathf.FloorToInt(health - damage);
                Vector2 knockback = (position - PlayerScript.instance.position).normalized;
                Debug.Log(knockback);
                DamageNumber.SpawnDamageNumber(position, (int) damage, 1f, crit);
                velocity = new Vector2(knockback.x * XKnockback, knockback.y * YKnockback + YKnockbackJumpUp);
                iFrameImmune = true;
                doAfterSeconds(iFrames, () => { iFrameImmune = false; });
            }
        }
    }

    public void damagePlayer(float XKnockback, float YKnockback, float YKnockbackJumpUp, float? damage = null)
    {
        if (!playerImmunityToThisNpc)
        {
            if (damage != null) PlayerScript.instance.damage((float) damage); //if a damage value has been set in damageplayer, damage the player by that amount
            else PlayerScript.instance.damage(damageValue); //if the value is not set, just use the one in the class
            Vector2 knockback = (PlayerScript.instance.position - position).normalized;
            if (knockback.x >= 0) knockback.Set(1, knockback.y);
            else knockback.Set(-1, knockback.y);
            //Debug.Log(knockback);
            PlayerScript.instance.currentSpeed = knockback.x * XKnockback;
            PlayerScript.instance.velocity = new Vector2(knockback.x * XKnockback, knockback.y * YKnockback + YKnockbackJumpUp);
            playerImmunityToThisNpc = true;
            doAfterSeconds(iFrames, () =>
            {
                playerImmunityToThisNpc = false;
            });
        }
    }

    public Vector2 getPlayerPosition()
    {
        return Player.transform.position;
    }

    public Rigidbody2D getPlayerRigidBody()
    {
        return PlayerRB;
    }

    public int getTick()
    {
        return tick;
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
        Player = GameObject.Find("JacobBryson");
        Debug.Log(Player);
        PlayerRB = Player.GetComponent<Rigidbody2D>();
        RB.sharedMaterial = PlayerRB.sharedMaterial;
        RB.freezeRotation = true;
        RB.gravityScale = 0f;
        RB.drag = 0;
        RB.angularDrag = 0;
        RB.mass = 1;

        maxHealth = health;
    }

    private void OnEnable()
    {
        AIStart();
    }

    private void FixedUpdate()
    {
        AI(Time.fixedDeltaTime);

        tick++;

        if (tick >= 50)
        {
            tick = 0;
        }

        if (!gravityOn)
        {
            switch (moveStyle)
            {
                case easingFunction.SmoothStep:
                    position = Vector2.Lerp(position, movingToo, movingTooSpeed * Time.fixedDeltaTime);
                    break;

                case easingFunction.SmoothDamp:
                    position = Vector2.SmoothDamp(position, movingToo, ref smoothDampVel, movingTooSpeed / Time.fixedDeltaTime);
                    break;

                case easingFunction.Linear:
                default:
                    position = Vector2.MoveTowards(position, movingToo, movingTooSpeed * Time.fixedDeltaTime);
                    break;
            }
        }
        else velocity = EntityHelper.gravityCalculator(velocity, gravity, Time.fixedDeltaTime, gravityTerminalVelocity);
    }
}