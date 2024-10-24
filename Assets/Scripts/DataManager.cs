using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class DataManager : MonoBehaviour
{
    //static dataManager that holds all the data from the text files and can then be used in the neural network and nodes
    static DataManager dataInstance = new DataManager();


    //inputs from the text file organized as int arrays 
    [SerializeField] public List<int[]> inputs = new List<int[]>();
    
    [SerializeField] public List<GameObject> grid = new List<GameObject>();

    //list of the solutions so that it can be compared later 
    public List<int> solutions = new List<int>();

    //names of the text files
    public string testFiles = "Assets/Optdigits_test.txt";
    public string trainFiles = "Assets/Optdigits_train.txt";

    //keeps track of which item within the list of inputs is being shown on the grid
    public int shownGridNum = 0;

    //neural network variables here
    public NeuralNetwork NeuralNet;

    // Start is called before the first frame update
    void Start()
    {
        readDataSet(testFiles);
        showGrid();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void readDataSet(string fileLocation)
    {
        //reading in the data from each document and then placing them inside the list
        string document = "";
        try
        {
            var streamReader = new StreamReader(fileLocation);

            while((document = streamReader.ReadLine()) != null)
            {
                int[] lines = new int[64];
                int[] tempContainer = new int[64];
                int cellTracker = 0;
                //splitting up each number with a comma and then placing them within a temporary array
                string[] temp = document.Split(",");
                for (int m = 0; m < temp.Length-1; m++)
                {
                    
                    if (m == temp.Length-2)
                    {
                        int tempSol = Int32.Parse(document.Substring(document.Length-1));
                        solutions.Add(tempSol);
                        Debug.Log("Solution record: " + tempSol);
                    }
                    //inserts each individual number from one line into the container which will house the numbers 
                    lines[m] = Int32.Parse(temp[m]);
                    tempContainer[cellTracker] = lines[m];
                    Debug.Log(lines[m].ToString());
                    cellTracker++;

                }

                inputs.Add(tempContainer);
                Debug.Log(document);
            }

        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
            Debug.Log(document);
        }

    }

    public void showGrid()
    {
        int[] tempGrid = inputs[shownGridNum];   
        for (int i = 0; i < grid.Count; i++) {
            grid[i].GetComponentInChildren<TMP_Text>().text = tempGrid[i].ToString();
            if (tempGrid[i] == 0)
            {
                grid[i].GetComponent<UnityEngine.UI.Image>().color = Color.red;
            }
            else
            {
                grid[i].GetComponent<UnityEngine.UI.Image>().color = Color.white;
            }
        }
    }


    public void nextGrid()
    {
        if (shownGridNum < grid.Count)
        {
            shownGridNum++;
        }
        else
        {
            shownGridNum = 0;
        }
    }

    //save and loading weights for the neural network
    public void saveWeights(int totalWeights)
    {
        string[] lines = new string[totalWeights];
        string docPath = "Assets/" ;

        using(StreamWriter outputFile = new StreamWriter(Path.Combine(docPath,"WeightSave.txt")))
        {
            foreach(Layer n in NeuralNet.layers)
            {
                foreach (Node m in n.Nodes)
                {
                    foreach(double d in m.Weights)
                    {
                        //need to revise to split the array of weights because weights is a double array
                        outputFile.Write(d + ",");
                    }
                }
                outputFile.Write(Environment.NewLine);
            }
        }
    }

    public void loadWeights(int totalWeights)
    {
        string docPath = "Assets/WeightSave.txt";
        double[] weightLines = new double[totalWeights];

        List<double[]> weights = new List<double[]>();  
        string document = "";
        try
        {
            var streamReader = new StreamReader(docPath);
            while ((document = streamReader.ReadLine()) != null)
            {
                double[] lines = new double[totalWeights];
                int cellTracker = 0;
                //splitting up each number with a comma and then placing them within a temporary array
                string[] temp = document.Split(",");
                for (int m = 0; m < temp.Length-1; m++)
                {
                    //inserts each individual number from one line into the container which will house the numbers 
                    lines[m] = Double.Parse(temp[m]);
                    Debug.Log(lines[m].ToString());
                    cellTracker++;

                }
                weights.Add(lines);
                //NeuralNet.layers[cellTracker].Nodes[m].Weights = lines;
            }
        }
        catch
        {
            Debug.Log("Could not read in the weights from the text file. ");
        }

        int nodeCounter = 0;
        //insert the weights into the neural net 
        foreach(Layer n in NeuralNet.layers)
        {
            int counter = 0;
            foreach(Node m in n.Nodes)
            {
                for(int i = 0; m.Weights.Length > 0; i++)
                {
                    m.Weights[i] = weights[nodeCounter].ElementAt(counter);
                    counter++;
                }
                nodeCounter++;
            }
        }
    }
}
