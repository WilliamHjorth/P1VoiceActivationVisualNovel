
using System.Collections;
using TMPro;
using UnityEngine;

public class TextCreator : MonoBehaviour
{
    [SerializeField] private TMP_Text viewText;

    private Coroutine typingCoroutine;

    public void ShowText(string dialogue)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        viewText.text = "";
        typingCoroutine =
            StartCoroutine(RollText(dialogue ?? ""));
    }

    private IEnumerator RollText(string dialogue)
    {
        foreach (char c in dialogue)
        {
            viewText.text += c;
            yield return new WaitForSeconds(0.03f);
        }

        typingCoroutine = null;
    }
}
