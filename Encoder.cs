

namespace NeuronPerceptron;

public enum Animals
{
    None,


    Bird,
    Mammal,
    Fish,
    Reptile
}
public enum Signs
{
    Beak,
    Fur,
    Flies,
    Eggs,
    Swims,
    Skin,
    Teeth
}


class Encoder
{

    public Dictionary<Animals, byte[]> AnimalToCodeDict = new Dictionary<Animals, byte[]>()
    {
        { Animals.Bird, [1,0,0,0] },
        { Animals.Mammal, [0,1,0,0] },
        { Animals.Fish, [0,0,1,0] },
        { Animals.Reptile, [0,0,0,1] },
    };
    public Dictionary<byte[], Animals> CodeToAnimalDict = new(new ByteArrayComparer());



    public Encoder()
    {
        //CodeToAnimalDict = AnimalToCodeDict.ToDictionary(pair => pair.Value, pair => pair.Key, new ByteArrayComparer());
        
        foreach (var pair in AnimalToCodeDict)
        {
            CodeToAnimalDict.Add(pair.Value, pair.Key);
        }
    }

    public Animals GetAnimalTypeByCode(byte[] bytes)
    {
        if (!CodeToAnimalDict.TryGetValue(bytes, out var type))
            return Animals.None;


        return type;
    }

    public byte[] GetCodeByAnimalType(Animals animal)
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

public class ByteArrayComparer : IEqualityComparer<byte[]>
{
    public bool Equals(byte[]? x, byte[]? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;
        return x.SequenceEqual(y);
    }

    public int GetHashCode(byte[] obj)
    {
        var hash = new HashCode();
        foreach (byte b in obj)
            hash.Add(b);
        return hash.ToHashCode();
    }
}