using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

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
    public bool canMove = true;
	public float speed = 5f;
	public float jumpingPower = 16f;
	public int jumpTime = 50;
	public int health = 100;
	public int maxHealth;
	public int flightTime = 5;
	public float slamSpeed = 15f;
	public float camYOffset = 4;
	public bool camFollowX = true;
	public bool camFollowY = true;
	public float gravityf = 8f;
	public float terminalVel = 8f;
	public bool wings = false;
	public bool fallImmune = false;
	public float safeFallDistance = 25f;
	public float preFallDmgMulti = 10f;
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
	private bool onGround = false, wasGrounded = false;
	private float slamVel = 0f;
	private float jumpVel = 0f;
	private bool hasRevive = false;
	private bool invulnerable = false;
	//private bool iFrameImmune = false;
	//private float iFramesPerSecond = 1f;
	private bool coyoteTicker = false;
	private float coyoteTime = 1f;
	private bool coyoteJump = false;

	[SerializeField] private float lastGroundedY;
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
			Debug.LogError($"Found more than one {name} script loaded");
		}
		instance = this;
		_flightTime = flightTime;
		_jumpTime = jumpTime;
		maxHealth = health;
	}

	public void AI(float DeltaTime) { /**/ }

	private bool isGroundededCheck()
	{
		return Physics2D.OverlapBox(GroundCheck.position, GroundCheck.GetComponent<BoxCollider2D>().size, 0, GroundLayer);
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
		RaycastHit2D Righthit = Physics2D.Raycast(GroundCheck.position, transform.right, 0.75f, GroundLayer);
		RaycastHit2D Lefthit = Physics2D.Raycast(GroundCheck.position, -transform.right, 0.75f, GroundLayer);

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
		Debug.DrawLine(GroundCheck.position, GroundCheck.position + new Vector3(0.75f, 0), Color.red);
		Debug.DrawLine(GroundCheck.position, GroundCheck.position - new Vector3(0.75f, 0), Color.red);

		move = 0;
		if (Input.GetAxisRaw("Horizontal") != 0)
			move = Input.GetAxisRaw("Horizontal");

		if (Input.GetButtonDown("Jump"))
		{
			if (onGround || onSlope)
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
                if (onGround || onSlope)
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
		if (camFollowX)
			Camera.main.transform.position = new Vector3(transform.position.x, Camera.main.transform.position.y, -10);
		if (camFollowY)
			Camera.main.transform.position = new Vector3(Camera.main.transform.position.x, transform.position.y + camYOffset, -10);
	}

	private void FixedUpdate()
	{
		acceleration = speed / accelerationCoefficient;

		if (canMove)
		{
			if (move > 0)
			{
				currentSpeed = Mathf.MoveTowards(currentSpeed, speed, acceleration);
				flipped = false;
				transform.localScale = new Vector2(1, 1);
			}
			else if (move < 0)
			{
				currentSpeed = Mathf.MoveTowards(currentSpeed, -speed, acceleration);
				flipped = true;
				transform.localScale = new Vector2(-1, 1);
			}
			else
				currentSpeed = Mathf.MoveTowards(currentSpeed, 0, acceleration);
		}

		if (onSlope && onGround)
		{
			velocity = Vector2.zero;
			if (!HorizontalSlopeCheck())
			{
				position = new Vector2(position.x, GroundCheck.position.y + 1.375f);
			}
		}

		onSlope = HorizontalSlopeCheck();
		onGround = isGroundededCheck();


		if (onGround || onSlope)
		{
			coyoteTime = maxCoyoteTime;
			_flightTime = flightTime;
			_jumpTime = jumpTime;
			if (!wasGrounded)
			{
				wasGrounded = true;
				if (lastGroundedY > gameObject.transform.position.y)
				{
					float falldmgmulti = 1f;
					if (slam)
						falldmgmulti = slamSpeed/10;
					if (wings || fallImmune)
						falldmgmulti = 0f;
					float falldmg = (preFallDmgMulti*((lastGroundedY-gameObject.transform.position.y)-safeFallDistance))*falldmgmulti;
					if (falldmg >= 1)
					{
						damage(falldmg);
					}
				}
			}
			lastGroundedY = gameObject.transform.position.y;
		}
		else if (wasGrounded)
		{
			wasGrounded = false;
		}

		// left-right movement
		if (onSlope && onGround && !jump && isRightClearForSlope() && isLeftClearForSlope())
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
				lastGroundedY = gameObject.transform.position.y;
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
			if (slamVel > -slamSpeed)
				slamVel -= slamSpeed / 10f;
			velocity = new Vector2(velocity.x, slamVel);
		}

		// gravity
		if (velocity.y > -terminalVel && !onSlope && !jump && !slam)
			velocity = EntityHelper.gravityCalculator(velocity, gravityf, Time.fixedDeltaTime, terminalVel);
	}

	public void setHealth(float health)
	{
		if (health > maxHealth)
		{
			this.health = maxHealth;
		}
		else this.health = Mathf.FloorToInt(health);
	}

	public void damage(float damage)
	{
		if (!invulnerable)
		{
			FMODUnity.EventReference[] hitEvents = {
				FMODEvents.instance.PlayerHit1, 
				FMODEvents.instance.PlayerHit2, 
				FMODEvents.instance.PlayerHit3};
			AudioManager.instance.PlayOneShot(hitEvents[(new System.Random()).Next(hitEvents.Length)]);
			health = Mathf.FloorToInt(health - damage);
			if (health <= 0 && !hasRevive)
				Jerma();
			else{}
		}
	}
	
	public void Jerma()
	{
		SceneManager.LoadSceneAsync("Dead");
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
