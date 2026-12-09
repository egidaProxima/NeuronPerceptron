

namespace NeuronPerceptron;

public class Animal
{
    public byte[] Signs { get; set; }
    public byte[] TypeCode { get; set; }
    public string Name { get; set; }

    public Animal(byte[] signs, byte[] type, string name)
    {
        Signs = signs;
        TypeCode = type;
        Name = name;
    }
}

class IOManager
{
    private Animal[] _rawTrainData;
    private InputData[] _trainData;

    private Animal[] _rawTestData;
    private InputData[] _testData;


    private Encoder _encoder;


    public IOManager()
    {
        _encoder = new Encoder();

        _rawTrainData =
        [
            new (_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Flies), _encoder.GetCodeByAnimal(Animals.Bird), "eagle"),
            new (_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Swims), _encoder.GetCodeByAnimal(Animals.Bird), "penguin"),
            new (_encoder.GetCodeBySigns(Signs.Fur, Signs.Swims), _encoder.GetCodeByAnimal(Animals.Mammal), "dog"),

            new(_encoder.GetCodeBySigns(Signs.Fur, Signs.Flies, Signs.Skin), _encoder.GetCodeByAnimal(Animals.Mammal), "bat"),
            new(_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs), _encoder.GetCodeByAnimal(Animals.Bird), "ostrich"),
            new(_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Fur, Signs.Swims), _encoder.GetCodeByAnimal(Animals.Mammal), "platypus"),

            new(_encoder.GetCodeBySigns(Signs.Fur, Signs.Swims), _encoder.GetCodeByAnimal(Animals.Mammal), "bear"),
            new(_encoder.GetCodeBySigns(Signs.Swims, Signs.Eggs, Signs.Skin), _encoder.GetCodeByAnimal(Animals.Fish), "shark"),
            new(_encoder.GetCodeBySigns(Signs.Swims, Signs.Flies, Signs.Eggs), _encoder.GetCodeByAnimal(Animals.Fish), "fly-fish"),
        ];

        _trainData = BuildData(_rawTrainData);


        _rawTestData =
        [
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin), _encoder.GetCodeByAnimal(Animals.Mammal), "dolphin"),
            new (_encoder.GetCodeBySigns(Signs.Fur), _encoder.GetCodeByAnimal(Animals.Mammal), "cat"),
        ];

        _testData = BuildData(_rawTestData);

        // signs/params: [beak, fur, fly, eggs, swim] = [1,1,1,1]

        // classification: [bird, mammal, fish] = [1,1,1]
    }

    public InputData[] BuildData(IList<Animal> list)
    {
        var data = new InputData[list.Count];

        for (int i = 0; i < list.Count; i++)
        {
            data[i] = new InputData(list[i].Signs, list[i].TypeCode);
        }

        return data;
    }

    public InputData[] GetTrainData()
    {
        return _trainData;
    }

    public InputData[] GetTestData()
    {
        return _testData;
    }

    public string DefineAnimalNameByCode(byte[] signsBytes)
    {
        for (int i = 0; i < _trainData.Length; i++)
        {
            if (_rawTrainData[i].Signs == signsBytes)
                return _rawTrainData[i].Name;
        }
        for (int i = 0; i < _testData.Length; i++)
        {
            if (_rawTestData[i].Signs == signsBytes)
                return _rawTestData[i].Name;
        }

        return "<unknown>";
    }

    public double DefineRightAnswerSureness(double[] prediction, byte[] rightAnswer)
    {
        for (int i = 0; i < rightAnswer.Length; i++)
        {
            if (rightAnswer[i] == 1)
            {
                return prediction[i];
            }
        }



        return 0;
    }
}
