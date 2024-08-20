using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public abstract class Spear : MeleeItem
{
    private bool spinning = false;
    private bool superStab = false;
    private float spinSpeed = 0.2f;

    public override void onInteractionAnimation(ItemStack stack)
    {
        attacking = true;

        Vector2 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookVec = mousepos - PlayerScript.instance.position;

        transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(lookVec.y, lookVec.x) * Mathf.Rad2Deg, Vector3.forward);
    }

    public override void onInteractionAnimationFinish(ItemStack stack)
    {
        attacking = false;

        if (!holdToSwing)
        {
            swinging = false;
            animator.SetBool("Stabbing", false);
        }
    }

    public override void onInteractionClick(ItemStack stack)
    {
        if (!holdToSwing && !swinging)
        {
            swinging = true;
            animator.SetBool("Stabbing", true);
        }
    }

    public override void onInteractionButtonDown(ItemStack stack)
    {
        if (holdToSwing && !swinging)
        {
            swinging = true;
            animator.SetBool("Stabbing", true);
        }
    }

    public override void onInteractionButtonUp(ItemStack stack)
    {
        if (holdToSwing)
        {
            swinging = false;
            animator.SetBool("Stabbing", false);
        }
    }

    public override void altInteractionButtonDown(ItemStack stack)
    {
        Debug.Log("sdf");
        if (!spinning)
        {
            animator.SetBool("Spinning", true);
            spinning = true;
        }
    }

    public override void altInteractionButtonUp(ItemStack stack)
    {
        animator.SetBool("Spinning", false);
        spinning = false;

        Vector2 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookVec = mousepos - PlayerScript.instance.position;

        transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(lookVec.y, lookVec.x) * Mathf.Rad2Deg, Vector3.forward);
    }

    public override void onAltInteractionAnimation(ItemStack stack)
    {
        superStab = true;
    }

    public override void onAltInteractionAnimationFinish(ItemStack stack)
    {
        superStab = false;
        spinSpeed = 0.2f;
        animator.SetFloat("spinspeed", spinSpeed);
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    public override void onAltInteractionAnimationFinish(ItemStack stack, bool success)
    {
        if (success)
        {
            if (spinSpeed < 1)
            {
                spinSpeed += 0.2f;
                animator.SetFloat("spinspeed", spinSpeed);
            }
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public override void onMeleeHit(HostileNPCHitBox npc)
    {
        if (attacking && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage, xKB, yKB, yKBUp, false);
            CameraControls.instance.Hitstop(0.3f, false, true, true);
        }

        if (superStab && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage * 5 * spinSpeed, xKB, yKB, yKBUp, false);
            CameraControls.instance.Hitstop(0.5f, false, true, true);
        }

        if (spinning && !npc.npcClass.invulnerable && !npc.npcClass.iFrameImmune)
        {
            npc.Damage(damage * 0.1f, xKB * 0.25f, yKB * 0.25f, 0, false);
            CameraControls.instance.Hitstop(0.1f, false, true, true);
        }
    }
}
