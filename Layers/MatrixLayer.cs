

using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NeuronPerceptron.Layers;


//public enum Function
//{
//    SoftMax,
//    LeakyReLu
//}

public abstract class MatrixLayer// : ILayer
{
    // m - neurons count, n - weights count

    public double[,] Weights { get; set; } = null!;
    public double[] Offsets { get; set; } = null!;


    private double[,] _weightGradients = null!;
    private double[] _offsetGradients = null!;


    public MatrixLayer()
    {

    }


    public abstract double[] Predict(double[] inputs);


    public void AccumulateGradients(double[] inputs, double[]? errors = null, double[]? rightAnswers = null)
    {
        (int m, int n) = GetMatrixDimension();

        if (_weightGradients == null)
        {
            _weightGradients = new double[m,n];
            _offsetGradients = new double[m];
        }

        errors ??= GetErrors(inputs, rightAnswers!);


        for (int neuron = 0; neuron < m; neuron++)
        {
            for (int weight = 0; weight < n; weight++)
            {
                _weightGradients[neuron, weight] += errors[neuron] * inputs[weight];
            }

            _offsetGradients[neuron] += errors[neuron];
        }
    }
    
    public void ApplyGradients(double studySpeed, int batchSize)
    {
        (int m, int n) = GetMatrixDimension();


        for (int neuron = 0; neuron < m; neuron++)
        {
            for (int weight = 0; weight < n; weight++)
            {
                Weights[neuron, weight] -= _weightGradients[neuron, weight] / batchSize  * studySpeed;
            }

            Offsets[neuron] -= _offsetGradients[neuron] * studySpeed;
        }



        _weightGradients = null!;
        _offsetGradients = null!;
    }

    /*
    public void Train(double[] inputs, double studySpeed, double[]? errors = null, double[]? rightAnswers = null)
    {
        errors ??= GetErrors(inputs, rightAnswers!);

        (int m, int n) = GetMatrixDimension();


        for (int neuron = 0; neuron < m; neuron++)
        {
            for (int weight = 0; weight < n; weight++)
            {
                Weights[neuron,weight] -= studySpeed * (errors[neuron] * inputs[weight]);
            }

            Offsets[neuron] -= studySpeed * errors[neuron];
        }
    }*/

    public double[] GetErrors(double[] inputs, double[] rightAnswer)
    {
        (int m, int n) = GetMatrixDimension();


        var neuronsDecision = Predict(inputs);

        var errors = new double[m];
        for (int i = 0; i < m; i++)
        {
            errors[i] = neuronsDecision[i] - rightAnswer[i];
        }

        return errors;
    }


    public double[] GetWeights(int weightIndex)
    {
        (int m, int n) = GetMatrixDimension();


        var weights = new double[m];
        

        for (int neuron = 0; neuron < m; neuron++)
        {
            weights[neuron] = Weights[neuron, weightIndex];
        }

        return weights;
    }

    public (int m, int n) GetMatrixDimension() => (Weights.GetLength(0), Weights.GetLength(1));


}