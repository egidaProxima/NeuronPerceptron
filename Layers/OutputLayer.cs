using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron.Layers;

class OutputLayer : MatrixLayer
{
    public new double[] Predict(double[] inputs)
    {
        var neuronPredictions = base.Predict(inputs);

        var neuronsDecision = Functions.SoftMax(neuronPredictions);

        return neuronsDecision;
    }


    
    /*public double[] GetErrors(double[] inputs, double[] rightAnswer)
    {
        var neuronsDecision = Predict(inputs);

        var errors = new double[Neurons.Length];
        for (int i = 0; i < Neurons.Length; i++)
        {
            errors[i] = neuronsDecision[i] - rightAnswer[i];
        }

        return errors;
    }*/

    /*public double[] GetWeights(int weightIndex)
    {
        double[] weights = new double[Neurons.Length];

        for (int i = 0; i < Neurons.Length; i++)
        {
            weights[i] = Neurons[i].GetWeights()[weightIndex];
        }

        return weights;
    }*/
}