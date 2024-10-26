using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node 
{
    public double Bias { get; set; }
    public double[] Weights { get; set; } = Array.Empty<double>();
    public double Output { get; set; }
    public double Input { get; set; }


    //node constructor for nodes not in the first layer
    //previousLayerNodeNum = the amount of nodes in the previous layer
    public Node(int previousLayerNodeNum)
    {
        if(previousLayerNodeNum > 0)
        {
            //weights array will have enough weights to connect to the previous node from the last layer 
            Weights = new double[previousLayerNodeNum];
            for(int i = 0; i < Weights.Length; i++)
            {
                Weights[i] = initializeRandom() / Math.Sqrt(previousLayerNodeNum);
                //Debug.Log("Weights: "+Weights[i]);
            }
            Bias = 1;
            //Bias = initializeRandom()/Math.Sqrt(previousLayerNodeNum);
        }
    }

    //randomizes weights for the first initiation
    public double initializeRandom()
    {
        System.Random random = new System.Random();
        double num1 = 1 - random.NextDouble();
        return num1;
    }


}
