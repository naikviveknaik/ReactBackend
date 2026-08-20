using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tobacoo.Services;

public class ModelRetrainingService : BackgroundService
{
    private readonly HealthAnalysisService _healthAnalysisService;
    private readonly string _dataPath;
    private readonly TimeSpan _interval = TimeSpan.FromHours(24); // Retrain every 24 hours

    public ModelRetrainingService(HealthAnalysisService healthAnalysisService)
    {
        _healthAnalysisService = healthAnalysisService;
        _dataPath = Path.Combine(AppContext.BaseDirectory, "tobacco_training_data.csv");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _healthAnalysisService.TrainModelAsync(_dataPath);
            }
            catch (Exception ex)
            {
                // Log the exception (implement logging as needed)
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}
