using UnityEngine;

public class PlayerScript : MonoBehaviour, IEntity
{
    public static PlayerScript instance;
    public Vector2 velocity
    {
        get => RB.velocity;
        set => RB.velocity = value;
    }
    public bool canMove = true;
    public float speed = 5f;
    public float jumpingPower = 16f;
    public int jumpTime = 50;
    public int health = 100;
    public int flightTime = 5;
    public float slamSpeed = 15f;
    public float camYOffset = 4;
    public bool camFollowX = true;
    public bool camFollowY = true;
    public float gravityf = 8f;
    public float terminalVel = 8f;
    public bool wings = false;
    public float acceleration = 0;
    public float currentSpeed = 0;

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

    [SerializeField] private Rigidbody2D RB;
    [SerializeField] private Transform GroundCheck;
    [SerializeField] private LayerMask GroundLayer;
    [SerializeField] private BoxCollider2D BoxCollider;
    [SerializeField] private Transform LeftCheck;
    [SerializeField] private Transform RightCheck;

    public SpriteRenderer SpriteRenderer => GetComponent<SpriteRenderer>();

    private void Start()
    {
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
        _flightTime = flightTime;
        _jumpTime = jumpTime;
    }

    public void AI(float DeltaTime) { /**/ }

    private bool isGroundededCheck()
    {
        return Physics2D.OverlapBox(GroundCheck.position, new Vector2(1.95f, 0.5f), 0, GroundLayer);
    }

    private bool isLeftClearForSlope()
    {
        return !Physics2D.OverlapBox(LeftCheck.position, new Vector2(1, 2.5f), 0, GroundLayer);
    }

    private bool isRightClearForSlope()
    {
        return !Physics2D.OverlapBox(RightCheck.position, new Vector2(1, 2.5f), 0, GroundLayer);
    }

    private bool HorizontalSlopeCheck()
    {
        RaycastHit2D Righthit = Physics2D.Raycast(GroundCheck.position, transform.right, 1.1f, GroundLayer);
        RaycastHit2D Lefthit = Physics2D.Raycast(GroundCheck.position, -transform.right, 1.1f, GroundLayer);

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
        move = 0;
        if (Input.GetAxisRaw("Horizontal") != 0)
            move = Input.GetAxisRaw("Horizontal");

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
        if (camFollowX)
            Camera.main.transform.position = new Vector3 (transform.position.x, Camera.main.transform.position.y, -10);
        if (camFollowY)
            Camera.main.transform.position = new Vector3(Camera.main.transform.position.x, transform.position.y + camYOffset, -10);
    }

    private void FixedUpdate()
    {
        Debug.DrawLine(GroundCheck.position, GroundCheck.position + new Vector3(1.1f, 0), Color.red);
        Debug.DrawLine(GroundCheck.position, GroundCheck.position - new Vector3(1.1f, 0), Color.red);

        acceleration = speed / 10f;

        Debug.Log(move);
        if (canMove)
        {
            if (move > 0)
            {
                if (speed > currentSpeed)
                {
                    currentSpeed += acceleration;
                }
                else
                {
                    currentSpeed -= acceleration;
                }
            }
            else if (move < 0)
            {
                if (-speed < currentSpeed)
                {
                    currentSpeed -= acceleration;
                }
                else
                {
                    currentSpeed += acceleration;
                }
            }
            else
            {
                if (currentSpeed < 0)
                {
                    currentSpeed += acceleration;
                }
                else if (currentSpeed > 0)
                {
                    currentSpeed -= acceleration;
                }
            }
        }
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
        if (onSlope && onGround && !jump && isRightClearForSlope() && isLeftClearForSlope())
        {
            Vector2 slopeNormalPerp = Vector2.Perpendicular(horizontalSlopeHit.normal).normalized;
            Debug.Log("x: " + slopeNormalPerp.x + "y: " + slopeNormalPerp.y);

            velocity = new Vector2(currentSpeed * -slopeNormalPerp.x, currentSpeed * -slopeNormalPerp.y);
        }
        else velocity = new Vector2(currentSpeed, velocity.y);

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
    public void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent<Trigger>(out Trigger trig))
			trig.TriggerEnter2D(collision);
	}

	public void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent<Trigger>(out Trigger trig))
			trig.TriggerExit2D(collision);
	}
    
    public void OnTriggerStay2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent<Trigger>(out Trigger trig))
			trig.TriggerStay2D(collision);
	}
}
