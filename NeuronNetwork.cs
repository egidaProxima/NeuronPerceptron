

using NeuronPerceptron.Layers;

namespace NeuronPerceptron;

class NeuronNetwork
{
    public required HiddenLayer HiddenLayer { get; set; }
    public required OutputLayer OutputLayer { get; set; }


    public required double AReLU { get; set; }
    public required double StudySpeed { get; set; }



    public double[] HiddenPredict(double[] inputs)
    {
        var predict = HiddenLayer.Predict(inputs);
        return predict;
    }

    public double[] Predict(double[] inputs, double[]? hiddenPredict = null)
    {
        hiddenPredict ??= HiddenPredict(inputs);
        var predict = OutputLayer.Predict(hiddenPredict);

        return predict;
    }

    public void Train(double[] inputs, double[] rightAnswer)
    {
        var hiddenPredict = HiddenPredict(inputs);
        var predict = Predict(inputs, hiddenPredict);

        var outputErrors = OutputLayer.GetErrors(hiddenPredict, rightAnswer);

        double[] hiddenRights = new double[HiddenLayer.Neurons.Length];


        for (int i = 0; i < hiddenRights.Length; i++)
        {
            double[] weights = OutputLayer.GetWeights(i);
            double sum = 0;

            for (int j = 0; j < weights.Length; j++)
            {
                sum += outputErrors[i] * weights[j];
            }

            sum = sum > 0 ? 1 : AReLU;

            hiddenRights[i] = sum;
        }

        HiddenLayer.Train(inputs, hiddenRights, StudySpeed);

        OutputLayer.Train(hiddenPredict, rightAnswer, StudySpeed);
    }
}