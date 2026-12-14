

using NeuronPerceptron.Layers;

namespace NeuronPerceptron;

class NeuronNetwork
{
    public required HiddenLayer HiddenLayer { get; set; }
    public required OutputLayer OutputLayer { get; set; }


    public required double AReLU { get; set; }
    public required double StudySpeed { get; set; }



    public override string ToString()
    {
        var hiddenLayer = HiddenLayer.ToString();
        var outputLayer = OutputLayer.ToString();

        return $"network:\n" +
            $" hidden layer:\n" +
            $"  {hiddenLayer}\n" +
            $" output layer:\n" +
            $"  {outputLayer}\n";
    }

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

    public void Train(double[] inputs, double[] rightAnswer, out double crossEntropy)
    {
        var hiddenPredict = HiddenPredict(inputs);

        var outputPredict = OutputLayer.Predict(hiddenPredict);
        
        var outputErrors = OutputLayer.GetErrors(hiddenPredict, rightAnswer);

        double[] hiddenErrors = new double[HiddenLayer.Neurons.Length];


        for (int i = 0; i < hiddenErrors.Length; i++)
        {
            double[] weights = OutputLayer.GetWeights(i); // i'th of weights of neurons of output layer 
            double sum = 0;

            for (int j = 0; j < weights.Length; j++)
            {
                sum += outputErrors[j] * weights[j];
            }

            sum *= hiddenPredict[i] > 0 ? 1 : AReLU;

            hiddenErrors[i] = sum;
        }

        HiddenLayer.Train(inputs, hiddenErrors, StudySpeed);

        OutputLayer.Train(hiddenPredict, rightAnswer, StudySpeed);

        crossEntropy = 0;

        for (int i = 0; i < outputPredict.Length; i++)
        {
            crossEntropy += rightAnswer[i] * Math.Log(outputPredict[i]);
        }
    }
}