using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using static UnityEngine.Rendering.DebugUI;

public abstract class LongSword : MeleeItem
{
	private bool parrying = false;
	private bool parried = false;

    public override void onInteractionAnimation(ItemStack stack)
    {
<<<<<<< Updated upstream
        if (!holdToSwing)
            attacking = true;
    }

    public override void onInteractionAnimationFinish(ItemStack stack)
    {
        if (!holdToSwing)
        {
            attacking = false;
            swinging = false;
            animator.SetBool("MouseDown", false);
        }
    }

	public override void onInteractionClick(ItemStack stack)
	{
		if (!holdToSwing && !swinging)
		{
			swinging = true;
			animator.SetBool("MouseDown", true);
			FMODUnity.EventReference[] swingEvents = {
				FMODEvents.instance.SwordSwing1,
				FMODEvents.instance.SwordSwing2};
			AudioManager.instance.PlayOneShot(swingEvents[(new System.Random()).Next(swingEvents.Length)], transform.position);
		}
	}

    public override void onInteractionButtonDown(ItemStack stack)
    {
        if (holdToSwing && !swinging)
        {
            swinging = true;
            animator.SetBool("MouseDown", true);
            attacking = true;
        }
    }

    public override void onInteractionButtonUp(ItemStack stack)
    {
        if (holdToSwing)
        {
            swinging = false;
            animator.SetBool("MouseDown", false);
            attacking = false;
        }
    }

	public override void onAltInteractionAnimationFinish(ItemStack stack, bool success)
	{
		parrying = false;
		animator.SetBool("parrying", parrying);
		animator.SetBool("parried", false);

		if (success)
		{
			parried = true;
		}
		else
		{
			parried = false;
		}
	}

	public override void altInteractionClick(ItemStack stack)
	{
		if (!parrying && !swinging)
		{
			parrying = true;
			animator.SetBool("parrying", parrying);
		}
	}

    public override void onMeleeHit(HostileNPCHitBox npc)
    {
        if (attacking && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage, xKB, yKB, yKBUp, false);
            CameraControls.instance.Hitstop(0.1f, false, true);
        }

		if (parrying && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
		{
			animator.SetBool("parried", true);
			AudioManager.instance.PlayOneShot(FMODEvents.instance.SwordParry, transform.position);
		}

        if (parried && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage * 10, xKB, yKB, yKBUp, true);
            CameraControls.instance.Hitstop(0.3f, true, true);
=======
        attacking = true;

        AudioManager.instance.PlayOneShot(FMODEvents.instance.SwordSwing1, transform.position);
    }

    public override void onInteractionAnimationFinish(ItemStack stack)
    {
        attacking = false;

        if (!holdToSwing)
        {
            swinging = false;
            animator.SetBool("MouseDown", false);
        }
    }

    public override void onInteractionClick(ItemStack stack)
    {
        if (!holdToSwing && !swinging)
        {
            swinging = true;
            animator.SetBool("MouseDown", true);
        }
    }

    public override void onInteractionButtonDown(ItemStack stack)
    {
        if (holdToSwing && !swinging)
        {
            swinging = true;
            animator.SetBool("MouseDown", true);
        }
    }

    public override void onInteractionButtonUp(ItemStack stack)
    {
        if (holdToSwing)
        {
            swinging = false;
            animator.SetBool("MouseDown", false);
        }
    }

    public override void onAltInteractionAnimationFinish(ItemStack stack, bool success)
    {
        parrying = false;
        animator.SetBool("parrying", parrying);
        animator.SetBool("parried", false);

        if (success)
        {
            parried = true;
        }
        else
        {
            parried = false;
        }
    }

    public override void altInteractionClick(ItemStack stack)
    {
        if (!parrying && !swinging)
        {
            parrying = true;
            animator.SetBool("parrying", parrying);
        }
    }

    public override void onMeleeHit(HostileNPCHitBox npc)
    {
        if (attacking && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage, xKB, yKB, yKBUp, false);
            CameraControls.instance.Hitstop(0.1f, false);
        }

        if (parrying && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            animator.SetBool("parried", true);
            AudioManager.instance.PlayOneShot(FMODEvents.instance.SwordCounter1, transform.position);
        }

        if (parried && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage * 10, xKB * 2, yKB * 2, yKBUp * 2, true);
            CameraControls.instance.Hitstop(0.3f, true);
>>>>>>> Stashed changes
        }
    }

}
