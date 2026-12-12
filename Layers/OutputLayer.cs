using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron.Layers;

class OutputLayer : Layer
{
    public override double[] Predict(double[] inputs)
    {
        var neuronPredictions = new double[Neurons.Length];

        for (int i = 0; i < Neurons.Length; i++)
        {
            neuronPredictions[i] = Neurons[i].Predict(inputs);
        }

        var neuronsDecision = Functions.SoftMax(neuronPredictions);

        return neuronsDecision;
    }


    public override void Train(double[] inputs, double[] rightAnswer, double studySpeed)
    {
        var errors = GetErrors(inputs, rightAnswer);


        for (int i = 0; i < Neurons.Length; i++)
        {
            Neurons[i].Train(inputs, errors[i], studySpeed);
        }
    }
    
    public double[] GetErrors(double[] inputs, double[] rightAnswer)
    {
        var neuronsDecision = Predict(inputs);

        var errors = new double[Neurons.Length];
        for (int i = 0; i < Neurons.Length; i++)
        {
            errors[i] = neuronsDecision[i] - rightAnswer[i];
        }

        return errors;
    }

    public double[] GetWeights(int weightIndex)
    {
        double[] weights = new double[Neurons.Length];

        for (int i = 0; i < Neurons.Length; i++)
        {
            weights[i] = Neurons[i].GetWeights()[weightIndex];
        }

        return weights;
    }
}