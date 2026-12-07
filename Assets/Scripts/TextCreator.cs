
using System.Collections;
using TMPro;
using UnityEngine;

public class TextCreator : MonoBehaviour
{
    [SerializeField] private TMP_Text viewText;

    private Coroutine typingCoroutine;

    public void ShowText(string dialogue) 
    {
        if (typingCoroutine != null) // stop the previous couritine if it still typing letters and reset the text box to zero.if != null is true means the typing couritne is still running
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        viewText.text = ""; // reset the text box to zero before starting a new one
        typingCoroutine =
            StartCoroutine(RollText(dialogue ?? "")); // The null coalescing operator (??) returns the left-hand value if it exists and isn't null
    }

    private IEnumerator RollText(string dialogue)
    {
        foreach (char c in dialogue) // for each letter add one of them to the text
        {
            viewText.text += c;
            yield return new WaitForSeconds(0.03f);
        }

        typingCoroutine = null;
    }
}
