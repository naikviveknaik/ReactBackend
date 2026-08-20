using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tobacoo.Models;
using Tobacoo.Repository;


namespace Tobacoo.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TobaccoConsumersController : ControllerBase
    {
        private readonly ITobaccoConsumerRepository _repository;

        public TobaccoConsumersController(ITobaccoConsumerRepository repository)
        {
            _repository = repository;
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetAll() => Ok(_repository.GetAll());

        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var consumer = _repository.GetById(id);
            if (consumer == null) return NotFound();
            return Ok(consumer);
        }

        [HttpPost]
        public IActionResult Add(TobaccoConsumer consumer)
        {
            _repository.Add(consumer);
            return CreatedAtAction(nameof(GetById), new { id = consumer.Id }, consumer);
        }

        [Authorize]
        [HttpGet("{id}/analysis")]
        public ActionResult<HealthAnalysisResult> Analyze(int id)
        {
            var result = _repository.AnalyzeHealth(id);
            if (result == null)
                return NotFound("Consumer not found.");
            return Ok(result);
        }
    }

}
