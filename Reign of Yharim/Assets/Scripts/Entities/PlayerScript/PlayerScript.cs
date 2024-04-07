using System;
using System.Collections;
using UnityEngine;
using UnityEditor;

[System.Serializable] public class SpawnPoint
{
	public Vector2 savePosition;
	public SceneAsset saveScene;
}

public class PlayerScript : MonoBehaviour, IEntity
{
	public static PlayerScript instance;
	public SpawnPoint playerSpawn;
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
	public float acceleration = 0;
	public float currentSpeed = 0;
	public bool flipped = false;
	public float accelerationCoefficient = 15f;
	public bool invulnerable = false;
	public bool iFrameImmune = false;
	
	private float move = 0f;
	private bool jump = false;
	private bool slam = false;
	private int _flightTime;
	private int _jumpTime;
	private RaycastHit2D horizontalSlopeHit;
	private readonly float MAX_ANGLE = 50f;
	private bool onSlope = false;
	private bool onGround = false;
	private bool wasGrounded = false;
	private float slamVel = 0f;
	private float jumpVel = 0f;
	private float iFrames = 1f;
	private bool hasRevive = false;

	[SerializeField] private Vector3 lastGroundedPos;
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
		Debug.DrawLine(GroundCheck.position, GroundCheck.position + new Vector3(1.1f, 0), Color.red);
		Debug.DrawLine(GroundCheck.position, GroundCheck.position - new Vector3(1.1f, 0), Color.red);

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
		acceleration = speed / accelerationCoefficient;

		if (canMove)
		{
			if (move > 0)
			{
				currentSpeed = Mathf.MoveTowards(currentSpeed, speed, acceleration);
				flipped = false;
			}
			else if (move < 0)
			{
				currentSpeed = Mathf.MoveTowards(currentSpeed, -speed, acceleration);
				flipped = true;
			}
			else
				currentSpeed = Mathf.MoveTowards(currentSpeed, 0, acceleration);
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
			if (!wasGrounded)
			{
				wasGrounded = true;
				if (lastGroundedPos.y > gameObject.transform.position.y)
				{
					float falldmgmulti = 1f;
					if (slam)
						falldmgmulti = slamSpeed/10;
					if (wings || fallImmune)
						falldmgmulti = 0f;
					float falldmg = (10f*((lastGroundedPos.y-gameObject.transform.position.y)-25f))*falldmgmulti;
					if (falldmg >= 1)
						damage(falldmg);
				}
			}
			lastGroundedPos = gameObject.transform.position;
		}
		else if (wasGrounded)
		{
			wasGrounded = false;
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
		if (jump && canMove)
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
		Debug.Log($"-{damage} health, ouch!");
		if (!invulnerable)
		{
			if (!iFrameImmune)
			{
				FMODUnity.EventReference[] hitEvents = {
					FMODEvents.instance.PlayerHit1, 
					FMODEvents.instance.PlayerHit2, 
					FMODEvents.instance.PlayerHit3};
				AudioManager.instance.PlayOneShot(hitEvents[(new System.Random()).Next(hitEvents.Length)]);
				health = Mathf.FloorToInt(health - damage);
				if (health <= 0 && !hasRevive)
					Jerma();
				StartCoroutine(Immunity());
			}
		}
	}

	public void Jerma()
	{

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
	public IEnumerator Immunity()
	{
		iFrameImmune = true;
		yield return new WaitForSeconds(iFrames);
		iFrameImmune = false;
	}
}
