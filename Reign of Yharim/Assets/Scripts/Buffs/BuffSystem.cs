using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffSystem : MonoBehaviour
{
    public static BuffSystem instance;
    public GameObject UISlot;
    public GameObject UISlots;
    public List<Buff> activeBuffs;

    public T addBuff<T>(T buff) where T : Buff
    {
        

        foreach (var activebuff in activeBuffs)
        {
            if (activebuff.BuffID.Equals(buff.BuffID))
            {
                activebuff.durationInSeconds = buff.durationInSeconds;
                return (T)activebuff;
            }
        }

        GameObject Slot = Instantiate(UISlot, UISlots.transform);
        BuffSlot buffSlot = Slot.GetComponent<BuffSlot>();

        T newBuff = Slot.AddComponent<T>();

        buffSlot.buff = newBuff;
        buffSlot.image.sprite = buff.BuffImg.sprite;
        
        newBuff.BuffDescription = buff.BuffDescription;
        newBuff.BuffName = buff.BuffName;
        newBuff.BuffID = buff.BuffID;
        newBuff.genericBuffFields = buff.genericBuffFields;

        activeBuffs.Add(buffSlot.buff);
        updateBuffAttributes();
        buffSlot.buff.buffOnStart();

        return buff;
    }

    public void updateBuffAttributes()
    {
        PlayerScript.instance.buffField.jumpTimeMultiplierPercentage = 1f;
        PlayerScript.instance.buffField.speedMultiplierPercentage = 1f;
        PlayerScript.instance.buffField.maxHealthMultiplierPercentage = 1f;
        PlayerScript.instance.buffField.accelerationMultiplierPercentage = 1f;
        PlayerScript.instance.buffField.damageMultiplierPercentage = 1f;
        PlayerScript.instance.buffField.damageReductionMultiplierPercentage = 1f;

        foreach (var buff in activeBuffs)
        {
            PlayerScript.instance.buffField.speedMultiplierPercentage += buff.genericBuffFields.speedMultiplierPercentage;
            PlayerScript.instance.buffField.jumpTimeMultiplierPercentage += buff.genericBuffFields.jumpTimeMultiplierPercentage;
            PlayerScript.instance.buffField.damageMultiplierPercentage += buff.genericBuffFields.damageMultiplierPercentage;
            PlayerScript.instance.buffField.maxHealthMultiplierPercentage += buff.genericBuffFields.maxHealthMultiplierPercentage;
            
            if (PlayerScript.instance.buffField.accelerationMultiplierPercentage - buff.genericBuffFields.accelerationMultiplierPercentage >= 1)
                PlayerScript.instance.buffField.accelerationMultiplierPercentage -= buff.genericBuffFields.accelerationMultiplierPercentage;


            if (PlayerScript.instance.buffField.damageReductionMultiplierPercentage - buff.genericBuffFields.damageReductionMultiplierPercentage >= 0)
                PlayerScript.instance.buffField.damageReductionMultiplierPercentage -= buff.genericBuffFields.damageReductionMultiplierPercentage;
        }

        PlayerScript.instance.maxHealth = (int)(PlayerScript.instance.baseMaxHealth * PlayerScript.instance.buffField.maxHealthMultiplierPercentage);
        PlayerScript.instance.playerMovement.jumpTime = (int)(PlayerScript.instance.playerMovement.baseJumpTime * PlayerScript.instance.buffField.jumpTimeMultiplierPercentage);
        PlayerScript.instance.playerMovement.accelerationCoefficient = (int)(PlayerScript.instance.playerMovement.baseAccelerationCoefficient * PlayerScript.instance.buffField.accelerationMultiplierPercentage);
        PlayerScript.instance.playerMovement.moveSpeed = (int)(PlayerScript.instance.playerMovement.baseMoveSpeed * PlayerScript.instance.buffField.speedMultiplierPercentage);
    }

    private void buffCountdown()
    {
        for (int i = 0; i < activeBuffs.Count; i++)
        {
            Buff buff = activeBuffs[i];
            activeBuffs[i].durationInSeconds -= 1;

            if (activeBuffs[i].durationInSeconds <= 0)
            {
                activeBuffs.Remove(activeBuffs[i]);
                Destroy(buff.gameObject);
            }
        }

        updateBuffAttributes();
        Debug.Log("buff Updated");
    }

    private void Start()
    {
        instance = this;

        InvokeRepeating("buffCountdown", 1.0f, 1.0f);
    }

    private void FixedUpdate()
    {
        foreach (Buff buff in activeBuffs)
        {
            buff.buffActionOnFixedUpdate();
        }
    }
}
