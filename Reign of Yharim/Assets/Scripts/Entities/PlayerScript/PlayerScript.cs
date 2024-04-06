using System.Collections;
using UnityEngine;

public class PlayerScript : MonoBehaviour, IEntity
{
	public static PlayerScript instance;
	public Vector2 velocity
	{
		get => RB.velocity;
		set => RB.velocity = value;
	}
    public Vector2 position
    {
        get => RB.position;
        set => RB.position = value;
    }
    public Health Health;
    public bool canMove = true;
	public float speed = 5f;
	public float jumpingPower = 16f;
	public int jumpTime = 50;
	public int flightTime = 5;
	public float slamSpeed = 15f;
	public float gravityf = 8f;
	public float terminalVel = 8f;
	public bool wings = false;
	public float acceleration = 0;
	public float currentSpeed = 0;
	public bool flipped = false;
	public float accelerationCoefficient = 15f;
    public float maxCoyoteTime = 1f;
	public float XKnockback = 25f;
    public float YKnockback = 25f;
	public float YKnockbackJumpUp = 10f;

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
	private bool coyoteTicker = false;
	private float coyoteTime = 1f;
	private bool coyoteJump = false;

	[SerializeField] private Rigidbody2D RB;
	[SerializeField] private BoxCollider2D GroundCheck;
	[SerializeField] private BoxCollider2D PlayerCollider;
	[SerializeField] private BoxCollider2D LeftCheck;
	[SerializeField] private BoxCollider2D RightCheck;
	[SerializeField] private LayerMask GroundLayer;

	public SpriteRenderer SpriteRenderer => GetComponent<SpriteRenderer>();

	private void Start()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {name} script loaded");
		}
		instance = this;
		_flightTime = flightTime;
		_jumpTime = jumpTime;
	}

	public void AI(float DeltaTime) { /**/ }

	private bool isGroundededCheck()
	{
		return GroundCheck.IsTouchingLayers(GroundLayer);
	}

	private bool isLeftClearForSlope()
	{
		return !LeftCheck.IsTouchingLayers(GroundLayer);
	}

	private bool isRightClearForSlope()
	{
		return !RightCheck.IsTouchingLayers(GroundLayer);
	}

	private bool HorizontalSlopeCheck()
	{
		RaycastHit2D Righthit = Physics2D.Raycast(GroundCheck.transform.position, transform.right, 1.1f, GroundLayer);
		RaycastHit2D Lefthit = Physics2D.Raycast(GroundCheck.transform.position, -transform.right, 1.1f, GroundLayer);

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
		Debug.DrawLine(GroundCheck.transform.position, GroundCheck.transform.position + new Vector3(1.1f, 0), Color.red);
		Debug.DrawLine(GroundCheck.transform.position, GroundCheck.transform.position - new Vector3(1.1f, 0), Color.red);

        move = Input.GetAxisRaw("Horizontal");

		if (Input.GetButtonDown("Jump"))
		{
			if (onGround)
			{
				jumpVel = jumpingPower;
				jump = true;
			} else
			{
				coyoteTicker = true;
			}
		}

        if (!Input.GetButton("Jump") && !coyoteTicker)
            jump = false;

        if (coyoteTicker)
		{
            if (coyoteTime > 0)
            {
                coyoteTime -= Time.deltaTime;
                if (onGround)
                {
                    jumpVel = jumpingPower;
                    jump = true;
                    coyoteTicker = false;
                    coyoteJump = true;
                }
            }
            else coyoteTicker = false;
        }
		
		if (Input.GetButtonDown("Vertical") && Input.GetAxis("Vertical") < 0)
		{
			slamVel = velocity.y;
			slam = true;
		}
		if (Input.GetButtonUp("Vertical") && Input.GetAxis("Vertical") < 0)
			slam = false;
	}

	private void FixedUpdate()
	{
		acceleration = speed / accelerationCoefficient;

		if (canMove)
		{
            currentSpeed = Mathf.MoveTowards(currentSpeed, move * speed, acceleration);
            flipped = move < 0;
		}

		if (onSlope && onGround)
		{
			velocity = Vector2.zero;
			if (!HorizontalSlopeCheck())
			{
				position = new Vector2(position.x, GroundCheck.transform.position.y + 1.46f);
			}
		}

		onSlope = HorizontalSlopeCheck();
		onGround = isGroundededCheck();

		onSlope &= onGround;


		if (onGround)
		{
			coyoteTime = maxCoyoteTime;
			_flightTime = flightTime;
			_jumpTime = jumpTime;
		}

		// left-right movement
		if (onSlope && !jump && isRightClearForSlope() && isLeftClearForSlope())
		{
			Vector2 slopeNormalPerp = Vector2.Perpendicular(horizontalSlopeHit.normal).normalized;

			velocity = new Vector2(currentSpeed * -slopeNormalPerp.x, currentSpeed * -slopeNormalPerp.y);
		}
		else velocity = new Vector2(currentSpeed, velocity.y);

		// jump-flight code
		if (canMove)
        {
            if (wings && _flightTime > 0)
            {
                // TODO: wing flight n such
                _flightTime--;
                if (_flightTime <= 0)
                    jump = false;
            }
            else if ((jump && _jumpTime > 0) || coyoteJump)
            {
                velocity = new Vector2(velocity.x, jumpVel);
				coyoteJump = false;
				_jumpTime--;
				if (_jumpTime <= 0)
					jump = false;
			}
		}

		// slam code
		if (slam && !onSlope)
		{
			slamVel = Mathf.MoveTowards(slamVel, -slamSpeed, slamSpeed/10);
			velocity = new Vector2(velocity.x, slamVel);
		}

		// gravity
		if (!onSlope && !jump && !slam)
			velocity = EntityHelper.gravityCalculator(velocity, gravityf, Time.fixedDeltaTime, terminalVel);
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent(out EventTrigger trig))
		{
			trig.TriggerEnter(collision);
		}
	}

	public void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent(out EventTrigger trig))
		{
			trig.TriggerExit(collision);
		}
	}
	
	public void OnTriggerStay2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent(out EventTrigger trig))
		{
			trig.TriggerStay(collision);
		}
	}
}
