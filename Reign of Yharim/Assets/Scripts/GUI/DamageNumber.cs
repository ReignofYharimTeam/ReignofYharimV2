using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    private int value;
    private float Lifetime;
    public bool Reusable = false;
    void Update()
    {
        
    }

    /// <param name="Lifetime">How long will this number be in the world before disappearing, half of this value will be spent on waiting to be reused</param>
    public static void SpawnDamageNumber(Vector2 position, int value, float lifetime, bool isCrit)
    {
        GameObject[] ReuseCandidats = GameObject.FindGameObjectsWithTag("DamageNumber");

        for(int i = 0; i < ReuseCandidats.Length; i++)
        {
            if (ReuseCandidats[i].GetComponent<DamageNumber>().Reusable)
            {
                ReuseCandidats[i].GetComponent<DamageNumber>().SetTheNumberAndPlay(position, value, lifetime, isCrit);
                return;
            }
        }
        GameObject Number = Resources.Load<GameObject>("DamageNumber");
        Instantiate(Number).GetComponent<DamageNumber>().SetTheNumberAndPlay(position, value, lifetime, isCrit);
    }

    public void NowAvailable() //activates in animation
    {
        Reusable = true; //Instead of deleting finished Damage Number right away, it stays for a little while to be potentially reused. This is made to prevent game from lag due many spawns and deletions of damage numbers that could happen
        StartCoroutine(ReuseWaitTime());
    }

    public void SetTheNumberAndPlay(Vector2 Position, int Value, float lifetime, bool crit)
    {
        value = Value;
        transform.position = Position;
        Lifetime = lifetime;
        Reusable = false;
        if (crit) Lifetime += 1;
        transform.GetChild(0).rotation = Quaternion.Euler(0, 0, Random.Range(-10f, 10f));
        transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "" + value;
        gameObject.GetComponent<Animator>().speed = (1f / Lifetime);
        gameObject.GetComponent<Animator>().SetBool("IsCrit", crit);
        gameObject.GetComponent<Animator>().SetTrigger("PopUp");
    }

    IEnumerator ReuseWaitTime()
    {
        yield return new WaitForSeconds(Lifetime / 2f);
        if(Reusable) Destroy(gameObject);
    }

}
