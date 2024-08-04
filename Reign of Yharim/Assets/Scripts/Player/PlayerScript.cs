using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using System.Collections.Generic;
using System.ComponentModel;

public class PlayerScript : MonoBehaviour, IEntity
{
    public static PlayerScript instance;
    public PlayerMovement playerMovement;
    public Vector2 position { get => (Vector2)transform.position; }
    public int health = 100;
    public int baseMaxHealth = 100;
    public int maxHealth = 100;
    public bool isDead = false;

    public float camYOffset = 4;
    public bool camFollowX = true;
    public bool camFollowY = true;
    public bool canFlip = true;
    private bool _flipped = false;
    public bool flipped
    {
        get => _flipped;
        set
        {
            if (canFlip)
            {
                if (value) { gameObject.transform.rotation = Quaternion.Euler(0, 180, 0); }
                else { gameObject.transform.rotation = Quaternion.Euler(0, 0, 0); }

                _flipped = value;
            }
        }
    }

    [SerializeField] public GenericBuffFields buffField;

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
            this.health = (int)maxHealth;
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
            health = Mathf.FloorToInt(health - (damage * buffField.damageReductionMultiplierPercentage));
            if (health <= 0 && !hasRevive)
            {
                isDead = true;

                Jerma();
            }
            else { }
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
