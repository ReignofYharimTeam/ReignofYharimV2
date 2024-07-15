using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

[System.Serializable] public class DialogueItem
{
	public Sprite sprite;
	public string text;
	public Color colour;
	public float duration;
}

public class DialogueSystem : MonoBehaviour
{
	public static DialogueSystem instance;

	public TextMeshProUGUI majorBox, minorBox;
	public List<DialogueItem> minorQueue = new List<DialogueItem>(), majorQueue = new List<DialogueItem>();
	public DialogueItem currentMajor, currentMinor;
	public float minorTimer, majorTimer;
	public GameObject minorObj, majorObj;
	public SpriteRenderer minorRenderer, majorRenderer;
	public bool minorActive, majorActive;

	public void CreateDialogue(string text, Sprite sprite, Color colour, float duration, bool major)
	{
		if (!major)
		{
			minorQueue.Add(new DialogueItem { sprite = sprite, text = text, colour = colour, duration = duration });
			if (!minorObj.activeSelf)
			{
				minorObj.SetActive(true);
				currentMinor = minorQueue[0];
				minorQueue.Remove(currentMinor);
				minorActive = true;
			}
		}
		else
		{
			majorQueue.Add(new DialogueItem { sprite = sprite, text = text, colour = colour, duration = duration });
			if (!majorObj.activeSelf)
			{
				majorObj.SetActive(true);
				currentMajor = majorQueue[0];
				majorQueue.Remove(currentMajor);
				majorActive = true;
			}
		}
	}

	IEnumerator Start()
	{
		instance = this;
		minorObj.SetActive(false);
		majorObj.SetActive(false);
		while (true)
		{
			yield return new WaitForSeconds(.1f);
			if (minorObj.activeSelf)
			{
				minorTimer += .1f;
				if (minorTimer >= currentMinor.duration)
				{
					minorTimer = 0;
					if (minorQueue.Count > 0)
					{
						currentMinor = minorQueue[0];
						minorQueue.Remove(currentMinor);
					}
					else
					{
						minorObj.SetActive(false);
						minorActive = false;
					}
				}
			}
			if (majorObj.activeSelf)
			{
				majorTimer += .1f;
				if (majorTimer >= currentMajor.duration)
				{
					majorTimer = 0;
					if (majorQueue.Count > 0)
					{
						currentMajor = majorQueue[0];
						majorQueue.Remove(currentMajor);
					}
					else
					{
						majorObj.SetActive(false);
						majorActive = false;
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
}
