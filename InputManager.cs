

namespace NeuronPerceptron;

public enum Animals
{
    Bird,
    Mammal,
    Fish
}
public enum Signs
{
    Beak,
    Fur,
    Flies,
    Eggs,
    Swims
}


class InputManager
{

    public Dictionary<Animals, byte[]> AnimalToCodeDict = new Dictionary<Animals, byte[]>()
    {
        { Animals.Bird, [1,0,0] },
        { Animals.Mammal, [0,1,0] },
        { Animals.Fish, [0,0,1] },
    };
    public Dictionary<byte[], Animals> CodeToAnimalDict = new();



    public InputManager()
    {
        foreach (var pair in AnimalToCodeDict)
        {
            CodeToAnimalDict.Add(pair.Value, pair.Key);
        }
    }

    public Animals GetAnimalByCode(byte[] bytes)
    {
        return CodeToAnimalDict[bytes];
    }

    public byte[] GetCodeByAnimal(Animals animal)
    {
        return AnimalToCodeDict[animal];
    }

    public byte[] GetCodeBySigns(params Signs[] signs)
    {
        var enumValues = Enum.GetValues<Signs>();
        byte[] bytes = new byte[enumValues.Length];

        for (int i = 0; i < enumValues.Length; i++)
        {        
            if (signs.Contains(enumValues[i]))
            {
                bytes[i] = 1;
            }
        }

        return bytes;
    }
}