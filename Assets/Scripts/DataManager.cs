using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
                grid[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                grid[i].GetComponent<Image>().color = Color.white;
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
}
