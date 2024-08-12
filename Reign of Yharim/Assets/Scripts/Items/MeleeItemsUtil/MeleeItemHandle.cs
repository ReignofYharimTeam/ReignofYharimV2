using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeItemHandle : MonoBehaviour
{
    public MeleeItem item;

    public void interactionAnimation()
    {
        item.onInteractionAnimation(item.stack);
    }

    public void interactionAnimationFinish()
    {
        item.onInteractionAnimationFinish(item.stack);
    }

    public void altAnimationInteraction() 
    {
        item.onAltInteractionAnimation(item.stack);
    }

    public void altInteractionAnimationFinish()
    {
        item.onAltInteractionAnimationFinish(item.stack);
    }

    public void altInteractionAnimationFinishFail()
    {
        item.onAltInteractionAnimationFinish(item.stack, false);
    }

    public void altInteractionAnimationFinishSuccess()
    {
        item.onAltInteractionAnimationFinish(item.stack, true);
    }

    public void disableItemAndInventorySwitching()
    {
        PlayerUIManager.canSwitchItem = false;
        PlayerScript.instance.canFlip = false;
    }

    public void enableItemAndInventorySwitching()
    {
        PlayerUIManager.canSwitchItem = true;
        PlayerScript.instance.canFlip = true;
    }
}
