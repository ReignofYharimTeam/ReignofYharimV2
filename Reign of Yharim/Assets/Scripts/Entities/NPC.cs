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
    public Rigidbody2D RB;
    public SpriteRenderer Renderer;
    public BoxCollider2D Collider;
    public int health = 100;
    public float gravityTerminalVelocity = 30;
    public float gravity = 8f;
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

    private Vector2 movingToo;
    private float movingTooSpeed;
    private easingFunction moveStyle = easingFunction.Linear;
    private bool gravityOn = true;
    private bool invulnerable = false;
    private bool flying = true;
    private int MaxHealth;
    private Vector2 smoothDampVel = Vector2.zero;
    private GameObject Player;
    private Rigidbody2D PlayerRB;

    public SpriteRenderer SpriteRenderer => Renderer;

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

    public void isAerialEnemy(bool on)
    {
        flying = on;
    }

    public void setHealth(float health)
    {
        if (health > MaxHealth)
        {
            this.health = MaxHealth;
        }
        else this.health = Mathf.FloorToInt(health);
    }

    public void damage(float damage)
    {
        if (!invulnerable) health = Mathf.FloorToInt(health - damage);
    }

    public Vector2 getPlayerPosition()
    {
        return Player.transform.position;
    }

    public Rigidbody2D getPlayerRigidBody()
    {
        return PlayerRB;
    }

    public abstract void AI(float DeltaTime);

    public abstract void AIStart();

    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        PlayerRB = Player.GetComponent<Rigidbody2D>();
        RB.gravityScale = 0f;
        RB.freezeRotation = true;
        RB.drag = 0;
        RB.angularDrag = 0;
        RB.mass = 1;
        AIStart();

        MaxHealth = health;
    }

    private void Update()
    {

    }

    private void FixedUpdate()
    {
        AI(Time.fixedDeltaTime);

        if (flying)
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
                    position = Vector2.Lerp(position, movingToo, movingTooSpeed * Time.fixedDeltaTime);
                    break;
            }
        }
        else
        {
            if (gravityOn)
            {
                if (velocity.y > -gravityTerminalVelocity)
                    velocity = new Vector2(velocity.x, velocity.y - gravity * (Time.fixedDeltaTime / 2));
                if (velocity.y < -gravityTerminalVelocity)
                {
                    velocity = new Vector2(velocity.x, -gravityTerminalVelocity);
                }
            }
        }
    }
}