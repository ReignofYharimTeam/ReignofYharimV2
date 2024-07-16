using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SlimeNPC : NPC
{
    [SerializeField] private float SightDistance;
    [SerializeField] private float AnimationSpeed;
    [SerializeField] private float JumpCooldown;
    [SerializeField] private float JumpStrenght;
    [SerializeField] private float JumpStrenghtXAxis;
    [SerializeField] private GameObject Alarm;
    [SerializeField] private HostileProjectile proj;
    private Vector2 SpawnPosition;
    private int Direction;
    private int Slides = 0;
    private bool Calm = true;
    private bool ActionFlag = false;
    private Animator SlimeAnim;
    private Vector2 RayDir;
    private LayerMask groundLayer;
    private bool Grounded;

    public override void AIStart()
    {
        Alarm.SetActive(false);
        Calm = true;
        Slides = 0;
        ActionFlag = false;
        RayDir = new Vector2(0, -1);
        groundLayer = 1 << LayerMask.NameToLayer("Ground");
        SlimeAnim = GetComponent<Animator>();
        Direction = (Random.Range(0, 2) * 2) - 1;
        SpawnPosition = position;
        SlimeAnim.speed = AnimationSpeed;
        Gravity(true);
    }

    public override void AI(float DeltaTime)
    {
        //Checking if Slime is on the ground
        RaycastHit2D hit = Physics2D.Raycast(Collider.bounds.center - new Vector3(1, 0, 0), RayDir, 0.85f, groundLayer);
        RaycastHit2D hit2 = Physics2D.Raycast(Collider.bounds.center + new Vector3(1, 0, 0), RayDir, 0.85f, groundLayer);
        Grounded = (hit.collider != null || hit2.collider != null);
        if(Grounded) velocity = new Vector2(velocity.x * 0.9f, velocity.y); //Stopping from sliding too much

        Debug.DrawRay(Collider.bounds.center - new Vector3(1, 0, 0), RayDir * 0.85f, Color.white);
        if (Calm) //No Aggro AI, Deciding how many and in which direction slime would make slides, the sliding itself is called through animation
        {
            //hurtSpawner.DisableHurtBox();
            if (!ActionFlag)
            {
                ActionFlag = true;
                doAfterSeconds(7, () =>
                {
                    Slides = Random.Range(2, 6);
                    Direction = (Random.Range(0, 2) * 2) - 1;
                    Direction = Mathf.Abs(position.x - SpawnPosition.x) >= 5 ? ((position.x < SpawnPosition.x) ? 1 : -1) : Direction;
                    ActionFlag = false;
                });
            }
        }
        else //Aggro AI, jumping if on ground and CoolDown cooled
        {
            Direction = getPlayerPosition().x > position.x ? 1 : -1;
            if (!ActionFlag) SlimeAnim.SetBool("OnGround", Grounded);
            if (!ActionFlag && Grounded)
            {
                ActionFlag = true;
                doAfterSeconds(JumpCooldown, () =>
                {
                    SlimeAnim.SetBool("OnGround", false);
                    if (Grounded)
                    {
                        SlimeAnim.SetTrigger("Jump");
                    }
                    doAfterSeconds(0.9f, () =>
                    {
                        ActionFlag = false;
                    });
                });
            }
        }

    
        //If Player close enough, angrying
        if(Vector2.Distance(getPlayerPosition(), position) <= SightDistance && Calm)
        {
            Calm = false;
            bool majorrrr = true;
            Alarm.SetActive(true);
            PlayerUIManager.Instance.dialogue.CreateDialogue("No way", graySlime, new Color(0,1,0,1), 2, majorrrr); // (string text, Sprite sprite, Color colour, float duration, bool major)
            PlayerUIManager.Instance.dialogue.CreateDialogue("It's you", graySlime, new Color(0,1,0,1), 2, majorrrr);
            PlayerUIManager.Instance.dialogue.CreateDialogue("I think you should...", graySlime, new Color(0,1,0,1), 2, majorrrr);
            PlayerUIManager.Instance.dialogue.CreateDialogue("Keep yourself safe tonight Jacob Bryson", graySlime, new Color(1,1,1,1), 2, majorrrr, null, () =>
            {
                Debug.Log("Did you keep yourself save tonight?" + gameObject.name);
                Destroy(gameObject);
            });
        }
    }
    public Sprite graySlime;
    public void Slide()
    {
        if (Slides > 0 && Calm && Grounded)
        {
            SlimeAnim.SetInteger("SlideDirection", Direction);
            SlimeAnim.SetTrigger("Slide");
            velocity += new Vector2(Direction * 13, 0);
            Slides--;
        }
    }
    public void Jump()
    {
        velocity += new Vector2(Direction * JumpStrenghtXAxis, JumpStrenght);
        Projectile.SpawnHostileProjectile(proj, this.position, Vector2.zero, this, damageValue);
    }
}
