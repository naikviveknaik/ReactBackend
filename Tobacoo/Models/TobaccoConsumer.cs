namespace Tobacoo.Models
{
    public class TobaccoConsumer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string ConsumptionHistory { get; set; }
        // Add other relevant fields
    }

    public class HealthAnalysisResult
    {
        public float RiskScore { get; set; }
        public string Assessment { get; set; }
    }
}
