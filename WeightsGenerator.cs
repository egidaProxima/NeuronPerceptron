using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuronPerceptron;

class WeightsGenerator
{

    public int Max { get; set; }
    public int Min { get; set; }

    public int Divider { get; set; }

    private Random _random { get; set; }


    public WeightsGenerator(int min, int max, int divider)
    {
        Max = max;
        Min = min;
        Divider = divider;

        _random = new Random();
    }

    public double Get()
    {
        return _random.Next(Min, Max) / Divider;
    }
}