using UnityEngine;

using System.Text.RegularExpressions;
public class SceneChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Scene Change")] 

    [SerializeField] private StoryManager storyManager;

    public GameObject background; // preety sure this can just be deleted and is uselesss.



    public void CheckSpokenWords(string transcription)
    {

        Debug.Log("Transcription: " + transcription);
        // Convert the transcript to lowercase for case-insensitive matching
        string lowerTranscript = NormalizeText(transcription);

        string choiceText1 = NormalizeText(
            storyManager.GetChoiceText(0));

        string choiceText2 = NormalizeText(
            storyManager.GetChoiceText(1));

        string choiceText3 = NormalizeText(
            storyManager.GetChoiceText(2));


        Debug.Log("Transcript: [" + lowerTranscript + "]"); // debug so we can read what our choices are.
        Debug.Log("Choice 1: [" + choiceText1 + "]");
        Debug.Log("Choice 2: [" + choiceText2 + "]");
        Debug.Log("Choice 3: [" + choiceText3 + "]");
        // Check for keywords in the transcript and do something :3

        if (Regex.IsMatch(lowerTranscript, @"\b(back|Back|go back|Go back)\b")) // this is normalized dont need Back and back
        {
            storyManager.GoBack();
        }
        else if (choiceText1 != "" && 
            Regex.IsMatch(lowerTranscript,
            @"\b" + Regex.Escape(choiceText1) + @"|(continue)\b")) // != is not equal.
        {
           
            storyManager.MakeChoice(1);
        }
        else if (choiceText2 != "" &&
             Regex.IsMatch(lowerTranscript,
             @"\b" + Regex.Escape(choiceText2) + @"\b"))
        {
            
            storyManager.MakeChoice(2);
        }
        else if (choiceText3 != "" &&
            Regex.IsMatch(lowerTranscript,
            @"\b" + Regex.Escape(choiceText3) + @"\b"))
        {
            
            storyManager.MakeChoice(3);
        }

    }


    private string NormalizeText(string text)
    {
        text = (text ?? "").ToLowerInvariant(); // makes it lowercase.

        text = Regex.Replace(text, @"[^\w\s]", ""); // removes punctuation and special characters, keeping only letters, numbers, and whitespace.

        return Regex.Replace(text, @"\s+", " ").Trim(); //  removes extra whitespace and trims leading/trailing spaces.
    }
}
