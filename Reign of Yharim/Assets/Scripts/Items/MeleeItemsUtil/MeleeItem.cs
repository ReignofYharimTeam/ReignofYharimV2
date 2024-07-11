using System;
using UnityEngine;

public abstract class MeleeItem : ItemObject
{
    public Collider2D meleeHitBox;
    public bool swinging { get; private set; } = false;
    public bool attacking { get; private set; } = false;
    public bool hasAltInteraction = false;
    public bool holdToSwing = false;
    [SerializeField] public Animator itemAnim;
    public float damage = 20;
    public float xKB = 20;
    public float yKB = 5;
    public float yKBUp = 15;
    [Range(0, 1)] public float critChance = 0.5f;

    public virtual void onMeleeHit(HostileNPCHitBox npc) { /*...*/ }
    public virtual void onSwing(ItemStack stack) { /*...*/ }
    public virtual void onSwingFinish() { /*...*/ }
    public virtual void altInteractionClick(ItemStack stack) { /*...*/ }
    public virtual void altInteractionButtonDown(ItemStack stack) { /*...*/ }
    public virtual void altInteractionButtonUp(ItemStack stack) { /*...*/ }


    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button.Equals(MouseButton.Left))
        {
            if (!swinging && !holdToSwing)
            {
                PlayerUIManager.canSwitchItem = false;
                swinging = true;
                itemAnim.SetBool("Swing", true);
                onSwing(stack);
            }
        } else if (button.Equals(MouseButton.Right))
        {
            if (hasAltInteraction)
            {
                altInteractionClick(stack);
            }
        }
    }

    public override void onMouseDown(ItemStack stack, MouseButton button)
    {
        if (button.Equals(MouseButton.Left))
        {
            if (holdToSwing)
            {
                PlayerUIManager.canSwitchItem = false;
                swinging = true;
                itemAnim.SetBool("Swing", true);
            }
            else if (button.Equals(MouseButton.Right))
            {
                if (hasAltInteraction)
                {
                    altInteractionButtonDown(stack);
                }
            }
        }
    }

    public override void onMouseUp(ItemStack stack, MouseButton button)
    {
        if (button.Equals(MouseButton.Left))
        {
            if (holdToSwing)
            {
                swinging = false;
                itemAnim.SetBool("Swing", false);
            }
            else if (button.Equals(MouseButton.Right))
            {
                if (hasAltInteraction)
                {
                    altInteractionButtonUp(stack);
                }
            }
        }
    }

    public void HitNPC(HostileNPCHitBox hitbox)
    {
        onMeleeHit(hitbox);
        hitbox.Damage(damage, xKB, yKB, yKBUp, UnityEngine.Random.Range(0f, 1f) >= critChance);
    }

    public void swingFinish()
    {
        onSwingFinish();
        if (!holdToSwing)
        {
            swinging = false;
            itemAnim.SetBool("Swing", false);
        }
        
        if (!swinging)
        {
            PlayerUIManager.canSwitchItem = true;
        }
    }
}
