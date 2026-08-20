using Microsoft.ML.Data;

namespace Tobacoo.Models
{
    public class TobaccoConsumerData
    {
        [LoadColumn(0)]
        public float Age { get; set; }

        [LoadColumn(1)]
        public float YearsOfConsumption { get; set; }

        [LoadColumn(2)]
        public float DailyAmount { get; set; }

        [LoadColumn(3), ColumnName("Label")]
        public float RiskScore { get; set; }
    }

    public class HealthPrediction
    {
        [ColumnName("Score")]
        public float RiskScore { get; set; }
    }
}
