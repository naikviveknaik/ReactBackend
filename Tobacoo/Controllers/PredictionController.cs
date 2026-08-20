using Microsoft.AspNetCore.Mvc;
using Tobacoo.Models;
using Tobacoo.Repository;
using Tobacoo.Services;


namespace Tobacoo.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly HealthAnalysisService _service;

        public PredictionController(HealthAnalysisService service)
        {
            _service = service;
        }

        [HttpPost]
        public ActionResult<HealthPrediction> Predict([FromBody] TobaccoConsumerData input)
        {
            var prediction = _service.GetPrediction(input);
            return Ok(prediction);
        }
    }

}
