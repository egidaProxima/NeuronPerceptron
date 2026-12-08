using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron;

class Generator
{

    public int Max { get; set; }
    public int Min { get; set; }

    public int Divider { get; set; }


    public int WeightsCount { get; set; }
    public int NeuronsCount { get; set; }



    private Random _random { get; set; }


    public Generator(int min, int max, int divider, int weightsCount, int neuronsCount)
    {
        Max = max;
        Min = min;
        Divider = divider;

        WeightsCount = weightsCount;
        NeuronsCount = neuronsCount;

        _random = new Random();
    }

    public double GetFloat()
    {
        return _random.Next(Min, Max) / Divider;
    }

    public double[] GetWeights()
    {
        var weights = new double[WeightsCount];

        for (int i = 0; i < weights.Length; i++)
        {
            weights[i] = GetFloat();
        }

        return weights;
    }
    public NeuronParams GetNeuronParams()
    {
        return new NeuronParams { Weights = GetWeights(), Offset = GetFloat() };
    }

    public Neuron GetNeuron()
    {
        return new Neuron { NeuronParams = GetNeuronParams() };
    }

    public Layer GetLayer()
    {
        var neurons = new Neuron[NeuronsCount];

        for (int i = 0; i < neurons.Length; i++)
        {
            neurons[i] = GetNeuron();
        }

        return new Layer { Neurons = neurons };
    }
}