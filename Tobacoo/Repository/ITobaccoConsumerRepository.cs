
using Tobacoo.Models;

namespace Tobacoo.Repository
{
    public interface ITobaccoConsumerRepository
    {
        IEnumerable<TobaccoConsumer> GetAll();
        TobaccoConsumer GetById(int id);
        void Add(TobaccoConsumer consumer);
        // Add methods for AI-driven analysis
        //string AnalyzeHealth(int id);
        HealthAnalysisResult? AnalyzeHealth(int id);
    }
}
