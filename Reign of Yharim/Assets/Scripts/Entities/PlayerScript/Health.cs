using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField]private int _health;
	public int health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, maxHealth);
        }
    }
	public int maxHealth;
    private bool invulnerable = false;
	private bool iFrameImmune = false;
	private float iFrames = 1f;

    void Start()
    {
        health = maxHealth;
    }
	public void damage(int damage)
	{
		if (!invulnerable)
		{
			if (iFrameImmune == false)
			{
				StartCoroutine(Immunity());
				health -= damage;
			}
		}
	}

    public IEnumerator Immunity()
	{
		iFrameImmune = true;
		yield return new WaitForSeconds(iFrames);
		iFrameImmune = false;
	}
}
