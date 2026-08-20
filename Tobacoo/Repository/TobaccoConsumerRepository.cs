using Tobacoo.Models;
using Tobacoo.Services;

namespace Tobacoo.Repository
{
    public class TobaccoConsumerRepository : ITobaccoConsumerRepository
    {
        private readonly List<TobaccoConsumer> _consumers;
        private readonly HealthAnalysisService _healthService;

        public TobaccoConsumerRepository(HealthAnalysisService healthService)
        {
            _healthService = healthService;
            _consumers = new List<TobaccoConsumer>
            {
                new TobaccoConsumer { Id = 1, Name = "John Doe", Age = 60, ConsumptionHistory = "55 cigarettes/day for 18 years" },
                new TobaccoConsumer { Id = 2, Name = "Ram Surat", Age = 80, ConsumptionHistory = "20 cigarettes/day for 25 years" },
                new TobaccoConsumer { Id = 3, Name = "JeevanRam", Age = 37, ConsumptionHistory = "15 cigarettes/day for 20 years" },
                new TobaccoConsumer { Id = 4, Name = "JeevanRam", Age = 40, ConsumptionHistory = "2 cigarettes/day for 20 years" },
                // ... more static data
            };
        }

        public IEnumerable<TobaccoConsumer> GetAll() => _consumers;

        public TobaccoConsumer GetById(int id) => _consumers.FirstOrDefault(c => c.Id == id);

        public void Add(TobaccoConsumer consumer)
        {
            consumer.Id = _consumers.Count + 1;
            _consumers.Add(consumer);
        }

        public HealthAnalysisResult AnalyzeHealth(int id)
        {
            var consumer = GetById(id);
            if (consumer == null) return null;

            int dailyAmount = 0;
            int years = 0;
            var history = consumer.ConsumptionHistory;
            var parts = history.Split(' ');
            int.TryParse(parts[0], out dailyAmount);
            int.TryParse(parts[3], out years);

            var input = new TobaccoConsumerData
            {
                Age = consumer.Age,
                YearsOfConsumption = years,
                DailyAmount = dailyAmount
            };

            var prediction = _healthService.GetPrediction(input);
            string cause = GetHealthIssueCause(prediction.RiskScore, consumer.Age);

            // Log the assessment
            LogAssessment(consumer.Id, consumer.Name, prediction.RiskScore, cause);

            return new HealthAnalysisResult
            {
                RiskScore = prediction.RiskScore,
                Assessment = cause
            };
        }

        private void LogAssessment(int userId, string userName, float riskScore, string assessment)
        {
            var logLine = $"{DateTime.UtcNow:u}, UserId: {userId}, Name: {userName}, Score: {riskScore:F2}, Assessment: \"{assessment}\"";
            System.IO.File.AppendAllText("assessment_log.txt", logLine + Environment.NewLine);
        }


        public string GetHealthIssueCause(float riskScore, int age)
        {
            if (age < 30)
            {
                if (riskScore < 0.2f)
                    return "Young Adult: Minimal risk. Maintain healthy habits to keep risk low.";
                else if (riskScore < 0.5f)
                    return "Young Adult: Early signs of risk. Consider reducing tobacco use to prevent long-term health issues.";
                else if (riskScore < 1.0f)
                    return "Young Adult: High risk. You are at risk for respiratory problems and should seek advice on quitting.";
                else
                    return "Young Adult: Very high risk! Immediate action is needed to avoid severe health consequences.";
            }
            else if (age < 60)
            {
                if (riskScore < 0.3f)
                    return "Adult: Low risk. Continue monitoring your health and tobacco use.";
                else if (riskScore < 0.7f)
                    return "Adult: Moderate risk. You may be developing early tobacco-related health issues.";
                else if (riskScore < 1.2f)
                    return "Adult: High risk. Increased chance of chronic diseases such as bronchitis or heart disease.";
                else
                    return "Adult: Very high risk! Strong likelihood of serious health problems. Consult a healthcare provider.";
            }
            else // Seniors
            {
                if (riskScore < 0.4f)
                    return "Senior: Low risk. Maintain regular checkups to ensure continued health.";
                else if (riskScore < 0.8f)
                    return "Senior: Moderate risk. Watch for symptoms of tobacco-related illnesses.";
                else if (riskScore < 1.5f)
                    return "Senior: High risk. High probability of chronic or severe health issues. Medical evaluation recommended.";
                else
                    return "Senior: Very high risk! Immediate medical attention is strongly advised due to severe health risks.";
            }
        }


    }
}
