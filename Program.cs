using NeuronPerceptron;
using System;


var signsCount = 7;
var classificationsCount = 4;
var hiddenNeuronsInLayerCount = 8;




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



List<InputData> trainDataList = ioManager.GetTrainData().ToList();

InputData[] trainDataArray = trainDataList.ToArray();


int trainCount = 100;

double batchPercentOfTheData = 0.25;

int batchSize = Math.Min((int)(trainDataArray.Length * batchPercentOfTheData), trainDataArray.Length);


double totalEntropy = 0;

// 15, 15.1, 15.2, 17, 19, итоговый тест по теории проектирования 

for (int i = 0; i < trainCount; i++)
{
    //Random.Shared.Shuffle(trainDataArray);


    // one train
    for (int b = 0; b < trainDataArray.Length; b += batchSize)
    {


        //one batch
        for (int j = b; j < b + Math.Min(batchSize, trainDataArray.Length); j++)
        {
            network.Train(inputs: trainDataArray[j].Signs, trainDataArray[j].RightAnswer, out var entropy);

            totalEntropy += entropy;
        }
    }


    if(i % 10 == 0)
        Console.WriteLine(Math.Round(totalEntropy, 3));

    /*
    Console.WriteLine($"hidden weights matrix");
    var hiddenNeurons = network.HiddenLayer.Weights;
    for (int m = 0; m < hiddenNeurons.GetLength(0); m++)
    {
        for (int n = 0; n < hiddenNeurons.GetLength(1); n++)
        {
            Console.Write($" {Math.Round(hiddenNeurons[m,n],2)}");
        }
        Console.WriteLine();
    }*/

   totalEntropy = 0;
}





trainDataList.AddRange(ioManager.GetTestData().ToList());


for (int i = 0; i < trainDataList.Count; i++)
{
    PrintMessage(i);
}

void PrintMessage(int i)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"i: {i}; animal: {ioManager.DefineAnimalNameByCode(trainDataList[i].Signs)}");


    var predict = network.Predict(trainDataList[i].Signs);
    var sureness = Math.Round(ioManager.DefineRightAnswerSureness(predict, trainDataList[i].RightAnswer), 3);

    if (sureness > 0.7) Console.ForegroundColor = ConsoleColor.Green;
    else Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine($"  sureness: {sureness} ({encoder.GetAnimalTypeByCode(trainDataList[i].RightAnswer)})");


    if (sureness < 0.5)
    {
        Console.WriteLine($"  predict:");
        foreach (var pr in predict)
            Console.WriteLine($"    {Math.Round(pr, 3)}");
    }
}
