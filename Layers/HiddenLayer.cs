using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron.Layers;

class HiddenLayer : Layer
{
    public double AReLU { get; set; }


    public override double[] Predict(double[] inputs)
    {
        var neuronPredictions = new double[Neurons.Length];

        for (int i = 0; i < Neurons.Length; i++)
        {
            neuronPredictions[i] = Neurons[i].Predict(inputs);
        }

        var neuronsDecision = Functions.LReLU(neuronPredictions, AReLU);

        return neuronsDecision;
    }

    public override void Train(double[] inputs, double[] errors, double studySpeed)
    {
        for (int i = 0; i < Neurons.Length; i++)
        {
            Neurons[i].Train(inputs, errors[i], studySpeed);
        }
    }
}