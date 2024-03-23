using UnityEngine;

public class PlayerScript : MonoBehaviour, IEntity
{
    public Vector2 velocity
    {
        get => RB.velocity;
        set => RB.velocity = value;
    }
    public bool canMove;
    public float speed = 5f;
    public float jumpingPower = 16f;
    public int jumpTime = 50;
    public int health = 100;
    public int flightTime = 5;
    public float slamSpeed = 15f;
    public float camYOffset = 4;
    public float gravityf = 8f;
    public float terminalVel = 8f;
    public bool wings = false;

    private bool flipped = false;
    private float move = 0f;
    private bool jump = false;
    private bool slam = false;
    private int _flightTime;
    private int _jumpTime;
    private RaycastHit2D horizontalSlopeHit;
    private readonly float MAX_ANGLE = 50f;
    private bool onSlope = false;
    private bool onGround = false;
    private float slamVel = 0f;
    private float jumpVel = 0f;
    [Range(0, 2)]public float acceleration = 1;
    [Range(0, 2)]public float deacceleration = 1;

    [SerializeField] private Rigidbody2D RB;
    [SerializeField] private Transform GroundCheck;
    [SerializeField] private LayerMask GroundLayer;
    [SerializeField] private PhysicsMaterial2D MaxFriction;
    [SerializeField] private PhysicsMaterial2D ZeroFriction;
    [SerializeField] private BoxCollider2D BoxCollider;

    public SpriteRenderer SpriteRenderer => GetComponent<SpriteRenderer>();

    private void Start()
    {
        _flightTime = flightTime;
        _jumpTime = jumpTime;
    }

    public void AI(float DeltaTime) { /**/ }

    private bool isGroundededCheck()
    {
        return Physics2D.OverlapBox(GroundCheck.position, new Vector2(1.95f, 0.5f), 0, GroundLayer);
    }

    private bool HorizontalSlopeCheck()
    {
        RaycastHit2D Righthit = Physics2D.Raycast(GroundCheck.position, transform.right, 1.25f, GroundLayer);
        RaycastHit2D Lefthit = Physics2D.Raycast(GroundCheck.position, -transform.right, 1.25f, GroundLayer);

        if (Righthit)
        {
            horizontalSlopeHit = Righthit;
            if (Vector2.Angle(Righthit.normal, Vector2.up) < MAX_ANGLE)
                return isGroundededCheck();
        }
        else if (Lefthit)
        {
            horizontalSlopeHit = Lefthit;
            if (Vector2.Angle(Lefthit.normal, Vector2.up) < MAX_ANGLE)
                return isGroundededCheck();
        }
        return false;
    }

    private void Update()
    {
        if(canMove){  

            if(Input.GetAxisRaw("Horizontal") == Mathf.Sign(move))
                move = Mathf.SmoothStep(move, Input.GetAxisRaw("Horizontal"), acceleration);
            else 
                move = Mathf.SmoothStep(move, Input.GetAxisRaw("Horizontal"), deacceleration);

            if (Input.GetButtonDown("Jump") && (onGround || onSlope))
            {
                jumpVel = jumpingPower;
                jump = true;
            }
            if (Input.GetButtonUp("Jump"))
                jump = false;
            if (Input.GetButtonDown("Vertical") && Input.GetAxis("Vertical") < 0)
            {
                slamVel = velocity.y;
                slam = true;
            }
            if (Input.GetButtonUp("Vertical") && Input.GetAxis("Vertical") < 0)
                slam = false;
        }
        else{
            move = 0;
            slam = false;
            jump = false;
        }
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y + camYOffset, -10);
    }

    private void FixedUpdate()
    {
        Debug.DrawLine(GroundCheck.position, GroundCheck.position + new Vector3(1.25f, 0), Color.red);
        Debug.DrawLine(GroundCheck.position, GroundCheck.position - new Vector3(1.25f, 0), Color.red);
        Debug.DrawLine(new Vector2(GroundCheck.position.x + 1, GroundCheck.position.y), new Vector2(GroundCheck.position.x + 1, GroundCheck.position.y - .5f), Color.red);
        Debug.DrawLine(new Vector2(GroundCheck.position.x - 1, GroundCheck.position.y), new Vector2(GroundCheck.position.x - 1, GroundCheck.position.y - .5f), Color.red);

        if (onSlope && onGround)
        {
            Debug.Log("onSlope");
            velocity = Vector2.zero;
            if (!HorizontalSlopeCheck())
            {
                RB.position = new Vector2(RB.position.x, GroundCheck.position.y + 1.46f);
                Debug.Log("leftSlope");
            }
        }

        onSlope = HorizontalSlopeCheck();
        onGround = isGroundededCheck();

        if (onGround || onSlope)
        {
            _flightTime = flightTime;
            _jumpTime = jumpTime;
        }

        // left-right movement
        if (onSlope && onGround && !jump)
        {
            Vector2 slopeNormalPerp = Vector2.Perpendicular(horizontalSlopeHit.normal).normalized;
            Debug.Log("x: " + slopeNormalPerp.x + "y: " + slopeNormalPerp.y);
            velocity = new Vector2(move * speed * -slopeNormalPerp.x, move * speed * -slopeNormalPerp.y);
        }
        else velocity = new Vector2(move * speed, velocity.y);

        // jump-flight code
        if (jump)
        {
            if (wings && _flightTime > 0)
            {
                // TODO: wing flight n such
                _flightTime--;
                if (_flightTime <= 0)
                    jump = false;
            }
            else
            if (jump && _jumpTime > 0)
            {
                velocity = new Vector2(velocity.x, jumpVel);

                _jumpTime--;
                if (_jumpTime <= 0)
                    jump = false;
            }
        }

        // slam code
        if (slam && !onSlope)
        {
            if (slamVel > -slamSpeed)
                slamVel -= slamSpeed / 10f;
            velocity = new Vector2(velocity.x, slamVel);
        }

        // gravity
        if (velocity.y > -terminalVel && !onSlope && !jump)
            velocity = new Vector2(velocity.x, velocity.y - gravityf * (Time.fixedDeltaTime / 2));
        if (velocity.y < -terminalVel && !slam && !jump)
        {
            velocity = new Vector2(velocity.x, -terminalVel);
        }
    }
}
