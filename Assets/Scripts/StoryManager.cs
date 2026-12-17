using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class StoryManager : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private TextCreator textCreator;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text choicesText;

    [Header("Sprite Renderers")]
    [SerializeField] private GameObject backgroundRenderer;
    [SerializeField] private GameObject Ming;
    [SerializeField] private GameObject Pedro;

    [SerializeField] private GameObject Yoelle;

    [SerializeField] private GameObject FadeIn;

    private TreeNode<StoryScene> current;
    private Stack<TreeNode<StoryScene>> history =
    new Stack<TreeNode<StoryScene>>();


    void Start()
    {
        current = StoryLoader.LoadStory(); 

        if (current != null)
            UpdateScene();
    }

    public void MakeChoice(int choice)
    {
        int index = choice - 1; // should just be deleted and fixed in sceneChange this is silly :3


        Debug.Log("MakeChoice called: " + choice);
        Debug.Log("Available children: " + current.Children.Count);


        if (index >= 0 && index < current.Children.Count)
        {
            history.Push(current);

            current = current.Children[index];

            UpdateScene();
        }
    }

    public void GoBack()
    {
        if (history.Count > 0)
        {
            current = history.Pop();

            UpdateScene();
        }
    }

    private void UpdateScene()
    {
        StoryScene scene = current.Value;

        // Update dialogue
        speakerText.text = scene.speaker;
        textCreator.ShowText(scene.dialogue);

        // Update background sprite
        Texture2D background = Resources.Load<Texture2D >(
            "Backgrounds/" + scene.background
        );
        RawImage backgroundImage = backgroundRenderer.GetComponent<RawImage>();
        if (background != null || backgroundImage != null)
        {

            if (backgroundImage.texture != background)
            {
                StartCoroutine(Fade());
                backgroundImage.texture = background;
            }
            backgroundRenderer.SetActive(true);
            Debug.Log("background found;");

        }
        else
        {
            Debug.LogWarning(
                "Missing background: " + scene.background
            );
        }

        // Show or hide characters
        Ming.SetActive(
            HasCharacter(scene, "Ming")
            );

        Pedro.SetActive(
            HasCharacter(scene, "Pedro")
        );
        Yoelle.SetActive(
            HasCharacter(scene, "Yoelle")
        );

        // Update choice text
        choicesText.text = "";

        if (scene.choices != null)
        {
            for (int i = 0; i < scene.choices.Length; i++)
            {
                choicesText.text +=
                    (i + 1) + ". " +
                    scene.choices[i].text + "\n";
            }
        }
    }
    public string GetChoiceText(int index)
    {
        if (current == null || current.Value.choices == null)
            return "";

        if (index >= 0 && index < current.Value.choices.Length)
        {
            return current.Value.choices[index].text;
        }

        return "";
    }
    private bool HasCharacter(
        StoryScene scene,
        string characterName)
    {
        if (scene.characters == null)
            return false;

        foreach (string character in scene.characters)
        {
            if (character == characterName)
                return true;
        }

        return false;
    }
        IEnumerator Fade()
    {
       
        FadeIn.SetActive(true);
        yield return new WaitForSeconds(2);
        FadeIn.SetActive(false);
    }   

}
