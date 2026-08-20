using Microsoft.ML;
using Microsoft.ML.Data;
using Tobacoo.Models;

namespace Tobacoo.Services
{
    //public class HealthAnalysisService
    //    {
    //        private readonly MLContext _mlContext;
    //        private readonly ITransformer _model;
    //        private readonly PredictionEngine<TobaccoConsumerData, HealthPrediction> _predictionEngine;

    //        public HealthAnalysisService()
    //        {
    //            _mlContext = new MLContext();

    //            // Use regression for demo
    //            var pipeline = _mlContext.Transforms.Concatenate("Features", "Age", "YearsOfConsumption", "DailyAmount")
    //                .Append(_mlContext.Regression.Trainers.FastTree());
    //            // Dummy data for fitting the pipeline
    //            var data = _mlContext.Data.LoadFromEnumerable(new List<TobaccoConsumerData>
    //            {
    //                // Non-smoker
    //                new TobaccoConsumerData { Age = 22, YearsOfConsumption = 0, DailyAmount = 0, RiskScore = 0.0f },
    //                // Occasional, short-term
    //                new TobaccoConsumerData { Age = 28, YearsOfConsumption = 2, DailyAmount = 1, RiskScore = 0.05f },
    //                // Young, moderate
    //                new TobaccoConsumerData { Age = 32, YearsOfConsumption = 5, DailyAmount = 4, RiskScore = 0.15f },
    //                // Middle-aged, moderate
    //                new TobaccoConsumerData { Age = 45, YearsOfConsumption = 15, DailyAmount = 8, RiskScore = 0.5f },
    //                // Older, heavy
    //                new TobaccoConsumerData { Age = 60, YearsOfConsumption = 40, DailyAmount = 20, RiskScore = 1.0f },
    //                // Middle-aged, heavy but fewer years
    //                new TobaccoConsumerData { Age = 50, YearsOfConsumption = 10, DailyAmount = 20, RiskScore = 0.7f },
    //                // Older, light
    //                new TobaccoConsumerData { Age = 65, YearsOfConsumption = 40, DailyAmount = 2, RiskScore = 0.6f },
    //                // Young, heavy but short-term
    //                new TobaccoConsumerData { Age = 25, YearsOfConsumption = 3, DailyAmount = 15, RiskScore = 0.3f },
    //                // Middle-aged, quit long ago
    //                new TobaccoConsumerData { Age = 55, YearsOfConsumption = 10, DailyAmount = 10, RiskScore = 0.4f },
    //                // Add more as needed to cover edge cases and typical patterns
    //            });
    //            _model = pipeline.Fit(data);

    //            _predictionEngine = _mlContext.Model.CreatePredictionEngine<TobaccoConsumerData, HealthPrediction>(_model);
    //        }

    //        public HealthPrediction Predict(TobaccoConsumerData input)
    //        {
    //            return _predictionEngine.Predict(input);
    //        }
    //    }


    //    public class HealthAnalysisService
    //    {
    //        private readonly MLContext _mlContext;
    //        private readonly ITransformer _model;
    //        private readonly PredictionEngine<TobaccoConsumerData, HealthPrediction> _predictionEngine;

    //        public HealthAnalysisService()
    //        {
    //            _mlContext = new MLContext();

    //            var pipeline = _mlContext.Transforms
    //                .Concatenate("Features",
    //                    nameof(TobaccoConsumerData.Age),
    //                    nameof(TobaccoConsumerData.YearsOfConsumption),
    //                    nameof(TobaccoConsumerData.DailyAmount))
    //                .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
    //                .Append(_mlContext.Regression.Trainers.FastTree());

    //            var data = _mlContext.Data.LoadFromEnumerable(new List<TobaccoConsumerData>
    //        {
    //            new TobaccoConsumerData { Age = 22, YearsOfConsumption = 0, DailyAmount = 0, RiskScore = 0.0f },
    //            new TobaccoConsumerData { Age = 28, YearsOfConsumption = 2, DailyAmount = 1, RiskScore = 0.05f },
    //            new TobaccoConsumerData { Age = 32, YearsOfConsumption = 5, DailyAmount = 4, RiskScore = 0.15f },
    //            new TobaccoConsumerData { Age = 45, YearsOfConsumption = 15, DailyAmount = 8, RiskScore = 0.5f },
    //            new TobaccoConsumerData { Age = 60, YearsOfConsumption = 40, DailyAmount = 20, RiskScore = 1.0f },
    //            new TobaccoConsumerData { Age = 50, YearsOfConsumption = 10, DailyAmount = 20, RiskScore = 0.7f },
    //            new TobaccoConsumerData { Age = 65, YearsOfConsumption = 40, DailyAmount = 2, RiskScore = 0.6f },
    //            new TobaccoConsumerData { Age = 25, YearsOfConsumption = 3, DailyAmount = 15, RiskScore = 0.3f },
    //            new TobaccoConsumerData { Age = 55, YearsOfConsumption = 10, DailyAmount = 10, RiskScore = 0.4f },
    //        });

    //            _model = pipeline.Fit(data);

    //            _predictionEngine = _mlContext.Model
    //                .CreatePredictionEngine<TobaccoConsumerData, HealthPrediction>(_model);
    //        }

    //        // ✅ Safe parser (more robust)
    //        private (float years, float dailyAmount) ParseConsumptionHistory(TobaccoConsumer consumer)
    //        {
    //            if (string.IsNullOrWhiteSpace(consumer.ConsumptionHistory))
    //                return (0, 0);

    //            // Example: "20 cigarettes/day for 40 years"
    //            var parts = consumer.ConsumptionHistory.Split(' ');

    //            float daily = 0;
    //            float years = 0;

    //            if (parts.Length >= 5)
    //            {
    //                float.TryParse(parts[0], out daily);
    //                float.TryParse(parts[3], out years);
    //            }

    //            return (years, daily);
    //    }

    //    // ✅ Correct prediction method
    //    public HealthPrediction GetPrediction(TobaccoConsumer consumer)
    //    {
    //        var parsedData = ParseConsumptionHistory(consumer);

    //        var input = new TobaccoConsumerData
    //        {
    //            Age = consumer.Age,
    //            YearsOfConsumption = parsedData.years,
    //            DailyAmount = parsedData.dailyAmount
    //        };

    //        return _predictionEngine.Predict(input);
    //    }

    //    //public HealthPrediction Predict(TobaccoConsumerData input)
    //    //{
    //    //    return _predictionEngine.Predict(input);
    //    //}
    //}

    public class HealthAnalysisService
    {
        private readonly MLContext _mlContext;
        private ITransformer? _model;
        private readonly object _modelLock = new();

        public HealthAnalysisService()
        {
            _mlContext = new MLContext();

            // Load data from CSV

         /*   var dataPath = Path.Combine(AppContext.BaseDirectory, "tobacco_training_data.csv");
            var data = _mlContext.Data.LoadFromTextFile<TobaccoConsumerData>(
                path: dataPath,
                hasHeader: true,
                separatorChar: ',');

            var pipeline = _mlContext.Transforms
                .Concatenate("Features", nameof(TobaccoConsumerData.Age), nameof(TobaccoConsumerData.YearsOfConsumption), nameof(TobaccoConsumerData.DailyAmount))
                .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(_mlContext.Regression.Trainers.FastTree());

            _model = pipeline.Fit(data);  */
        }

        //public HealthPrediction GetPrediction(TobaccoConsumerData input)
        //{
        //    // Create a new prediction engine per call for thread safety
        //    using var predictionEngine = _mlContext.Model.CreatePredictionEngine<TobaccoConsumerData, HealthPrediction>(_model);
        //    return predictionEngine.Predict(input);
        //}

        public HealthPrediction GetPrediction(TobaccoConsumerData input)
        {
            if (_model == null)
                throw new InvalidOperationException("Model is not trained. Call TrainModelAsync first.");

            lock (_modelLock)
            {
                using var predictionEngine = _mlContext.Model.CreatePredictionEngine<TobaccoConsumerData, HealthPrediction>(_model);
                return predictionEngine.Predict(input);
            }
        }

        public async Task TrainModelAsync(string dataPath)
        {
            await Task.Run(() =>
            {
                //var _dataPath = Path.Combine(AppContext.BaseDirectory, "tobacco_training_data.csv");
                // Use the class-level _mlContext, not a new one
                var data = _mlContext.Data.LoadFromTextFile<TobaccoConsumerData>(
                    path: dataPath,
                    hasHeader: true,
                    separatorChar: ',');

                var pipeline = _mlContext.Transforms
                    .Concatenate("Features", nameof(TobaccoConsumerData.Age), nameof(TobaccoConsumerData.YearsOfConsumption), nameof(TobaccoConsumerData.DailyAmount))
                    .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
                    .Append(_mlContext.Regression.Trainers.FastTree());

                // Assign to the class field
                var newModel = pipeline.Fit(data);

                lock (_modelLock)
                {
                    _model = newModel;
                }
            });
        }

        //private (float years, float dailyAmount) ParseConsumptionHistory(TobaccoConsumer consumer)
        //{
        //    if (string.IsNullOrWhiteSpace(consumer.ConsumptionHistory))
        //        return (0, 0);

        //    var parts = consumer.ConsumptionHistory.Split(' ');

        //    float daily = 0;
        //    float years = 0;

        //    if (parts.Length >= 5)
        //    {
        //        float.TryParse(parts[0], out daily);
        //        float.TryParse(parts[3], out years);
        //    }

        //    return (years, daily);
        //}

        //public HealthPrediction GetPrediction(TobaccoConsumer consumer)
        //{
        //    var parsedData = ParseConsumptionHistory(consumer);

        //    var input = new TobaccoConsumerData
        //    {
        //        Age = consumer.Age,
        //        YearsOfConsumption = parsedData.years,
        //        DailyAmount = parsedData.dailyAmount
        //    };

        //    // Create a new PredictionEngine per call (thread-safe)
        //    using var predictionEngine = _mlContext.Model
        //        .CreatePredictionEngine<TobaccoConsumerData, HealthPrediction>(_model);

        //    return predictionEngine.Predict(input);
        //}
    }


}
