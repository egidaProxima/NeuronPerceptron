using System.Text;

namespace NeuronPerceptron.Layers;

abstract class Layer
{
    public Neuron[] Neurons { get; set; } = null!;


    public Layer()
    {

    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder("neurons:\n");

        for (int i = 0; i < Neurons.Length; i++)
        {
            sb.Append($"\n");
            var weights = Neurons[i].GetWeights();

            for (int j = 0; j < weights.Length; j++)
            {
                sb.Append($"   w {j}: {weights[j]}");
            }

            sb.Append($"   offset: {Neurons[i].NeuronParams.Offset}");
        }

        return sb.ToString();
    }
    public abstract double[] Predict(double[] inputs);

    public abstract void Train(double[] inputs, double[] rightAnswer, double studySpeed);
}