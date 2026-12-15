
namespace NeuronPerceptron.Layers;

interface ILayer
{
    public abstract double[] Predict(double[] inputs);

    //public abstract void Train(double[] inputs, double studySpeed, double[]? errors = null, double[]? rightAnswers = null);

    public abstract double[] GetErrors(double[] inputs, double[] rightAnswer);

    public abstract double[] GetWeights(int weightIndex);
}