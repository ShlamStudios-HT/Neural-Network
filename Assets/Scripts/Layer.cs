using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Layer 
{
    public Node[] Nodes { get; set; } = Array.Empty<Node>();


    //creates a layer that connects the current nodes with the previous layer nodes, so that there are the right amount of weights connecting the nodes 
    public Layer(int nodeNumber, int previousLayerNodeNum)
    {
        Nodes = new Node[nodeNumber];

        for(int i = 0; i < Nodes.Length; i++)
        {
            Nodes[i] = new Node(previousLayerNodeNum);
        }
    }
}
