

using NeuronPerceptron.Layers;

namespace NeuronPerceptron;

class NeuronNetwork
{
    public HiddenLayer? HiddenLayer { get; set; }
    public OutputLayer? OutputLayer { get; set; }

    public double AReLU { get; set; }



    public double[] HiddenPredict(double[] inputs)
    {
        var predict = HiddenLayer!.Predict(inputs);
        return predict;
    }

    public double[] Predict(double[] inputs, double[]? hiddenPredict = null)
    {
        hiddenPredict ??= HiddenPredict(inputs);
        var predict = OutputLayer!.Predict(hiddenPredict);

        return predict;
    }

    public void Train(double[] inputs, double[] rightAnswer, double studySpeed)
    {
        var hiddenPredict = HiddenPredict(inputs);
        var predict = Predict(inputs, hiddenPredict);

        var outputErrors = OutputLayer!.GetErrors(inputs, rightAnswer);


        for (int i = 0; i < outputErrors.Length; i++)
        {
            //HiddenLayer.Train();
        }
    }
}