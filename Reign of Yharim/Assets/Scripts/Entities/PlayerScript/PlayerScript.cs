using UnityEngine;

public class PlayerScript : MonoBehaviour, IEntity
{
    public float speed = 5f;
    public float jumpingPower = 16f;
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
    private RaycastHit2D horizontalSlopeHit;
    private readonly float MAX_ANGLE = 50f;
    private bool onSlope = false;
    private float slamVel = 0f;
    private float jumpVel = 0f;

    [SerializeField] private Rigidbody2D RB;
    [SerializeField] private Transform GroundCheck;
    [SerializeField] private LayerMask GroundLayer;
    [SerializeField] private PhysicsMaterial2D MaxFriction;
    [SerializeField] private PhysicsMaterial2D ZeroFriction;

    public SpriteRenderer SpriteRenderer => GetComponent<SpriteRenderer>();

    private void Start()
    {
        _flightTime = flightTime;
    }

    public void AI(float DeltaTime) { /**/ }

    private bool isGrounded()
    {
        return Physics2D.OverlapCapsule(GroundCheck.position, new Vector2(1f, 0.1f), CapsuleDirection2D.Horizontal, 0, GroundLayer);
    }

    private bool HorizontalSlopeCheck()
    {
        RaycastHit2D Righthit = Physics2D.Raycast(GroundCheck.position + new Vector3(0, 0), transform.right, 0.55f, GroundLayer);
        RaycastHit2D Lefthit = Physics2D.Raycast(GroundCheck.position + new Vector3(0, 0), -transform.right, 0.55f, GroundLayer);

        if (Righthit)
        {
            horizontalSlopeHit = Righthit;
            if (Vector2.Angle(Righthit.normal, Vector2.up) < MAX_ANGLE)
                return true;
        }
        else if (Lefthit)
        {
            horizontalSlopeHit = Lefthit;
            if (Vector2.Angle(Lefthit.normal, Vector2.up) < MAX_ANGLE)
                return true;
        }
        return false;
    }

    private void Update()
    {
        move = Input.GetAxis("Horizontal");
        bool grounded = isGrounded();

        if (grounded)
            _flightTime = flightTime;
        if (Input.GetButtonDown("Jump") && grounded)
        {
            jumpVel = jumpingPower;
            jump = true;
        }
        if (Input.GetButtonUp("Jump"))
            jump = false;
        if (Input.GetButtonDown("Vertical") && Input.GetAxis("Vertical") < 0)
            slam = true;
        if (Input.GetButtonUp("Vertical") && Input.GetAxis("Vertical") < 0)
        {
            slamVel = RB.velocity.y;
            slam = false;
        }

        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y + camYOffset, -10);
    }

    private void FixedUpdate()
    {
        Debug.DrawLine(GroundCheck.position + new Vector3(0, 0f), GroundCheck.position + new Vector3(0.55f, 0), Color.red);
        Debug.DrawLine(GroundCheck.position + new Vector3(0, 0f), GroundCheck.position + new Vector3(-0.55f, 0), Color.red);

        if (onSlope)
        {
            RB.velocity = new Vector2(RB.velocity.x, 0);
            onSlope = false;
            if (!HorizontalSlopeCheck())
            {
                RB.position = new Vector2(RB.position.x, horizontalSlopeHit.point.y + 1.77475f);
            }
        }

        // left-right movement
        if (HorizontalSlopeCheck() && !jump)
        {
            onSlope = true;
            Debug.Log("HorizontalSlope");
            Vector2 slopeNormalPerp = Vector2.Perpendicular(horizontalSlopeHit.normal).normalized;
            RB.velocity = new Vector2(move * speed * -slopeNormalPerp.x, move * speed * -slopeNormalPerp.y);
        }
        else RB.velocity = new Vector2(move * speed, RB.velocity.y);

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
            if (jump && _flightTime > 0)
            {
                RB.velocity = new Vector2(RB.velocity.x, jumpVel);

                if (jumpVel > terminalVel / 2)
                {
                    jumpVel -= jumpingPower / flightTime;
                } else
                    jump = false;
            }
        }

        // slam code
        if (slam && !onSlope)
        {
            if (slamVel < slamSpeed)
            {
                slamVel += slamSpeed / 10f;
            }
            RB.velocity = new Vector2(RB.velocity.x, -slamVel);
        }

        // gravity
        if (RB.velocity.y > -terminalVel && !onSlope)
            RB.velocity = new Vector2(RB.velocity.x, RB.velocity.y - gravityf * (Time.fixedDeltaTime / 2));
        if (RB.velocity.y < -terminalVel && !slam)
        {
            RB.velocity = new Vector2(RB.velocity.x, -terminalVel);
        }
    }
}
