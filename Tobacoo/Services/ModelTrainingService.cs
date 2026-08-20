namespace Tobacoo.Services
{

    public class ModelTrainingService : BackgroundService
    {
        private readonly HealthAnalysisService _healthAnalysisService;
        private readonly IWebHostEnvironment _env;

        public ModelTrainingService(HealthAnalysisService healthAnalysisService, IWebHostEnvironment env)
        {
            _healthAnalysisService = healthAnalysisService;
            _env = env;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppigToken)
        {
            var dataPath = Path.Combine(_env.ContentRootPath, "tobacco_training_data.csv");
            await _healthAnalysisService.TrainModelAsync(dataPath);
        }
    }
}