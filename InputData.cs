

namespace NeuronPerceptron;

class InputData
{
    public byte[] Signs { get; set; }
    public byte[] RightAnswer { get; set; }
    public InputData(byte[] signs, byte[] rightAnswer)
    {
        Signs = signs;
        RightAnswer = rightAnswer;
    }
}