


namespace NeuronPerceptron;

public class NeuronParams
{
    public required double[] Weights { get; set; }
    public required double Offset { get; set; }
}

class Neuron
{
    public NeuronParams NeuronParams { get; set; } = null!;

    /*public Neuron(NeuronParams neuronParams)
    {
        NeuronParams = neuronParams;
    }*/


    public override string ToString()
    {
        var result = "weights: ";

        for (int i = 0; i < NeuronParams.Weights.Length; i++)
        {
            result += $"i: {NeuronParams.Weights[i]} ";
        }

        result += $"\noffset: {NeuronParams.Offset}";

        return result;
    }


    public double Predict(byte[] inputs)
    {
        if (NeuronParams == null)
            throw new NullReferenceException(message:$"params aren't set");

        if (inputs.Length != NeuronParams.Weights.Length)
            throw new ArgumentException(message: $"count of params don't match {inputs.Length} and {NeuronParams.Weights.Length}");


        double prediction = 0;
        for (int i = 0; i < NeuronParams.Weights.Length; i++)
        {
            prediction += NeuronParams.Weights[i] * inputs[i] + NeuronParams.Offset;
        }

        //return Functions.FSigma(prediction);
        return prediction;
    }


    public NeuronParams Train(byte[] inputs, double error, double studySpeed)
    {
        for (int i = 0; i < NeuronParams.Weights.Length; i++)
        {
            NeuronParams.Weights[i] = NeuronParams.Weights[i] - studySpeed * (error * inputs[i]);
        }

        NeuronParams.Offset = NeuronParams.Offset - studySpeed * error;

        return NeuronParams;
    }


    /*public NeuronParams Train(byte[] inputs, double rightAnswer, double studySpeed)
    {
         var predict = Predict(inputs);

         var dSigma = 2 * (predict - rightAnswer) * predict * (1 - predict);

         for (int i = 0; i < NeuronParams.Weights.Length; i++)
         {
             NeuronParams.Weights[i] = NeuronParams.Weights[i] - studySpeed * (dSigma * inputs[i]);
         }

         NeuronParams.Offset = NeuronParams.Offset - studySpeed * dSigma;

         return NeuronParams;
    }*/
}