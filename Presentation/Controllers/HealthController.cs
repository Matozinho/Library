using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Library.Presentation.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "Healthy" });

    [HttpGet]
    [Route("another")]
    public IActionResult Get1() => Ok(new { status = "Another Healthy" });

    [HttpGet("{id}")]
    public IActionResult GetId(int id) => Ok(new { status = $"Healthy1 with id: {id}" });

    [HttpPost]
    public IActionResult Post() => Ok(new { status = "Post Healthy" });

    [HttpPost("echo")]
    public IActionResult PostWithData([FromBody] HealthPayload payload) =>
        Ok(new { status = "Post Healthy", received = payload });

    [HttpPost("validate")]
    public IActionResult PostWithManualValidation([FromBody] HealthPayload payload)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(payload.Name))
            errors.Add("Name é obrigatório.");

        if (payload.Value <= 0)
            errors.Add("Value deve ser maior que zero.");

        if (errors.Count > 0)
            return BadRequest(new { errors });

        return Ok(new { status = "Valid", received = payload });
    }

    [HttpPost("validate-record")]
    public IActionResult PostWithRecordValidation([FromBody] ValidatedHealthPayload payload) =>
        Ok(new { status = "Valid", received = payload });

    [HttpPut]
    public IActionResult Put() => Ok(new { status = "Put Healthy" });

    [HttpDelete]
    public IActionResult Delete() => Ok(new { status = "Delete Healthy" });

    [HttpGet("swagger-demo")]
    [Tags("Health Demo")]
    [EndpointSummary("Demonstra customizações no Swagger")]
    [EndpointDescription("Exibe summary, descrição, tag separada, query param e schemas de resposta 200/400.")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(HealthSwaggerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult SwaggerDemo([FromQuery] bool fail = false)
    {
        if (fail)
            return BadRequest(new ProblemDetails { Title = "Erro simulado", Status = StatusCodes.Status400BadRequest });

        return Ok(new HealthSwaggerResponse("Healthy", DateTime.UtcNow));
    }

    [HttpGet("async-demo/{id:int}")]
    public async Task<IActionResult> GetAsyncDemo(
        int id,
        [FromHeader(Name = "X-Request-Id")] string? requestId,
        CancellationToken cancellationToken)
    {
        await Task.Delay(10, cancellationToken);
        return id <= 0 ? NotFound() : Ok(new { id, requestId, status = "Healthy" });
    }

    [HttpPost("async-demo")]
    public async Task<IActionResult> CreateAsyncDemo(
        [FromBody] HealthPayload payload,
        CancellationToken cancellationToken)
    {
        await Task.Delay(10, cancellationToken);
        return CreatedAtAction(nameof(GetAsyncDemo), new { id = 1 }, payload);
    }
}

public record HealthPayload(string Name, int Value);

public record ValidatedHealthPayload(
    [Required(ErrorMessage = "Mandatory")]
    string Name,
    [Range(0, int.MaxValue, ErrorMessage = "Must be positive")]
    int Value
);

public record HealthSwaggerResponse(string Status, DateTime CheckedAt);
