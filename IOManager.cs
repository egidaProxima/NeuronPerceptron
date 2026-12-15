

namespace NeuronPerceptron;

public class Animal
{
    public double[] Signs { get; set; }
    public Animals Type { get; set; }
    public string Name { get; set; }

    public Animal(double[] signs, Animals type, string name)
    {
        Signs = signs;
        Type = type;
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
            // A
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin, Signs.Teeth), Animals.Mammal, "dolphin"),
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin), Animals.Mammal, "whale"),
            //new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin, Signs.Teeth), Animals.Mammal, "hypo"),


            // B
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin, Signs.Eggs), Animals.Fish, "catfish"),
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin, Signs.Eggs), Animals.Fish, "frog"),

            // C
            new (_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Fur, Signs.Swims), Animals.Mammal, "platypus"),
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Eggs, Signs.Fur), Animals.Mammal, "echidna"),

            // D
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Beak, Signs.Eggs), Animals.Bird, "penguin"),
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Eggs), Animals.Bird, "ostrich"),


            /*new (_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Flies), Animals.Bird, "eagle"),
            new (_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Swims), Animals.Bird, "penguin"),
            new(_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs), Animals.Bird, "ostrich"),

                  
            new(_encoder.GetCodeBySigns(Signs.Swims, Signs.Eggs, Signs.Skin, Signs.Teeth, Signs.Scales, Signs.Gills), Animals.Fish, "shark"),
            new(_encoder.GetCodeBySigns(Signs.Swims, Signs.Flies, Signs.Eggs, Signs.Scales, Signs.Gills), Animals.Fish, "fly-fish"),


            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin, Signs.Teeth), Animals.Mammal, "dolphin"),
            new (_encoder.GetCodeBySigns(Signs.Fur, Signs.Flies, Signs.Skin, Signs.Teeth), Animals.Mammal, "bat"),
            new (_encoder.GetCodeBySigns(Signs.Fur, Signs.Swims, Signs.Teeth), Animals.Mammal, "dog"),
                        new (_encoder.GetCodeBySigns(Signs.Beak, Signs.Eggs, Signs.Fur, Signs.Swims), Animals.Mammal, "platypus"),
            new (_encoder.GetCodeBySigns(Signs.Fur, Signs.Teeth), Animals.Mammal, "cat"),


            new(_encoder.GetCodeBySigns(Signs.Eggs, Signs.Teeth, Signs.Swims, Signs.Scales), Animals.Reptile, "crocodile"),
            new(_encoder.GetCodeBySigns(Signs.Eggs, Signs.Swims, Signs.Skin, Signs.Scales), Animals.Reptile, "snake-boa"),
            new(_encoder.GetCodeBySigns(Signs.Eggs, Signs.Swims, Signs.Skin, Signs.Scales, Signs.Teeth), Animals.Reptile, "snake-viper"),
            //new (_encoder.GetCodeBySigns(Signs.Skin, Signs.Teeth, Signs.Beak, Signs.Eggs, Signs.Flies), Animals.Reptile, "ptyro"),
            */
        ];

        _trainData = BuildData(_rawTrainData);


        _rawTestData =
        [

            /*new (_encoder.GetCodeBySigns(Signs.Skin, Signs.Teeth), Animals.Mammal, "cat-bald"),
            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin), Animals.Mammal, "hypo"),

            new (_encoder.GetCodeBySigns(Signs.Swims, Signs.Skin), Animals.Mammal, "whale"),*/
            //new (_encoder.GetCodeBySigns(Signs.Skin, Signs.Teeth, Signs.Fur), Animals.Mammal, "lion"),
        ];

        _testData = BuildData(_rawTestData);
    }

    public InputData[] BuildData(IList<Animal> list)
    {
        var data = new InputData[list.Count];

        for (int i = 0; i < list.Count; i++)
        {
            data[i] = new InputData(list[i].Signs, _encoder.GetCodeByAnimalType(list[i].Type));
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

    public string DefineAnimalNameByCode(double[] signsBytes)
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

    public double DefineRightAnswerSureness(double[] prediction, double[] rightAnswer)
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
