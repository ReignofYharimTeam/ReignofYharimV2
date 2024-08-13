using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public abstract class GreatSword : MeleeItem
{
    private bool blocking = false;
    private bool canBlock = false;

    public override void onInteractionAnimation(ItemStack stack)
    {
        AudioManager.instance.PlayOneShot(FMODEvents.instance.GreatSwordSwing, transform.position);
        if (!holdToSwing)
            attacking = true;
    }

    public override void onInteractionAnimationFinish(ItemStack stack)
    {
        if (!holdToSwing)
        {
            attacking = false;
            swinging = false;
            animator.SetBool("Swinging", false);
        }
    }

    public override void onInteractionClick(ItemStack stack)
    {
        if (!holdToSwing && !swinging && !blocking)
        {
            swinging = true;
            animator.SetBool("Swinging", true);
        }
    }

    public override void onInteractionButtonDown(ItemStack stack)
    {
        if (holdToSwing && !swinging && !blocking)
        {
            swinging = true;
            animator.SetBool("Swinging", true);
            attacking = true;
        }
    }

    public override void onInteractionButtonUp(ItemStack stack)
    {
        if (holdToSwing)
        {
            swinging = false;
            animator.SetBool("Swinging", false);
            attacking = false;
        }
    }

    public override void onAltInteractionAnimation(ItemStack stack)
    {
        canBlock = true;
    }

    public override void onAltInteractionAnimationFinish(ItemStack stack, bool success)
    {
        animator.SetBool("BlockAttempt", false);

        if (!success)
        {
            blocking = false;
        }
        else
        {
            AudioManager.instance.PlayOneShot(FMODEvents.instance.GreatSwordBlock, transform.position);
        }
    }

    public override void onAltInteractionAnimationFinish(ItemStack stack)
    {
        canBlock = false;
    }

    public override void altInteractionClick(ItemStack stack)
    {
        if (!swinging && !canBlock)
        {
            blocking = true;
            animator.SetBool("BlockAttempt", blocking);
        }
    }

    public override void onMeleeHit(HostileNPCHitBox npc)
    {
        if (attacking && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage, xKB, yKB, yKBUp, false);
            CameraControls.instance.Hitstop(0.5f, false, true, true);
        }

        if (blocking && npc.npcClass.canDamagePlayer)
        {
            animator.SetTrigger("Blocking");
            CameraControls.instance.Hitstop(1f, true, true, true);
        }
    }
}
