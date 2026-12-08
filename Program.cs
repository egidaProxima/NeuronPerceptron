using NeuronPerceptron;


// signs/params: [beak, fur, fly, eggs, swim] = [1,1,1,1]

// classification: [bird, mammal, fish] = [1,1,1]


var weightsCount = 5;
var neuronsCount = 3;

var generator = new Generator(min:-1000, max:1000, divider:100,
    weightsCount:weightsCount, neuronsCount:neuronsCount);


var layer = generator.GetLayer();

var inputManager = new InputManager();



var trainData = new InputData[]
{
    new InputData(inputManager.GetCodeBySigns(), [1,0,0]), // eagle
    new InputData([1, 0, 0, 1, 1], [1,0,0]), // penguin
    new InputData([0, 1, 0, 0, 1], [0,1,0]), // dog
    new InputData([0, 1, 1, 0, 0], [0,1,0]), // bat
    new InputData([0, 0, 0, 0, 1], [0,1,0]), // rhinoceros
    new InputData([1, 0, 0, 1, 0], [1,0,0]), // ostrich
    new InputData([1, 0, 1, 1, 0], [1,0,0]), // sparrow
    new InputData([1, 1, 0, 1, 1], [0,1,0]), // platypus

    new InputData([0, 1, 0, 0, 1], [0,1,0]), // bear
    new InputData([0, 0, 0, 0, 0], [0,1,0]), // elephant
    new InputData([0, 0, 0, 1, 1], [0,0,1]), // shark
    new InputData([0, 0, 1, 1, 1], [0,0,1]), // fly-fish
};


int trainCount = 2000;
float studySpeed = 0.1f;

for (int i = 0; i < trainCount; i++)
{
    for (int j = 0; j < trainData.Length; j++)
    {
        layer.Train(inputs: trainData[j].Signs, trainData[j].RightAnswer, studySpeed);
    }
}

for (int i = 0; i < trainData.Length; i++)
{
    Console.WriteLine($"i: {i}");
    var predict = layer.Predict(trainData[i].Signs);
    for (int j = 0; j < predict.Length; j++)
    {
        Console.WriteLine($"  prediction: {Math.Round(predict[j], 3)}; right answer: {trainData[i].RightAnswer[j]}");
    }
}