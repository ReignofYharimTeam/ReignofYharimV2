using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using System.Collections.Generic;

public class PlayerScript : MonoBehaviour, IEntity
{
	public static PlayerScript instance;
    public PlayerMovement playerMovement;
    public Vector2 position{get => (Vector2)transform.position;}
	public int health = 100;
	public int maxHealth;

	public float camYOffset = 4;
	public bool camFollowX = true;
	public bool camFollowY = true;
    private bool _flipped = false;
    public bool flipped { 
        get => _flipped;
        set
        {
            if(value) {gameObject.transform.rotation = Quaternion.Euler(0, 180, 0);}
            else { gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);}

            _flipped = value;
        }
    }

	public List<BuffClass> activeBuffs = new List<BuffClass>();
	[SerializeField] public genericBuffFields currentBuffValue;

	private bool hasRevive = false;
	private bool invulnerable = false;

    private SpriteRenderer spriteRenderer;
	public SpriteRenderer SpriteRenderer => spriteRenderer;

	private void Start()
	{
        if (instance != null)
		{
			Debug.LogError($"Found more than one {name} script loaded");
		}
		instance = this;
        playerMovement = GetComponent<PlayerMovement>();
        spriteRenderer = transform.Find("Sprite").GetComponent<SpriteRenderer>();
		maxHealth = health;
	}

	public void AI(float DeltaTime) { /**/ }

	private void Update()
	{
		if (camFollowX)
			Camera.main.transform.position = new Vector3(transform.position.x, Camera.main.transform.position.y, -10);
		if (camFollowY)
			Camera.main.transform.position = new Vector3(Camera.main.transform.position.x, transform.position.y + camYOffset, -10);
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

	public T addBuff<T>(T buff) where T : BuffClass
	{
		if (buff.generic)
		{
			activeBuffs.Add(buff);
		}

		return buff;
	}
	
	public void Jerma()
	{
		SceneManager.LoadSceneAsync("Dead");
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent(out EventTrigger trig))
		{
			trig.TriggerEnter();
		}
	}

	public void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent(out EventTrigger trig))
		{
			trig.TriggerExit();
		}
	}
	
	public void OnTriggerStay2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent(out EventTrigger trig))
		{
			trig.TriggerStay();
		}
	}
}
