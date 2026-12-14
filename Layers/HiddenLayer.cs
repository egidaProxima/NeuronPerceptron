using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron.Layers;

class HiddenLayer : MatrixLayer
{
    public double AReLU { get; set; }


    public new double[] Predict(double[] inputs)
    {
        var neuronPredictions = base.Predict(inputs);

        var neuronsDecision = Functions.LReLU(neuronPredictions, AReLU);

        return neuronsDecision;
    }
}