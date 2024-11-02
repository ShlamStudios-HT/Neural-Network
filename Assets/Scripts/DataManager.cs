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
    [SerializeField] public List<double[]> inputs = new List<double[]>();
    
    [SerializeField] public List<GameObject> grid = new List<GameObject>();

    //list of the solutions so that it can be compared later 
    public List<int> solutions = new List<int>();
    public List<double> expectedOutputs = new List<double>(); //a list of what the expected nodes should be using the solutions

    //names of the text files
    public string testFiles = "Assets/Optdigits_test.txt";
    public string trainFiles = "Assets/Optdigits_train.txt";

    public string weightSaveFileName = "WeightSaveFile.txt";

    //keeps track of which item within the list of inputs is being shown on the grid
    public int shownGridNum = 0;

    //neural network variables here
    public NeuralNetwork NeuralNet;


    //shown variables for GUI
    public TextMeshProUGUI tmPro;
    public double accuratePercentage = 0;

    // Start is called before the first frame update
    void Start()
    {
        //makes a neural net with 3 total layers, one hidden layer with 34 nodes
        NeuralNet = new NeuralNetwork(new int[] { 64, 32, 10 });

        readDataSet(trainFiles);
        showGrid();
        expectedValueArr();

        startNeuralNetwork();
        //saveWeights(15360);
    }

    // Update is called once per frame
    void Update()
    {
        updatePercentage();
    }

    //insert the neural net functions here to create neural net and let it run 

    public void readDataSet(string fileLocation)
    {
        //reading in the data from each document and then placing them inside the list
        string document = "";
        try
        {
            var streamReader = new StreamReader(fileLocation);

            while((document = streamReader.ReadLine()) != null)
            {
                double[] lines = new double[64];
                double[] tempContainer = new double[64];
                int cellTracker = 0;
                //splitting up each number with a comma and then placing them within a temporary array
                string[] temp = document.Split(",");
                for (int m = 0; m < temp.Length-1; m++)
                {
                    
                    if (m == temp.Length-2)
                    {
                        int tempSol = Int32.Parse(document.Substring(document.Length-1));
                        solutions.Add(tempSol);
                        //Debug.Log("Solution record: " + tempSol);
                    }
                    //inserts each individual number from one line into the container which will house the numbers 
                    lines[m] = double.Parse(temp[m]);
                    tempContainer[cellTracker] = lines[m];
                    //Debug.Log(lines[m].ToString());
                    cellTracker++;

                }

                inputs.Add(tempContainer);
                //Debug.Log(document);
            }

        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
            Debug.Log(document);
        }

    }

    //changes rid color and number based on the current int array shown from the inputs list
    public void showGrid()
    {
        double[] tempGrid = inputs[shownGridNum];   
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

    //cycles through the grid for visuals 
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

    public void updatePercentage()
    {
        tmPro.text = accuratePercentage + "%";
    }
    //save and loading weights for the neural network
    public void saveWeights(int totalWeights)
    {
        string[] lines = new string[totalWeights];
        string docPath = "Assets/" ;

        using(StreamWriter outputFile = new StreamWriter(Path.Combine(docPath,weightSaveFileName)))
        {
            outputFile.Write(accuratePercentage);
            outputFile.WriteLine();
            foreach(Layer n in NeuralNet.layers)
            {
                foreach (Node m in n.Nodes)
                {
                    foreach(double d in m.Weights)
                    {
                        //need to revise to split the array of weights because weights is a double array
                        outputFile.Write(d + ",");
                    }
                    //outputFile.WriteLine(",");
                }
                outputFile.Write(Environment.NewLine);
            }
        }
    }

    public void loadWeights(int totalWeights)
    {
        string docPath = "Assets/"+weightSaveFileName;
        double[] weightLines = new double[totalWeights];

        List<double[]> weights = new List<double[]>();  
        string document = "";
        try
        {
            var streamReader = new StreamReader(docPath);
            //first line that is read is the accuracy percentage 
            accuratePercentage = Int32.Parse(streamReader.ReadLine()); 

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
            }
        }
        catch
        {
            Debug.Log("Could not read in the weights from the text file. ");
        }

        int nodeCounter = 1;
        int counter = 0;
        //insert the weights into the neural net 
        foreach (Layer n in NeuralNet.layers)
        {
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

    //takes from solutions to create a list of arrays for expected values to later be used for the backpropogation
    public void expectedValueArr()
    {
        for(int i = 0; i<solutions.Count; i++)
        {
            double[] expectedOutputArr = new double[10];
            for(int j = 0; j<10; j++)
            {
                if (solutions[i] == j)
                {
                    expectedOutputArr[j] = 1;
                }
                else
                {
                    expectedOutputArr[j] = 0;
                }
            }
        }
    }

    public void startNeuralNetwork()
    {
        double[] computerResults = new double[1];
        double[] computerAnswers = new double[inputs.Count];

        for (int epoch = 1; epoch < 5; epoch++)
        {
            for (int i = 0; i < inputs.Count; i++)
            {
                double biggestVoice = 0;
                computerResults = NeuralNet.feetForwardFunction(NeuralNet.layers, inputs[i]);
                double[] temp = expectedResults(solutions[i]);
                //assigns what the AI thinks the digit is based on the loudest node
                for(int j = 0; j< computerResults.Length; j++)
                {
                    if(computerResults[j] > biggestVoice)
                    {
                        biggestVoice = computerResults[j];
                        computerAnswers[i] = j;
                    }
                }
                NeuralNet.backPropogate(computerResults, temp, 0.1f, 10);
            }
            double correctRatio = 0;
            for (int i = 0; i < computerResults.Length; i++)
            {
                if (computerAnswers[i] == solutions[i])
                {
                    correctRatio++;
                }
                //Debug.Log(computerAnswers[i]);
            }
            accuratePercentage = 100 * (correctRatio / computerResults.Length);
            //Debug.Log("Correct percentage: " + accuratePercentage);

        }
    }

    public double[] expectedResults(double num)
    {
        int size = Int32.Parse(num.ToString());
        double[] output = new double[10];
        for(int i = 0; i < 10; i++)
        {
            if(i == num)
            {
                output[i] = 1;
            }
            else
            {
                output[i] = 0;
            }
        }
        return output;
    }

    public void ResetLists()
    {
        inputs = new List<double[]>();
        solutions = new List<int>();
        expectedOutputs = new List<double>();
    }
    public void trainNeuralNet()
    {
        ResetLists();
        readDataSet(trainFiles);
        showGrid();
        expectedValueArr();

        startNeuralNetwork();
    }

    public void testNeuralNet()
    {
        ResetLists();
        readDataSet(testFiles);
        showGrid();
        expectedValueArr();

        startNeuralNetwork();
    }
}
