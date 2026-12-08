using NeuronPerceptron;


// params: beak; fur; fly; eggs; swim


var generator = new WeightsGenerator(-100, 100, 100);


var neuronParams = new NeuronParams {
    Weights = new double[5] { generator.Get(), generator.Get(), generator.Get(), generator.Get(), generator.Get() },
    Offset = generator.Get() };


var neuron = new Neuron(neuronParams:neuronParams);

var trainData = new InputData[]
{
    new InputData([1, 0, 1, 1, 0], 1), // eagle
    new InputData([1, 0, 0, 1, 1], 1), // penguin
    new InputData([0, 1, 0, 0, 1], 0), // dog
    new InputData([0, 1, 1, 0, 0], 0), // bat
    new InputData([0, 0, 0, 1, 1], 0), // crocodile
    new InputData([0, 0, 0, 0, 1], 0), // rhinoceros
    new InputData([1, 0, 0, 1, 0], 1), // ostrich
    new InputData([1, 0, 1, 1, 0], 1), // sparrow
    new InputData([1, 1, 0, 1, 1], 0), // platypus
};



int trainCount = 1000;
float studySpeed = 0.1f;

for (int i = 0; i < trainCount; i++)
{
    for (int j = 0; j < trainData.Length; j++)
    {
        neuron.Train(trainData[j].Signs, trainData[j].RightAnswer, studySpeed);
        //Console.WriteLine(neuron.ToString());
    }
}


for (int i = 0; i < trainData.Length; i++)
{
    Console.WriteLine($"i: {i}; prediction: {Math.Round(neuron.Predict(trainData[i].Signs), 3)}; right answer: {trainData[i].RightAnswer}");
}

/*
var testData = new InputData[]
{
    new InputData([1, 0, 0, 1], 1), // ostrich
    new InputData([1, 0, 1, 1], 1), // sparrow
    new InputData([1, 1, 0, 1], 0), // platypus
    new InputData([0, 0, 0, 0], 0), // rhinoceros
};

for (int i = 0; i < testData.Length; i++)
{
    Console.WriteLine($"i: {i}; prediction: {neuron.Predict(testData[i].Signs)}, right answer: {testData[i].RightAnswer}");
}*/
