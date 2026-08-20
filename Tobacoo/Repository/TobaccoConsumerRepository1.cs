using Tobacoo.Models;

namespace Tobacoo.Repository
{

    //public class TobaccoConsumerRepository1 : ITobaccoConsumerRepository
    //{
    //    private readonly List<TobaccoConsumer> _consumers;

    //    public TobaccoConsumerRepository1()
    //    {
    //        // Static sample data
    //        _consumers = new List<TobaccoConsumer>
    //        {
    //            new TobaccoConsumer { Id = 1, Name = "John Doe", Age = 45, ConsumptionHistory = "Smokes 10 cigarettes/day for 20 years" },
    //            new TobaccoConsumer { Id = 2, Name = "Jane Smith", Age = 38, ConsumptionHistory = "Chews tobacco occasionally for 10 years" },
    //            new TobaccoConsumer { Id = 3, Name = "Alex Brown", Age = 50, ConsumptionHistory = "Smokes cigars on weekends for 30 years" }
    //        };
    //    }

    //    public IEnumerable<TobaccoConsumer> GetAll() => _consumers;

    //    public TobaccoConsumer GetById(int id) => _consumers.FirstOrDefault(c => c.Id == id);

    //    public void Add(TobaccoConsumer consumer)
    //    {
    //        consumer.Id = _consumers.Count + 1;
    //        _consumers.Add(consumer);
    //    }

    //    public string AnalyzeHealth(int id)
    //    {
    //        var consumer = GetById(id);
    //        if (consumer == null) return "Consumer not found.";
    //        // Placeholder for AI-driven analysis logic
    //        return $"Future health analysis for {consumer.Name}: Precautions needed.";
    //    }
    //}
}
