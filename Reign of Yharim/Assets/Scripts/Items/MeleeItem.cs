using System;
using UnityEngine;

public abstract class MeleeItem : ItemObject
{
    public Collider2D meleeHitBox;
    public bool swinging = false;
    [Range(0, 90)] public int angleOfSwing = 0;
    [SerializeField] public Animator itemAnim;
    public float damage = 20;
    public float xKB = 20;
    public float yKB = 5;
    public float yKBUp = 15;
    [Range(0, 1)] public float critChance = 0.5f;

    public virtual void onMeleeHit(NPC npc) { /*...*/ }
    public virtual void onSwing() { /*...*/ }
    public virtual void onSwingFinish()
    {
        swinging = false;
        itemAnim.SetBool("Swing", false);
    }

    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (!swinging)
        {
            swinging = true;
            itemAnim.SetBool("Swing", true);
            onSwing();
        }
    }

    public void HitNPC(HostileNPCHitBox hitbox)
    {
        onMeleeHit(hitbox.npcClass);

        UnityEngine.Random.Range(0, 1);
        hitbox.Damage(damage, xKB, yKB, yKBUp, UnityEngine.Random.Range(0, 1) <= critChance);
    }
}
