using System.Collections.Generic;
using UnityEngine;


// tree node stuff, bassically every node ends up containing the choices made with backgrounds and text
public class TreeNode<T>
{
    public T Value { get; set; } //T is variable that can take any value

    public List<TreeNode<T>> Children { get; } // we cannot set the children list, but we can add to it. so we can add more children to the node. We are ommitting the setter;
        = new List<TreeNode<T>>();

    public TreeNode<T> Parent { get; private set; } // we can set a parent node for our back function.

    public int house;
    
    public TreeNode(T value) //Aa constructor for the tree node, we can set the value of the node when we create it.
    {
        Value = value;
    }

    public void AddChild(TreeNode<T> child) // We add a children to the node.
    {
        child.Parent = this; // the one node we are currenty on is a the parent
        Children.Add(child); //then we add a child to that parent.
    }
}

