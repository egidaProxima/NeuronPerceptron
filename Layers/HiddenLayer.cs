using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron.Layers;

class HiddenLayer : Layer
{
    public double a { get; set; }


    public override double[] Predict(double[] inputs)
    {
        var neuronPredictions = new double[Neurons.Length];

        for (int i = 0; i < Neurons.Length; i++)
        {
            neuronPredictions[i] = Neurons[i].Predict(inputs);
        }

        var neuronsDecision = Functions.LReLU(neuronPredictions, a);

        return neuronsDecision;
    }

    public override void Train(double[] inputs, double[] rightAnswer, double studySpeed)
    {
        var neuronsDecision = Predict(inputs);

        var errors = new double[Neurons.Length];
        for (int i = 0; i < Neurons.Length; i++)
        {
            errors[i] = neuronsDecision[i] - rightAnswer[i];
            Neurons[i].Train(inputs, errors[i], studySpeed);
        }
    }
}