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


int trainCount = 1000;

double batchPercentOfTheData = 0.5;

int batchSize = 4; /*Math.Min((int)(trainDataArray.Length * batchPercentOfTheData), trainDataArray.Length);*/


double totalEntropy = 0;


var hiddenWeights = network.HiddenLayer.Weights;
var hiddenOffsets = network.HiddenLayer.Offsets;

var outputWeights = network.OutputLayer.Weights;
var outputOffsets = network.OutputLayer.Offsets;



var hiddenLayerControlPoint = CopyLayer(hiddenWeights, hiddenOffsets);
var outputLayerControlPoint = CopyLayer(outputWeights, outputOffsets);


for (int i = 0; i < trainCount; i++)
{
    Random.Shared.Shuffle(trainDataArray);

    // one train
    for (int b = 0; b < trainDataArray.Length; b += batchSize)
    {
        //one batch
        for (int j = b; j < b + Math.Min(batchSize, trainDataArray.Length); j++)
        {
            network.AccumulateGradients(inputs: trainDataArray[j].Signs, trainDataArray[j].RightAnswer);

            totalEntropy += network.CheckEntropy(inputs: trainDataArray[j].Signs, trainDataArray[j].RightAnswer);
        }

        network.ApplyGradients(studySpeed, batchSize);
    }


    if (i % 10 == 0)
        Console.WriteLine(Math.Round(totalEntropy, 3));

    
    //Console.WriteLine($"\n\n\n --- hidden matrix --- \n\n\n");
    //PrintLayer(hiddenWeights, hiddenOffsets);
    //Console.WriteLine($"\n\n\n --- output matrix --- \n\n\n");
    //PrintLayer(outputWeights, outputOffsets);

    totalEntropy = 0;
}

/*(int m, int n) = (hiddenWeights.GetLength(0), hiddenWeights.GetLength(1));


Console.WriteLine($"\n\n\n --- CONTROL CHANGES (HIDDEN) --- \n\n\n");

for (int neuron = 0; neuron < m; neuron++)
{
    Console.WriteLine($"W:");
    for (int weight = 0; weight < n; weight++)
    {
        var w = hiddenWeights[neuron, weight] - hiddenLayerControlPoint.weights[neuron, weight];
        Console.Write($"  {Math.Round(w, 3)}");
    }
    var o = hiddenOffsets[neuron] - hiddenLayerControlPoint.offsets[neuron];
    Console.WriteLine($"\nO:  {Math.Round(o, 3)}");
}


(m, n) = (outputWeights.GetLength(0), outputWeights.GetLength(1));


Console.WriteLine($"\n\n\n --- CONTROL CHANGES (OUTPUT) --- \n\n\n");
for (int neuron = 0; neuron < m; neuron++)
{
    Console.WriteLine($"W:");
    for (int weight = 0; weight < n; weight++)
    {
        var w = outputWeights[neuron, weight] - outputLayerControlPoint.weights[neuron, weight];
        Console.Write($"  {Math.Round(w, 3)}");
    }
    var o = outputOffsets[neuron] - outputLayerControlPoint.offsets[neuron];
    Console.WriteLine($"\nO:  {Math.Round(o, 3)}");
}*/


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

void PrintLayer(double[,] weights, double[] offsets)
{
    for (int m = 0; m < weights.GetLength(0); m++)
    {
        Console.WriteLine("W:");
        for (int n = 0; n < weights.GetLength(1); n++)
        {
            Console.Write($" {Math.Round(weights[m, n], 2)}");
        }
        Console.WriteLine($"\nO: {Math.Round(offsets[m], 2)}");
    }
}

(double[,] weights, double[] offsets) CopyLayer(double[,] weights, double[] offsets)
{
    (int m, int n) = (weights.GetLength(0), weights.GetLength(1));

    var newWeights = new double[m, n];
    var newOffsets = new double[m];

    for (int neuron = 0; neuron < m; neuron++)
    {
        for (int weight = 0; weight < n; weight++)
        {
            newWeights[neuron, weight] = weights[neuron, weight];
        }
        newOffsets[neuron] = offsets[neuron];
    }

    return (newWeights, newOffsets);
}
