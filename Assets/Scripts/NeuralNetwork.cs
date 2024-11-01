using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.WSA;

public class NeuralNetwork 
{

    public Layer[] layers;

    public NeuralNetwork(int[] layerData)
    {
        layers = new Layer[layerData.Length];
        //input layer 
        layers[0] = new Layer(layerData[0], 0);

        //creates the rest of the layers from the first hidden layer to the output
        for(int i = 1; i < layerData.Length; i++)
        {
            //takes in current layer data and the last one in order to make the new layer that connects 
            layers[i] = new Layer(layerData[i], layerData[i-1]);
        }
    }

    public double[] feetForwardFunction(Layer[] layers, double[] inputs)
    {
        //populate the input layer 
        for (int i = 0; i < inputs.Length; i++)
        {
            layers[0].Nodes[i].Output = inputs[i];
        }

        //populate the hidden layers here
        for (int i = 1; i < layers.Length; i++)
        {
            Layer currentLayer = layers[i];
            Layer previousLayer = layers[i - 1];

            //iterate through the nodes in that current layer 
            for(int j = 0; j < currentLayer.Nodes.Length; j++)
            {
                Node currentNode = currentLayer.Nodes[j];

                //takes the bias in order to not multiple by 0
                double output = currentNode.Bias;
                for(int k = 0; k<previousLayer.Nodes.Length; k++)
                {
                    //calculates the output of the current node by using the output of the last node then multiplying by the weights going from the last node to the current one
                    output += previousLayer.Nodes[k].Output * currentNode.Weights[k];
                    //uses sigmoid function here
                    currentNode.Output = SigmoidFunction(output);
                }
            }
        }
        //returns the outputs of the output layer nodes inside a double array 
        Layer outputLayer = layers[layers.Length - 1];
        return outputLayer.Nodes.Select(n => n.Output).ToArray();
    }

    public double SigmoidFunction(double input)
    {
        //insert sigmoid function then return value 
        double output = 1/(1+Mathf.Exp((float)-input));
        return output; 
    }

    //derivative of sigmoid
    public double SigmoidDerivativeFunction(double input)
    {
        double output = input * (1 - input);
        return output;
    }

    //BackPropogation Segment here
    //insert the array of inputs, the expected output arr, and the learnRate (solutionSize should be 10 but in the case it is not)
    public void backPropogate(double[] inputs, double[] expectedOutput, double learnRate, int solutionSize)
    {
        double[] feetForwardOutput = feetForwardFunction(layers, inputs);

        //this is the delta that gets found when subtracting the expected value from the value recieved 
        double[] aiErrors = new double[solutionSize];
        //calculates new weights for the output layer nodes
        for(int i = 0; i < aiErrors.Length; i++)
        {
            aiErrors[i] = expectedOutput[i] - feetForwardOutput[i];
        }

        //calculate weights for the hidden layers


        //updates the weights for all nodes
        //update weights of output layer first
        for(int j = layers.Length-1; j > 0; j-- )
        {
            Layer currentLayer = layers[j];
            for(int k = 0; k<currentLayer.Nodes.Length; k++)
            {
                Node currentNode = currentLayer.Nodes[k];
                for(int l = 0; l < currentNode.Weights.Length; l++)
                {
                    //currentNode.Weights[l] += learnRate * aiErrors[k]*
                }
            }
        }
    }

    public void calculateHiddenLayerWeights(double[] errorFix)
    {

    }
}
