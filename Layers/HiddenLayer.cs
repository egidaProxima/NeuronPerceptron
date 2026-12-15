


namespace NeuronPerceptron.Layers;

class HiddenLayer : MatrixLayer
{
    public double AReLU { get; set; }


    public override double[] Predict(double[] inputs)
    {
        (int m, int n) = GetMatrixDimension();

        double[] predictions = new double[m];


        for (int neuron = 0; neuron < m; neuron++)
        {
            double prediction = 0;
            for (int weight = 0; weight < n; weight++)
            {
                prediction += Weights[neuron, weight] * inputs[weight];
            }

            predictions[neuron] = prediction + Offsets[neuron];
        }

        var neuronsDecision = Functions.LReLU(predictions, AReLU);

        return neuronsDecision;
    }

}