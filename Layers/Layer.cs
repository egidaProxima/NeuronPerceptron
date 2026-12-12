namespace NeuronPerceptron.Layers;

abstract class Layer
{
    public Neuron[] Neurons { get; set; } = null!;


    public Layer()
    {

    }

    public abstract double[] Predict(double[] inputs);

    public abstract void Train(double[] inputs, double[] rightAnswer, double studySpeed);
}