using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using FMODUnity;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {

    public PlayerScript playerScript;

    private int move = 0;
    [HideInInspector] public bool canMove = true;
    private bool IsJumpKeyDown = false;
    private float verticalAxes = 0;

    [Header("Walking")]
    public float baseMoveSpeed = 5;
    public float moveSpeed = 5;
    public float baseAccelerationCoefficient = 15;
    public float accelerationCoefficient = 15;

    [Header("Gravity")]
    public float gravityf = 8;
    public float terminalVel = 8;

    [Header("Water")]
    public float breathDepth = 0.5f;
    [HideInInspector] public bool canBreath = true;
    public float swimmingDepth = 0.6f;
    [HideInInspector] public bool isSwimming = false;
    public bool inWater = false;
    private float _waterDepth = 0;
    public float waterDepth
    {
        get => _waterDepth;
        set{
            _waterDepth = value;
            canBreath = _waterDepth > breathDepth;
            isSwimming = _waterDepth > swimmingDepth;
        }
    }
    public float waterMoveSpeed = 10;
    public float waterAcelerationCoefficient = 20;
    public float waterTerminalVel = 5;
    public float waterGravity = 20;
    public float waterFallDeacc = 120;
    public float swimSpeed = 6;
    public float swimAccel = 10;

    [Header("Jump")]
    public float jumpVel = 16;
    public int baseJumpTime = 50;
    public int jumpTime = 50;
    [HideInInspector] public bool isJumping = false;
    [HideInInspector] public bool jumped = false;

    [Header("Flight")]
    [HideInInspector] public bool isFlying = false;
    public int flightTime = 5;
    public float maxFlightSpeed;
    public float flightAcceleration;
    [HideInInspector] public bool hasWings = false;

    [Header("Slam")]
    public float slamSpeed = 15f;
    public float slamAcceleration = 1.5f;
    private bool isSlamming = false;

    [Header("CoyoteTime")]
    public float coyoteTimeDuration = 1;
    [HideInInspector] public bool CoyoteTickerOn = false;
    [HideInInspector] public bool CoyoteTime = false;
    [HideInInspector] public bool CoyoteJump = false;

    [Header("Fall Damage")]
    public float preFallDmgMulti = 10f;
    public bool fallImmune = false;
	public float safeFallDistance = 25f;

    private bool _isGrounded = false;
    [SerializeField] private float lastGroundedY;
    public bool isGrounded
    {
        get => _isGrounded;
        set{
            if(_isGrounded == true)
            {
                if(value == false)
                {
                    lastGroundedY = hitBox.bounds.center.y;
                }
            }
            else
            {
                if(value == true && !inWater) FallDamage(lastGroundedY);
            }

            _isGrounded = value;
        }
    }
    
    [Header("Slope angle")]
    private bool isOnSteepSlope;
    public float maxSlopeAngle;
    public float wallAngle;

    [Header("Physics stuff")]
    public Rigidbody2D rb;
    public Vector2 velocity;
    private float desiredSpeed;
    public LayerMask groundMask;
    public BoxCollider2D hitBox;
    public int maxDepth = 10;
    public float skinWidth;
    private const float precision = 0.001f;



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hitBox = GetComponent<BoxCollider2D>();
        playerScript = GetComponent<PlayerScript>();
    }

	
	void Update () {
        move = (int)Input.GetAxisRaw("Horizontal") * (canMove ? 1:0);

        IsJumpKeyDown = Input.GetButton("Jump") && canMove;

        if (Input.GetButtonDown("Jump") && isGrounded && canMove)
        {
            jumped = true;
        }
        if (Input.GetButtonDown("Jump") && !isGrounded && canMove && !CoyoteTickerOn)
        {
            CoyoteTickerOn = true;
        }

        verticalAxes = Input.GetAxis("Vertical") * (canMove ? 1:0);
    }

    private void FixedUpdate()
    {
        float actualSpeed = (isGrounded || isOnSteepSlope) ? Mathf.Sign(velocity.x) * velocity.magnitude : velocity.x;
        float accelChange = inWater ? accelerationCoefficient/waterAcelerationCoefficient : 1;
        float moveSpeedChange = inWater ? waterMoveSpeed/moveSpeed : 1;
        if (move > 0)
        {
            playerScript.flipped = false;
            
            desiredSpeed = Mathf.MoveTowards(actualSpeed, moveSpeed * moveSpeedChange, moveSpeed / accelerationCoefficient * accelChange);
        }
        else if (move < 0)
        {
            playerScript.flipped = true;
            desiredSpeed = Mathf.MoveTowards(actualSpeed, -moveSpeed * moveSpeedChange, moveSpeed / accelerationCoefficient * accelChange);
        }
        else
        {
            //not 0 to keep the sign of the previous speed
            desiredSpeed = Mathf.MoveTowards(actualSpeed, Mathf.Sign(desiredSpeed) * Mathf.Epsilon, moveSpeed / accelerationCoefficient * accelChange);
        }
        //print(desiredSpeed);

        if(IsJumpKeyDown && isSwimming)
        {
            isGrounded = false;
            velocity.y = Mathf.MoveTowards(velocity.y, swimSpeed, swimAccel);
        }

        if ((jumped || CoyoteJump) && isGrounded && !isSwimming)
        {
            CoyoteTickerOn = false;
            CoyoteJump = false;
            CoyoteTime = false;
            isGrounded = false;
            isJumping = true;
            StartCoroutine(Jump(jumpTime, jumpVel));
        }

        if (CoyoteTickerOn && !CoyoteTime)
        {
            CoyoteJump = true;
            CoyoteTime = true;

            StartCoroutine(CoyoteTicker(coyoteTimeDuration));
        }

        if (hasWings && verticalAxes > 0 && !(isJumping || isSlamming || isGrounded || !isFlying))
        {
            isFlying = true;
            StartCoroutine(Flight(flightTime, maxFlightSpeed, flightAcceleration));
        }
        else if (verticalAxes < 0 && !(isJumping || isSlamming || isGrounded || isFlying || inWater))
        {
            isSlamming = true;
            StartCoroutine(Slam(-slamSpeed, slamAcceleration));
        }


        if (isGrounded || isOnSteepSlope) 
        {
            CoyoteTickerOn = false;
            CoyoteJump = false;
            CoyoteTime = false;

            RaycastHit2D collision = Physics2D.BoxCast(hitBox.bounds.center, hitBox.size, 0, Vector2.down, 0.9f, groundMask);
            if(collision.collider)
            {
                //Debug.DrawLine(hitBox.bounds.center, collision.point, Color.blue);


                float maxDistance = Mathf.Max(velocity.magnitude, Mathf.Abs(desiredSpeed)) * Time.fixedDeltaTime;
                int direction = (int)Mathf.Sign(desiredSpeed);
                List<Vector2> points = GetPath(collision.point, maxDistance, collision.collider.GetComponent<CompositeCollider2D>(), direction);
                rb.MovePosition(CollideAndSlide(collision.centroid + skinWidth*Vector2.up/2, maxDistance, points) - hitBox.offset);
                
            }
            else 
            {
                isGrounded = false;
            }
        }
        else
        {
            if(!isJumping && !isSlamming && !isFlying) 
            { 
                if(!inWater) velocity.y = Mathf.MoveTowards(velocity.y, -terminalVel, gravityf*Time.fixedDeltaTime/2);
                else 
                {
                    if(velocity.y > -waterTerminalVel) velocity.y = Mathf.MoveTowards(velocity.y, -waterTerminalVel, waterGravity*Time.fixedDeltaTime/2);
                    else velocity.y = Mathf.MoveTowards(velocity.y, -waterTerminalVel, waterFallDeacc*Time.fixedDeltaTime/2);
                }
            }

            float maxDistance = Mathf.Max(velocity.magnitude, Mathf.Abs(desiredSpeed)) * Time.fixedDeltaTime;

            rb.MovePosition(CollideAndSlide(hitBox.bounds.center, maxDistance, new()) - hitBox.offset);
        }
    }

    private IEnumerator CoyoteTicker(float tickerTime)
    {
        while (tickerTime >= 0)
        {
            tickerTime -= Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        CoyoteTickerOn = false;
        CoyoteJump = false;
        CoyoteTime = false;
    }
    private IEnumerator Jump(float time, float speed)
    {
        velocity.y = Mathf.Max(speed, velocity.y);
        while(time >= 0 && IsJumpKeyDown && isJumping && !areSimilar(velocity.y, 0))
        {
            time--;
            lastGroundedY = hitBox.bounds.center.y;
            velocity.y = Mathf.Max(speed, velocity.y);
            yield return new WaitForFixedUpdate();
        }
        isJumping = false;
        jumped = false;
    }

    private IEnumerator Flight(int time, float speed, float accel)
    {
        while(time >= 0 && Input.GetAxis("Vertical") > 0 && isFlying)
        {
            time--; 
            lastGroundedY = hitBox.bounds.center.y;
            velocity.y = Mathf.MoveTowards(velocity.y, speed, accel);
            yield return new WaitForFixedUpdate();
        }
        isFlying = false;
    }

    private IEnumerator Slam(float speed, float accel)
    {
        while(Input.GetAxis("Vertical")<0 && isSlamming && !isGrounded)
        {
            velocity.y = Mathf.MoveTowards(velocity.y, speed, accel);
            yield return new WaitForFixedUpdate();
        }
        isSlamming = false;
    }

    private void FallDamage(float lastGroundedY)
    {
        if (lastGroundedY > gameObject.transform.position.y)
		{
			float falldmgmulti = 1f;
			if (isSlamming)
				falldmgmulti = slamSpeed/10;
			if (hasWings || fallImmune)
				falldmgmulti = 0f;
			float falldmg = (preFallDmgMulti*((lastGroundedY-gameObject.transform.position.y)-safeFallDistance))*falldmgmulti;
			if (falldmg >= 1)
			{
				playerScript.damage(falldmg);
			}
		}
    }

    public void Knockback(Vector2 knockbackVector)
    {
        isGrounded = false;
        velocity = knockbackVector;
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Water"))
        {
            inWater = true;
            waterDepth = collision.bounds.max.y - transform.position.y;
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Water"))
        {
            inWater = false;
            waterDepth = 0;
        }
    }









    //Desine sperare qui hic intras
    private Vector2 CollideAndSlide(Vector2 pos, float maxDistance, List<Vector2> keyPoints, int depth = 0)
    {
        
        //print(string.Join(", ", keyPoints));

        if(depth>maxDepth || (areSimilar(maxDistance, 0) || (areSimilar(velocity.x, 0) && areSimilar(velocity.y, 0))) && depth!=0)
        {
            return pos;
        }
        
        float distance;
        Vector2 direction;
        Vector2 normal;
        Vector2 edge;
        if(depth<keyPoints.Count-1)
        {
            edge = keyPoints[depth+1] - keyPoints[depth];
            normal = Vector2.Perpendicular(edge * new Vector2(Mathf.Sign(edge.x), Mathf.Sign(edge.y)));
            float angle = Vector2.Angle(normal, Vector2.up);
            if(angle <= maxSlopeAngle)
            {
                isGrounded = true;
                isOnSteepSlope = false;
            }
            else if(angle <= wallAngle)
            {
                isOnSteepSlope = true;
                isGrounded = false;
            }
            else isGrounded = false;
            Debug.DrawLine(keyPoints[depth], keyPoints[depth+1]);

            //determine the side collider shifts to when on the edge
            int sign;
            if(edge.y<=-precision) sign = (int)Mathf.Sign(velocity.x);
            else if(edge.y>=precision) sign = -(int)Mathf.Sign(velocity.x);
            else if(depth+1<keyPoints.Count-1) sign = (int)(Mathf.Sign(keyPoints[depth+1].y-keyPoints[depth+2].y)*Mathf.Sign(velocity.x));
            else sign = (int)Mathf.Sign(velocity.x);

            Vector2 closestVertexCentroid = keyPoints[depth+1] + new Vector2(sign, 1) * (hitBox.size/2 + Vector2.one*skinWidth);
            Debug.DrawLine(pos, closestVertexCentroid, Color.green); 


            direction = edge.normalized;
            if(direction == Vector2.zero) {direction = (closestVertexCentroid - pos).normalized;  }
            if(direction == Vector2.zero) {direction = velocity.normalized;}
            


            distance = Mathf.Min((closestVertexCentroid - pos).magnitude, maxDistance);
            Debug.DrawRay(closestVertexCentroid, Vector2.up);
            
        }
        else 
        {
            distance = maxDistance;
            velocity.x = desiredSpeed;
            direction = velocity.normalized;
            isOnSteepSlope = false;
            normal = Vector2.zero;
            edge = Vector2.zero;
        }

        if(isOnSteepSlope && edge!=Vector2.zero)
        {
            isGrounded = false;
            velocity = Vector2.Dot(edge.normalized, velocity) * edge.normalized;
            velocity += -Mathf.Sign(edge.y) * 0.5f * edge.normalized;
        }
        
        RaycastHit2D collision = Physics2D.BoxCast(pos, hitBox.size, transform.rotation.eulerAngles.z, direction, distance, groundMask);

        
        
        if(collision.collider)
        {
            
            
            maxDistance -= (pos - collision.centroid).magnitude;


            float angle = Vector2.Angle(collision.normal, Vector2.up);

            if(angle <= maxSlopeAngle)
            {
                velocity = desiredSpeed * -Vector2.Perpendicular(collision.normal);

                isOnSteepSlope = false;
                
                if(!isGrounded)
                {
                    float maxDist = Mathf.Max(velocity.magnitude, Mathf.Abs(desiredSpeed)) * Time.fixedDeltaTime;
                    int dir = (int)Mathf.Sign(desiredSpeed);
                    keyPoints = GetPath(collision.point, maxDist, collision.collider.GetComponent<CompositeCollider2D>(), dir);
                    keyPoints.InsertRange(0, new Vector2[depth+1]);
                }

                isGrounded = true;
            }
            
            else if(angle >= wallAngle) 
                velocity = Vector2.Dot(velocity, Vector2.Perpendicular(collision.normal)) * Vector2.Perpendicular(collision.normal);

            return CollideAndSlide(collision.centroid + collision.normal*skinWidth, maxDistance, keyPoints, depth+1);
        }
        else 
        {
            if(depth<keyPoints.Count-1)
            {
                if(depth == 0 && !isOnSteepSlope) 
                    velocity = Mathf.Abs(desiredSpeed) * direction;

                return CollideAndSlide(pos + direction * distance, maxDistance - distance, keyPoints, depth+1);
            }
            else {return pos + direction*distance;}
        }
        

    }


    private List<Vector2> GetPath(Vector2 point, float maxDistance, CompositeCollider2D composite, int direction, int path = 0)
    {
        List<Vector2> points = new();
        if(!composite) return points;
        

        if(path<composite.pathCount) composite.GetPath(path, points);
        else return points;

        //finding edge that point belongs to
        List<Vector2[]> checkX = new();
        for(int i = 0; i<points.Count-1; i++)
        {
            if((points[i].x-point.x)*(points[i+1].x-point.x)<precision) checkX.Add(new Vector2[]{points[i], points[i+1]});
        }
        List<Vector2[]> checkY = new();
        foreach(Vector2[] i in checkX)
        {
            if((i[0].y-point.y)*(i[1].y-point.y)<precision) checkY.Add(i);
        }
        List<Vector2> edge = null;
        foreach(Vector2[] i in checkY)
        {
            if(Vector2.Distance(i[0], point)+Vector2.Distance(i[1], point) - Vector2.Distance(i[0], i[1])<precision) {edge = i.ToList<Vector2>(); break;}
        }
        


        if(edge is null) return GetPath(point, maxDistance, composite, direction, path+1);

        if(direction*(edge[0].x - edge[1].x)>0) edge.Reverse();

        //if(Vector2.Angle(Vector2.Perpendicular((edge[1] - edge[0])*direction), Vector2.up)>=maxSlopeAngle) return new List<Vector2>();
        
        int index = points.IndexOf(edge[1]);
        int delta = index - points.IndexOf(edge[0]);

        
        maxDistance -= Vector2.Distance(point, edge[^1]);
        while(maxDistance>0)
        {
            
            index = nextIndex(index, delta, points.Count);

            if(Vector2.Angle(Vector2.Perpendicular((points[index] - edge[^1])*direction), Vector2.up)<wallAngle) edge.Add(points[index]);
            else {index -= delta; break;}

            float edgeLength = Vector2.Distance(edge[^2], edge[^1]);
            maxDistance -= edgeLength;
            
        }
        index = nextIndex(index, delta, points.Count);
        if(Vector2.Angle(Vector2.Perpendicular((points[index] - edge[^1])*direction), Vector2.up)<maxSlopeAngle) edge.Add(points[index]);
        return edge;
    }
    private int nextIndex(int index, int delta, int length)
    {
        index += delta;
        if(index == -1) index = length - 1;
        else if(index == length) index = 0;
        return index;
    }

    private bool areSimilar(float x1, float x2)
    {
        return Mathf.Abs(x1 - x2) < precision;
    }
}
