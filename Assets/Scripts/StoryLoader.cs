
using System.Collections.Generic;
using UnityEngine;

public static class StoryLoader
{
    public static TreeNode<StoryScene> LoadStory()
    {
        TextAsset file =
            Resources.Load<TextAsset>("Story/visual_novel_story_dialogue_limit");

        if (file == null)
        {
            Debug.LogError("Cannot find story.json!");
            return null;
        }

        StoryFile story =
            JsonUtility.FromJson<StoryFile>(file.text);

        if (story == null || story.scenes == null)
        {
            Debug.LogError("Story JSON is invalid.");
            return null;
        }

        // Find every scene by its ID.
        Dictionary<string, StoryScene> scenes =
            new Dictionary<string, StoryScene>();

        foreach (StoryScene scene in story.scenes)
        {
            if (string.IsNullOrEmpty(scene.id) ||
                scenes.ContainsKey(scene.id))
            {
                Debug.LogError("Missing or duplicate scene ID.");
                return null;
            }

            scenes.Add(scene.id, scene);
        }

        if (!scenes.ContainsKey("start"))
        {
            Debug.LogError("Story needs a 'start' scene.");
            return null;
        }

        // Build the tree, starting at "start".
        HashSet<string> used =
            new HashSet<string>();

        TreeNode<StoryScene> root =
            BuildNode("start", scenes, used);

        if (root == null)
            return null;

        if (used.Count != scenes.Count)
        {
            Debug.LogWarning(   
                "Some story scenes cannot be reached from start."
            );
        }

        return root;
    }

    private static TreeNode<StoryScene> BuildNode(
        string id,
        Dictionary<string, StoryScene> scenes,
        HashSet<string> used)
    {
        if (!scenes.TryGetValue(id, out StoryScene scene))
        {
            Debug.LogError("Missing destination: " + id);
            return null;
        }

        /* Prevent loops or multiple parents.   // changed since we want to have multiple parents.
        if (!used.Add(id))
        {
            Debug.LogError(
                "Scene used more than once: " + id
            );
            return null;
        }*/

        used.Add(id);


        TreeNode<StoryScene> node =
            new TreeNode<StoryScene>(scene);

        if (scene.choices != null)
        {
            if (scene.choices.Length > 3)
            {
                Debug.LogError(
                    "More than 3 choices at: " + id
                );
                return null;
            }

            foreach (StoryChoice choice in scene.choices)
            {
                TreeNode<StoryScene> child =
                    BuildNode(choice.next, scenes, used);

                if (child == null)
                    return null;

                node.AddChild(child);
            }
        }

        return node;
    }
}
