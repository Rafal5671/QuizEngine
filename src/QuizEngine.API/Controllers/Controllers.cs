using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QuizEngine.Application.Attempts;
using QuizEngine.Application.Quizzes;
using QuizEngine.Infrastructure.Pdf;
using System.Security.Claims;

namespace QuizEngine.API.Controllers;

[ApiController]
[Route("api/quizzes")]
public class QuizzesController(IQuizService quizService) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting("public")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        if (pageSize > 50) pageSize = 50;
        var result = await quizService.GetPagedAsync(page, pageSize, search);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [EnableRateLimiting("public")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var quiz = await quizService.GetByIdAsync(id);
        return quiz is null ? NotFound() : Ok(quiz);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateQuizRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var id = await quizService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize]
    public async Task<IActionResult> Publish(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await quizService.PublishAsync(id, userId);
        return NoContent();
    }

    [HttpGet("{id:guid}/edit")]
    [Authorize]
    public async Task<IActionResult> GetForEdit(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var quiz = await quizService.GetByIdForOwnerAsync(id, userId);
        return quiz is null ? NotFound() : Ok(quiz);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateQuizRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        try
        {
            await quizService.UpdateAsync(id, request, userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        try
        {
            await quizService.DeleteAsync(id, userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("{id:guid}/draft")]
    [Authorize]
    public async Task<IActionResult> SaveDraft(Guid id, [FromBody] UpdateQuizRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        try
        {
            await quizService.SaveDraftAsync(id, request, userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

[ApiController]
[Route("api/attempts")]
[Authorize]
public class AttemptsController(IAttemptService attemptService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("start/{quizId:guid}")]
    [EnableRateLimiting("attempts")]
    public async Task<IActionResult> Start(Guid quizId)
    {
        try
        {
            var result = await attemptService.StartAsync(quizId, UserId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{attemptId:guid}/submit")]
    public async Task<IActionResult> Submit(Guid attemptId, [FromBody] SubmitAttemptRequest request)
    {
        try
        {
            var result = await attemptService.SubmitAsync(attemptId, UserId, request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpGet("leaderboard/{quizId:guid}")]
    [AllowAnonymous]
    [EnableRateLimiting("public")]
    public async Task<IActionResult> Leaderboard(
        Guid quizId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await attemptService.GetLeaderboardAsync(quizId, page, pageSize);
        return Ok(result);
    }
}

[ApiController]
[Route("api/certificates")]
[Authorize]
public class CertificatesController(ICertificateService certService) : ControllerBase
{
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id)
    {
        try
        {
            var pdf = await certService.GeneratePdfAsync(id);
            return File(pdf, "application/pdf", $"certificate-{id}.pdf");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
