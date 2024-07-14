using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueText : MonoBehaviour
{
	public bool major;
	public static string majorText, minorText;
	public TextMeshProUGUI text;

	void FixedUpdate()
	{
		if (major)
			text.text = majorText;
		else
			text.text = minorText;
	}
}
