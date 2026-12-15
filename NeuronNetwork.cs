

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


    public void AccumulateGradients(double[] inputs, double[] rightAnswer)
    {
        var hiddenPredict = HiddenPredict(inputs);

        var outputErrors = OutputLayer.GetErrors(hiddenPredict, rightAnswer);


        double[] hiddenErrors = new double[HiddenLayer.GetMatrixDimension().m]; // m - neurons count


        for (int i = 0; i < hiddenErrors.Length; i++)
        {
            double[] weights = OutputLayer.GetWeights(i); // i'th weight of each neuron of output layer 
            double sum = 0;

            for (int j = 0; j < weights.Length; j++)
                sum += outputErrors[j] * weights[j];

            sum *= hiddenPredict[i] > 0 ? 1 : AReLU;

            hiddenErrors[i] = sum;
        }



        HiddenLayer.AccumulateGradients(inputs, errors: hiddenErrors);
        OutputLayer.AccumulateGradients(hiddenPredict, rightAnswers: rightAnswer);

    }

    public void ApplyGradients(double studySpeed, int batchSize)
    {
        HiddenLayer.ApplyGradients(studySpeed, batchSize);
        OutputLayer.ApplyGradients(studySpeed, batchSize);
    }

    
    public double CheckEntropy(double[] inputs, double[] rightAnswer)
    {
        var hiddenPredict = HiddenPredict(inputs);
        var outputPredict = OutputLayer.Predict(hiddenPredict);    



        double crossEntropy = 0;
        for (int i = 0; i < outputPredict.Length; i++)
            crossEntropy -= rightAnswer[i] * Math.Log(outputPredict[i]);

        return crossEntropy;
    }
}