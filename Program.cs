using NeuronPerceptron;


// signs/params: [beak, fur, fly, eggs, swim, skin] = [1,1,1,1,1]

// classification: [bird, mammal, fish] = [1,1,1]


var weightsCount = 7;
var neuronsCount = 4;

var generator = new Generator(min:-1000, max:1000, divider:100/*,
    weightsCount:weightsCount, neuronsCount:neuronsCount*/);


//var layer = generator.GetOutputLayer(neuronsCount, weightsCount);

var ioManager = new IOManager();
var encoder = new Encoder();

List<InputData> trainData = ioManager.GetTrainData().ToList();


int trainCount = 1000;
float studySpeed = 0.1f;

for (int i = 0; i < trainCount; i++)
{
    for (int j = 0; j < trainData.Count; j++)
    {
        layer.Train(inputs: trainData[j].Signs, trainData[j].RightAnswer, studySpeed);
    }
}

trainData.AddRange(ioManager.GetTestData().ToList());

for (int i = 0; i < trainData.Count; i++)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"i: {i}; animal: {ioManager.DefineAnimalNameByCode(trainData[i].Signs)}");


    var predict = layer.Predict(trainData[i].Signs);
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