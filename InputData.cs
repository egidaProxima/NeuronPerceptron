

namespace NeuronPerceptron;

class InputData
{
    public double[] Signs { get; set; }
    public double[] RightAnswer { get; set; }
    public InputData(double[] signs, double[] rightAnswer)
    {
        Signs = signs;
        RightAnswer = rightAnswer;
    }
}