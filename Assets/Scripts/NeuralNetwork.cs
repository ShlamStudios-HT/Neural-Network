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

        //this is the delta that gets found when subtracting the expected value from the value recieved 
        double[] aiErrors = new double[solutionSize];
        //calculates new weights for the output layer nodes
        for(int i = 0; i < aiErrors.Length; i++)
        {
            aiErrors[i] = expectedOutput[i] - inputs[i];
        }

        //calculate hidden layer errors 
        int hiddenSize = layers[1].Nodes.Length;
        double[] hiddenErrors = new double[hiddenSize];
        calculateHiddenLayerOutputs(layers[1],hiddenErrors);
        for(int i = 0; i < hiddenErrors.Length; i++)
        {
            for (int j = 0; j < aiErrors.Length; j++)
            {
                double temp = hiddenErrors[i];
                hiddenErrors[i] = aiErrors[j] * temp;
                //Debug.Log("Hidden errors: " + hiddenErrors[i]);
            }
        }

        //calculate weights for the output layers
        updateWeights(2, aiErrors, learnRate);


        //for (int i = 0; i<aiErrors.Length; i++)
        //{
        //    for(int k = 0; k < layers[2].Nodes.Length; k++)
        //    {
        //        double tempWeight = layers[2].Nodes[k].Weights[i];
        //        layers[2].Nodes[k].Weights[i] = SigmoidDerivativeFunction(tempWeight) * aiErrors[i] * learnRate;
        //    }
        //}

        //updates the weights for all nodes
        //update weights of input layer
        updateWeights(1, hiddenErrors, learnRate);


        //for (int i = 0; i < hiddenErrors.Length; i++)
        //{
        //    for(int j = 0; j < layers[1].Nodes.Length; j++)
        //    {
        //        double temp = layers[1].Nodes[j].Weights[i];
        //        layers[1].Nodes[j].Weights[i] = SigmoidDerivativeFunction(temp) * hiddenErrors[i]*learnRate;
        //    }
        //}
        //starting with the output layer and going backwards
        
    }

    public void updateWeights(int layer, double[] errorArr, double learnRate)
    {
        
        for(int i = 0; i<errorArr.Length; i++)
        {
            for(int j = 0; j < layers[layer].Nodes.Length; j++)
            {
                double temp = layers[layer].Nodes[j].Weights[i];
                layers[layer].Nodes[j].Weights[i] += errorArr[i] * learnRate  * temp * SigmoidDerivativeFunction(layers[layer].Nodes[j].Output);
            }
        }
    }

    public void calculateHiddenLayerOutputs(Layer currentLayer, double[] arr)
    {
        int i = 0;
        for (int j = 0; j < currentLayer.Nodes.Length; j++)
        {
            Node currentNode = currentLayer.Nodes[j];

            arr[i] = currentNode.Output;
            i++;
        }
    }
}
