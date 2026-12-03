using System.Collections.Generic;
using UnityEngine;


// tree node stuff, bassically every node contains the choices made with backgrounds and text
public class TreeNode<T>
{
    public T Value { get; set; }

    public List<TreeNode<T>> Children { get; }
        = new List<TreeNode<T>>();

    public TreeNode<T> Parent { get; private set; }

    public TreeNode(T value)
    {
        Value = value;
    }

    public void AddChild(TreeNode<T> child)
    {
        child.Parent = this;
        Children.Add(child);
    }
}

