using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable] public class DialogueItem
{
	public Sprite sprite;
	public string text;
	public Color colour;
	public float duration;
	public Action onDialogue = null;
    public Action onDialogueFinish = null;
    public bool actionCompleted = false;
}

public class DialogueSystem : MonoBehaviour
{
	public TextMeshProUGUI majorBox, minorBox;
	public List<DialogueItem> minorQueue = new List<DialogueItem>(), majorQueue = new List<DialogueItem>();
	public DialogueItem currentMajor, currentMinor;
	public float timer;
	public GameObject minorObj, majorObj;
	[SerializeField] public Image minorRenderer;
	[SerializeField] public Image majorRenderer;
	public bool minorActive, majorActive;

	public void CreateDialogue(string text, Sprite sprite, Color colour, float duration, bool major, Action ActionOnDialogueShown = null, Action ActionOnDialogueRemoved = null)
	{
		if (!major)
		{
			minorQueue.Add(new DialogueItem { sprite = sprite, text = text, colour = colour, duration = duration, onDialogue = ActionOnDialogueShown, onDialogueFinish = ActionOnDialogueRemoved });
			if (!minorObj.activeSelf)
			{
				minorObj.SetActive(true);
				currentMinor = minorQueue[0];
				minorQueue.Remove(currentMinor);
				minorActive = true;

                currentMinor.onDialogueFinish?.Invoke();
            }
        }
		else
		{
			PlayerScript.instance.playerMovement.canMove = false;
			majorQueue.Add(new DialogueItem { sprite = sprite, text = text, colour = colour, duration = duration, onDialogue = ActionOnDialogueShown, onDialogueFinish = ActionOnDialogueRemoved });
			if (!majorObj.activeSelf)
			{
				majorObj.SetActive(true);
				currentMajor = majorQueue[0];
				majorQueue.Remove(currentMajor);
				majorActive = true;

				currentMajor.onDialogue?.Invoke();

                PlayerUIManager.Instance.inventoryObject.SetActive(false);

                if (!PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
                {
                    if (!PlayerUIManager.Instance.inPlayerCursorItemObject.GetComponent<ItemStack>().changeStateToInventory())
                    {
                        PlayerUIManager.Instance.inPlayerCursorItemObject.GetComponent<ItemStack>().dropDebounce = true;
                        PlayerUIManager.Instance.inPlayerCursorItemObject.GetComponent<ItemStack>().itemObject.onDropped(PlayerUIManager.Instance.inPlayerCursorItemObject.GetComponent<ItemStack>());
                        PlayerUIManager.Instance.inPlayerCursorItemObject.GetComponent<ItemStack>().changeStateToGround(PlayerScript.instance.transform.position, PlayerScript.instance.flipped ?
                            new Vector2(-ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem) :
                            new Vector2(ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem));
                        PlayerUIManager.Instance.ItemInfoScreen.SetActive(false);
                    }
                }
                PlayerUIManager.Instance.inPlayerCursorItemObject = ItemSystem.Instance.emptyItemStack.GetComponent<ItemStack>();
                PlayerUIManager.Instance.itemCursor.color = Color.clear;
                PlayerUIManager.Instance.itemCursor.sprite = null;
            }
		}
	}

	IEnumerator Start()
	{
		minorObj.SetActive(false);
		majorObj.SetActive(false);
		while (true)
		{
			yield return new WaitForFixedUpdate();
			if (minorObj.activeSelf)
			{
				timer += Time.fixedDeltaTime;
				if (timer >= currentMinor.duration)
				{
					timer = 0;
					if (minorQueue.Count > 0)
					{
                        currentMinor.onDialogueFinish?.Invoke();
                        currentMinor = minorQueue[0];
						currentMinor.onDialogue?.Invoke();
						minorQueue.Remove(currentMinor);
					}
					else
					{
						minorObj.SetActive(false);
						minorActive = false;
					}
				}
			}
		}
	}

	void FixedUpdate()
	{
		majorBox.text = currentMajor.text;
		majorRenderer.sprite = currentMajor.sprite;
		majorRenderer.color = currentMajor.colour;
		minorBox.text = currentMinor.text;
		minorRenderer.sprite = currentMinor.sprite;
		minorRenderer.color = currentMinor.colour;
	}
	void Update()
	{
		if (majorObj.activeSelf && Input.GetButtonDown("Submit"))
		{
			currentMajor.onDialogueFinish?.Invoke();
			if (majorQueue.Count > 0)
			{
                currentMajor.onDialogueFinish?.Invoke();
                currentMajor = majorQueue[0];
				currentMajor.onDialogue?.Invoke();
				majorQueue.Remove(currentMajor);
			}
			else
			{
				majorObj.SetActive(false);
				majorActive = false;
				PlayerScript.instance.playerMovement.canMove = true;
			}
		}
	}
}
