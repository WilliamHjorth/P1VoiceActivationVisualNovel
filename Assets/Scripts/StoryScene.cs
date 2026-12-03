
using System;

[Serializable]
public class StoryScene
{
    public string id;
    public string speaker;
    public string dialogue;

    public string background;
    public string[] characters;

    public StoryChoice[] choices;
}

[Serializable]
public class StoryChoice
{
    public string text;
    public string next;
}

[Serializable]
public class StoryFile
{
    public StoryScene[] scenes;
}
