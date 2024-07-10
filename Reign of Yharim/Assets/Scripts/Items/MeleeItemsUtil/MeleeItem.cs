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
    public virtual void onSwing() { /*...*/ }
    public virtual void onSwingFinish() { /*...*/ }
    public virtual void onAltInteraction() { /*...*/ }
    public virtual void altInteraction() { /*...*/ }

    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button.Equals(MouseButton.Left))
        {
            if (!swinging && !holdToSwing)
            {
                swinging = true;
                itemAnim.SetBool("Swing", true);
                onSwing();
            }
        } else if (button.Equals(MouseButton.Right))
        {
            if (hasAltInteraction)
            {
                altInteraction();
            }
        }
    }

    public override void onMouseDown(ItemStack stack, MouseButton button)
    {
        if (button.Equals(MouseButton.Left))
        {
            if (holdToSwing)
            {
                swinging = true;
                itemAnim.SetBool("Swing", true);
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
    }
}
