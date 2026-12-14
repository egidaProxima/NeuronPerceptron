using NeuronPerceptron;
using System;


var signsCount = 7;
var classificationsCount = 4;
var hiddenNeuronsInLayerCount = 10;




float studySpeed = 0.1f;
double aReLU = 0.01;

var generator = new Generator(min:-50, max:50, divider:100);
var ioManager = new IOManager();
var encoder = new Encoder();


var network = generator.GetNeuronNetwork(signsCount, classificationsCount, hiddenNeuronsInLayerCount, aReLU, studySpeed);


// XOR test
/*var network = generator.GetNeuronNetwork(2, 2, 4, aReLU, studySpeed);


int trainCount = 10000;

// the same; different : [1;1]

List<InputData> trainData = new List<InputData>()
{
    new InputData([0,0], [0,1]),
    new InputData([0,1], [1,0]),
    new InputData([1,0], [1,0]),
    new InputData([1,1], [0,1]),
};

for (int i = 0; i < trainCount; i++)
{
    for(int j = 0; j < trainData.Count; j++)
        network.Train(inputs: trainData[j].Signs, trainData[j].RightAnswer);
}

for (int i = 0; i < 4; i++)
{
    Console.ForegroundColor = ConsoleColor.White;
    var predict = network.Predict(inputs: trainData[i].Signs);

    Console.WriteLine($"input: {trainData[i].Signs[0]}, {trainData[i].Signs[1]}");

    if (trainData[i].RightAnswer[0] - predict[0] <= 0.1)
        Console.ForegroundColor = ConsoleColor.Green;
    else
        Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine($"  prediction: {Math.Round(predict[0], 2)}, {Math.Round(predict[1], 2)}");

    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"  right: {trainData[i].RightAnswer[0]}, {trainData[i].RightAnswer[1]}");
}*/



List<InputData> trainData = ioManager.GetTrainData().ToList();


int trainCount = 1000;

double totalEntropy = 0;

for (int i = 0; i < trainCount; i++)
{
    //Console.ForegroundColor = ConsoleColor.DarkCyan;
    //Console.WriteLine($"###  TRAIN: {i}");

    //var trainBatch = trainData.Shulffle();

    for (int j = 0; j < trainData.Count; j++)
    {
        network.Train(inputs: trainData[j].Signs, trainData[j].RightAnswer, out var entropy);

        totalEntropy += entropy;

        //if(i % 10 == 0)
            //Console.WriteLine(network.ToString());

        //PrintMessage(j);
    }

    if(i % 10 == 0)
        Console.WriteLine(Math.Round(totalEntropy, 3));

    totalEntropy = 0;
}

trainData.AddRange(ioManager.GetTestData().ToList());


for (int i = 0; i < trainData.Count; i++)
{
    PrintMessage(i);
}

void PrintMessage(int i)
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
