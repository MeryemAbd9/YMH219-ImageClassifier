using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

public class ModelInput
{
    public byte[] Image { get; set; } = Array.Empty<byte>();
    public uint LabelAsKey { get; set; }
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
}

public class ModelOutput
{
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
    public string PredictedLabel { get; set; } = "";
    public float[] Score { get; set; } = Array.Empty<float>();
}

public class ImageRow
{
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
}

public class MLService
{
    private readonly MLContext _ml = new MLContext(seed: 1);
    private PredictionEngine<ModelInput, ModelOutput>? _engine;

    public void Train(string datasetPath, string modelPath, int perClass = 100)
    {
        if (!Directory.Exists(datasetPath))
            throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı.");

        var rows = Directory.GetFiles(datasetPath, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                     || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            .Select(f => new ImageRow { ImagePath = f, Label = Directory.GetParent(f)!.Name })
            .GroupBy(r => r.Label)
            .SelectMany(g => g.Take(perClass))
            .ToList();

        IDataView data = _ml.Data.ShuffleRows(_ml.Data.LoadFromEnumerable(rows));

        var prep = _ml.Transforms.Conversion.MapValueToKey("LabelAsKey", "Label")
            .Append(_ml.Transforms.LoadRawImageBytes("Image", null, "ImagePath"));
        IDataView prepared = prep.Fit(data).Transform(data);

        var split = _ml.Data.TrainTestSplit(prepared, testFraction: 0.2);

        var options = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = "Image",
            LabelColumnName = "LabelAsKey",
            ValidationSet = split.TestSet,
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            Epoch = 10,
            BatchSize = 10,
            MetricsCallback = m => Console.WriteLine(m)
        };

        var pipeline = _ml.MulticlassClassification.Trainers.ImageClassification(options)
            .Append(_ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        var model = pipeline.Fit(split.TrainSet);
        _ml.Model.Save(model, split.TrainSet.Schema, modelPath);
    }

    public void LoadModel(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new FileNotFoundException("Model dosyası bulunamadı. Önce modeli eğitin.");
        var model = _ml.Model.Load(modelPath, out _);
        _engine = _ml.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
    }

    public (string Label, float Confidence) Predict(string imagePath)
    {
        if (_engine == null) throw new InvalidOperationException("Model yüklenmedi.");
        if (!File.Exists(imagePath)) throw new FileNotFoundException("Görüntü bulunamadı.");
        var result = _engine.Predict(new ModelInput { Image = File.ReadAllBytes(imagePath) });
        return (result.PredictedLabel, result.Score.Max());
    }
}