using NeuronPerceptron.Layers;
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


    //public int WeightsCount { get; set; }
    //public int NeuronsCount { get; set; }



    private Random _random { get; set; }


    public Generator(int min, int max, int divider/*, int weightsCount, int neuronsCount*/)
    {
        Max = max;
        Min = min;
        Divider = divider;

        //WeightsCount = weightsCount;
        //NeuronsCount = neuronsCount;

        _random = new Random();
    }

    private double GetFloat()
    {
        return _random.Next(Min, Max) / (double)Divider;
    }

    private double[] GetWeights(int count)
    {
        var weights = new double[count];

        for (int i = 0; i < weights.Length; i++)
        {
            weights[i] = GetFloat();
        }

        return weights;
    }
    private NeuronParams GetNeuronParams(int count)
    {
        return new NeuronParams { Weights = GetWeights(count), Offset = GetFloat() };
    }

    private Neuron GetNeuron(int count)
    {
        return new Neuron { NeuronParams = GetNeuronParams(count) };
    }


    private Neuron[] GetNeurons(int neuronsCount, int weightsCount)
    {
        var neurons = new Neuron[neuronsCount];

        for (int i = 0; i < neuronsCount; i++)
        {
            neurons[i] = GetNeuron(weightsCount);
        }
        return neurons;
    }


    private OutputLayer GetOutputLayer(int neuronsCount, int weightsCount)
    {
        var neurons = GetNeurons(neuronsCount, weightsCount);

        return new OutputLayer { Neurons = neurons };
    }

    private HiddenLayer GetHiddenLayer(int neuronsCount, int weightsCount, double aLReLU)
    {
        var neurons = GetNeurons(neuronsCount, weightsCount);

        return new HiddenLayer { Neurons = neurons, AReLU = aLReLU };
    }

    public NeuronNetwork GetNeuronNetwork(int signsCount, int classificationsCount, int hiddenNeuronsInLayerCount, double aLReLU, double studySpeed)
    {
        //Console.WriteLine($"hidden layer settings: neurons: {hiddenNeuronsInLayerCount}, weights: {signsCount}");
        //Console.WriteLine($"output layer settings: neurons: {classificationsCount}, weights: {hiddenNeuronsInLayerCount}");

        var hiddenLayer = GetHiddenLayer(hiddenNeuronsInLayerCount, signsCount, aLReLU);
        var outputLayer = GetOutputLayer(classificationsCount, hiddenNeuronsInLayerCount);


        //Console.WriteLine($"hidden layer actual: neurons: {hiddenLayer.Neurons.Length}, weights: {hiddenLayer.Neurons[0].GetWeights().Length}");
        //Console.WriteLine($"output layer actual: neurons: {outputLayer.Neurons.Length}, weights: {outputLayer.Neurons[0].GetWeights().Length}");

        var network = new NeuronNetwork { HiddenLayer = hiddenLayer, OutputLayer = outputLayer, StudySpeed = studySpeed, AReLU = aLReLU };

        return network;
    }
}