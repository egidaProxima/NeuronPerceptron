

namespace NeuronPerceptron;

class Layer
{
    public Neuron[] Neurons { get; set; } = null!;



    public double[] Predict(byte[] inputs)
    {
        var neuronPredictions = new double[Neurons.Length];

        for (int i = 0; i < Neurons.Length; i++)
        {
            neuronPredictions[i] = Neurons[i].Predict(inputs);
        }

        var neuronsDecision = Functions.SoftMax(neuronPredictions);

        return neuronsDecision;
    }

    public void Train(byte[] inputs, byte[] rightAnswer, double studySpeed)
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