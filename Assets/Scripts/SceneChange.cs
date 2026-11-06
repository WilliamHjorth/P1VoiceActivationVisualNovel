using UnityEngine;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;
public class SceneChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Scene Change")]
    public string sceneOne = "Scene1";
    public string sceneTwo = "Scene2";
    public string sceneThree = "Scene3";

    public void CheckSpokenWords(string transcription)
    {

        Debug.Log("Transcription: " + transcription);
        // Convert the transcript to lowercase for case-insensitive matching
        string lowerTranscript = transcription.ToLower();

        // Check for keywords in the transcript and load the corresponding scene
        if (Regex.IsMatch(lowerTranscript, @"\b(one|1)\b"))
        {
            SceneManager.LoadScene(sceneOne);
        }
        else if (Regex.IsMatch(lowerTranscript, @"\b(two|2)\b"))
        {
            SceneManager.LoadScene(sceneTwo);
        }
        else if (Regex.IsMatch(lowerTranscript, @"\b(three|3)\b"))
        {
            SceneManager.LoadScene(sceneThree);
        }
    }
    private void LoadScene(string sceneName)
    {
        Debug.Log("Loading scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }
}
