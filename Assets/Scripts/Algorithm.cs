using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Algorithm : MonoBehaviour
{
    //public double feetForwardFunction(Layer[] layers, double[] inputs)
    // {
    //     //populate the input layer 
    //     for(int i = 0; i<inputs.Length; i++)
    //     {
    //         layers[0].Nodes[i].Output = inputs[i];
    //     }

    //     //populate the hidden layers here
    //     for(int i = 1; i< layers.Length; i++)
    //     {
    //         Layer currentLayer = layers[i];
    //         Layer previousLayer = layers[i - 1];
    //     }
    // }

    public void loadWeights(int totalWeights)
    {
        string docPath = "Assets/WeightSave.txt";
        double[] weightLines = new double[totalWeights];

        string document = "";
        try
        {
            var streamReader = new StreamReader(docPath);
            while ((document = streamReader.ReadLine()) != null)
            {
                double[] lines = new double[totalWeights];
                double[] tempContainer = new double[totalWeights];
                int cellTracker = 0;
                //splitting up each number with a comma and then placing them within a temporary array
                string[] temp = document.Split(",");
                for (int m = 0; m < temp.Length - 1; m++)
                {
                    //inserts each individual number from one line into the container which will house the numbers 
                    lines[m] = Double.Parse(temp[m]);
                    tempContainer[cellTracker] = lines[m];
                    Debug.Log(lines[m].ToString());
                    cellTracker++;

                }
            }

        }
        catch
        {
            Debug.Log("Could not read in the weights from the text file. ");
        }
    }
}
