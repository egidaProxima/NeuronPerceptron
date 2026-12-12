using NeuronPerceptron;


// signs/params: [beak, fur, fly, eggs, swim, skin] = [1,1,1,1,1]

// classification: [bird, mammal, fish] = [1,1,1]


var signsCount = 7;
var classificationsCount = 4;
var hiddenNeuronsInLayerCount = 3;

float studySpeed = 0.1f;
double aReLU = 0.01;

var generator = new Generator(min:-1000, max:1000, divider:100/*,
    weightsCount:weightsCount, neuronsCount:neuronsCount*/);


var network = generator.GetNeuronNetwork(signsCount, classificationsCount, hiddenNeuronsInLayerCount, aReLU, studySpeed);

var ioManager = new IOManager();
var encoder = new Encoder();

List<InputData> trainData = ioManager.GetTrainData().ToList();


int trainCount = 1000;

for (int i = 0; i < trainCount; i++)
{
    for (int j = 0; j < trainData.Count; j++)
    {
        network.Train(inputs: trainData[j].Signs, trainData[j].RightAnswer);
    }
}

trainData.AddRange(ioManager.GetTestData().ToList());

for (int i = 0; i < trainData.Count; i++)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"i: {i}; animal: {ioManager.DefineAnimalNameByCode(trainData[i].Signs)}");


    var predict = network.Predict(trainData[i].Signs);
    var sureness = Math.Round(ioManager.DefineRightAnswerSureness(predict, trainData[i].RightAnswer), 3);

    if (sureness > 0.7) Console.ForegroundColor = ConsoleColor.Green;
    else Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine($"  sureness: {sureness} ({encoder.GetAnimalTypeByCode(trainData[i].RightAnswer)})");


    if (sureness < 0.5)
    {
        Console.WriteLine($"  predict:");
        foreach (var pr in predict)
            Console.WriteLine($"    {Math.Round(pr, 3)}");
    }
}