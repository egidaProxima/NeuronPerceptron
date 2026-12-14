using System.Text;

namespace NeuronPerceptron._old;

abstract class NeuronLayer 
{
    public Neuron[] Neurons { get; set; } = null!;


    public NeuronLayer()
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
                sb.Append($"   w {j}: {Math.Round(weights[j], 3)}");
            }

            sb.Append($"   offset: {Math.Round(Neurons[i].NeuronParams.Offset, 3)}");
        }

        return sb.ToString();
    }
    public abstract double[] Predict(double[] inputs);

    public abstract void Train(double[] inputs, double[] rightAnswer, double studySpeed);
}