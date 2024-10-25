using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Layer : MonoBehaviour
{
    public Node[] Nodes { get; set; } = Array.Empty<Node>();

    public Layer()
    {

    }

    public Layer(int nodeNumber, int previousLayerNodeNum)
    {
        Nodes = new Node[nodeNumber];

        for(int i = 0; i < Nodes.Length; i++)
        {
            Nodes[i] = new Node(previousLayerNodeNum);
        }
    }
}
