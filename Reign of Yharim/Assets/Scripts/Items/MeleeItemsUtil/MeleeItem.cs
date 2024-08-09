using System;
using Unity.VisualScripting;
using UnityEngine;

public abstract class MeleeItem : ItemObject
{
    public Collider2D meleeHitBox;
    public GameObject handle;
    public bool swinging = false;
    public bool attacking = false;
    public bool hasAltInteraction = false;
    public bool holdToSwing = false;
    [HideInInspector] public Animator animator;
    public float damage = 20;
    public float xKB = 20;
    public float yKB = 5;
    public float yKBUp = 15;
    [HideInInspector] public ItemStack stack = null;
    [Range(0, 1)] public float critChance = 0.5f;

    public virtual void onMeleeHit(HostileNPCHitBox npc) { /*...*/ }
    public virtual void onInteractionAnimation(ItemStack stack) { /*...*/ }
    public virtual void onInteractionAnimationFinish(ItemStack stack) { /*...*/ }
    public virtual void onInteractionClick(ItemStack stack) { /*...*/ }
    public virtual void onInteractionButtonDown(ItemStack stack) { /*...*/ }
    public virtual void onInteractionButtonUp(ItemStack stack) { /*...*/ }
    public virtual void onAltInteractionAnimation(ItemStack stack) { /*...*/ }
    public virtual void onAltInteractionAnimationFinish(ItemStack stack) { /*...*/ }
    public virtual void onAltInteractionAnimationFinish(ItemStack stack, bool success) { /*...*/ }
    public virtual void altInteractionClick(ItemStack stack) { /*...*/ }
    public virtual void altInteractionButtonDown(ItemStack stack) { /*...*/ }
    public virtual void altInteractionButtonUp(ItemStack stack) { /*...*/ }

    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button.Equals(MouseButton.Left))
        {
            onInteractionClick(stack);
        }
        else if (button.Equals(MouseButton.Right))
        {
            if (hasAltInteraction && !swinging)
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
                onInteractionButtonDown(stack);
            }
            else if (button.Equals(MouseButton.Right))
            {
                if (hasAltInteraction && !swinging)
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
                onInteractionButtonUp(stack);
            }
            else if (button.Equals(MouseButton.Right))
            {
                if (hasAltInteraction && !swinging)
                {
                    altInteractionButtonUp(stack);
                }
            }
        }
    }

    public void HitNPC(HostileNPCHitBox hitbox)
    {
        onMeleeHit(hitbox);
    }

    public override void UpdateInHand(ItemStack stack)
    {
        if (this.stack == null)
        {
            Debug.Log("stack set");
            this.stack = stack;
        }

        if (animator == null)
            animator = handle.GetOrAddComponent<Animator>();
    }
}
