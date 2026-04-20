using Microsoft.EntityFrameworkCore;
using QuizEngine.Application.Quizzes;
using QuizEngine.Domain.Entities;
using QuizEngine.Domain.Enums;
using QuizEngine.Infrastructure.Persistence;

namespace QuizEngine.Application.Attempts;

// --- DTOs ---

public record StartAttemptResponse(Guid AttemptId, DateTime StartedAt, int TimeLimitSeconds);

public record SubmitAttemptRequest(List<SubmitAnswerRequest> Answers);

public record SubmitAnswerRequest(Guid QuestionId, Guid? SelectedAnswerId, List<Guid>? SelectedAnswerIds, string? OpenAnswer);

public record AttemptResultDto(
    Guid AttemptId,
    string QuizTitle,
    int ScorePercent,
    bool Passed,
    int CorrectAnswers,
    int TotalQuestions,
    int EarnedPoints,
    int TotalPoints,
    TimeSpan Duration,
    Guid? CertificateId
);

public record LeaderboardEntryDto(int Rank, string Username, int ScorePercent, DateTime FinishedAt);

// --- Service ---

public interface IAttemptService
{
    Task<StartAttemptResponse> StartAsync(Guid quizId, Guid userId);
    Task<AttemptResultDto> SubmitAsync(Guid attemptId, Guid userId, SubmitAttemptRequest request);
    Task<PagedResult<LeaderboardEntryDto>> GetLeaderboardAsync(Guid quizId, int page, int pageSize);
}

public class AttemptService(QuizEngineDbContext db) : IAttemptService
{
    public async Task<StartAttemptResponse> StartAsync(Guid quizId, Guid userId)
    {
        var quiz = await db.Quizzes.FirstOrDefaultAsync(q => q.Id == quizId && q.IsPublished)
            ?? throw new KeyNotFoundException("Quiz not found");

        var recentAttempt = await db.Attempts
            .Where(a => a.QuizId == quizId && a.UserId == userId
                     && a.StartedAt > DateTime.UtcNow.AddHours(-24)
                     && a.Status == AttemptStatus.Completed)
            .AnyAsync();

        if (recentAttempt)
            throw new InvalidOperationException("You can only attempt this quiz once per 24 hours.");

        var attempt = new Attempt { QuizId = quizId, UserId = userId };
        db.Attempts.Add(attempt);
        await db.SaveChangesAsync();

        return new StartAttemptResponse(attempt.Id, attempt.StartedAt, quiz.TimeLimitSeconds);
    }

    public async Task<AttemptResultDto> SubmitAsync(Guid attemptId, Guid userId, SubmitAttemptRequest request)
    {
        var attempt = await db.Attempts
            .Include(a => a.Quiz).ThenInclude(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(a => a.Id == attemptId && a.UserId == userId && a.Status == AttemptStatus.InProgress)
            ?? throw new KeyNotFoundException("Attempt not found or already completed");

        var elapsed = DateTime.UtcNow - attempt.StartedAt;
        if (elapsed.TotalSeconds > attempt.Quiz.TimeLimitSeconds + 30)
        {
            attempt.Status = AttemptStatus.TimedOut;
            await db.SaveChangesAsync();
            throw new InvalidOperationException("Time limit exceeded.");
        }

        int totalPoints = attempt.Quiz.Questions.Sum(q => q.Points);
        int earnedPoints = 0;

        foreach (var question in attempt.Quiz.Questions)
        {
            var submitted = request.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
            if (submitted is null) continue;

            if (question.Type == QuestionType.MultiChoice)
            {
                var selectedIds = submitted.SelectedAnswerIds ?? [];
                foreach (var answerId in selectedIds)
                {
                    db.AttemptAnswers.Add(new AttemptAnswer
                    {
                        AttemptId = attempt.Id,
                        QuestionId = question.Id,
                        SelectedAnswerId = answerId
                    });
                }
                var correctIds = question.Answers.Where(a => a.IsCorrect).Select(a => a.Id).ToHashSet();
                var selectedSet = selectedIds.ToHashSet();
                if (correctIds.SetEquals(selectedSet))
                    earnedPoints += question.Points;
            }
            else
            {
                db.AttemptAnswers.Add(new AttemptAnswer
                {
                    AttemptId = attempt.Id,
                    QuestionId = question.Id,
                    SelectedAnswerId = submitted.SelectedAnswerId,
                    OpenAnswer = submitted.OpenAnswer
                });

                if (question.Type != QuestionType.OpenEnded && submitted.SelectedAnswerId.HasValue)
                {
                    var correct = question.Answers
                        .FirstOrDefault(a => a.Id == submitted.SelectedAnswerId && a.IsCorrect);
                    if (correct is not null) earnedPoints += question.Points;
                }
            }
        }

        int scorePercent = totalPoints > 0 ? (int)Math.Round(earnedPoints * 100.0 / totalPoints) : 0;
        bool passed = scorePercent >= attempt.Quiz.PassingScorePercent;

        attempt.ScorePercent = scorePercent;
        attempt.Passed = passed;
        attempt.Status = AttemptStatus.Completed;
        attempt.FinishedAt = DateTime.UtcNow;

        Guid? certId = null;
        if (passed)
        {
            var recipientName = await db.Users
                .Where(u => u.Id == userId)
                .Select(u => u.Username)
                .FirstOrDefaultAsync()
                ?? userId.ToString();

            var cert = new Certificate
            {
                AttemptId = attempt.Id,
                RecipientName = recipientName,
                ScorePercent = scorePercent,
                CertificateNumber = $"CERT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}"
            };
            db.Certificates.Add(cert);
            certId = cert.Id;
        }

        await db.SaveChangesAsync();

        int correctCount = attempt.Quiz.Questions.Count(q =>
        {
            var submitted = request.Answers.FirstOrDefault(a => a.QuestionId == q.Id);
            if (submitted is null) return false;

            if (q.Type == QuestionType.MultiChoice)
            {
                var correctIds = q.Answers.Where(a => a.IsCorrect).Select(a => a.Id).ToHashSet();
                var selectedSet = (submitted.SelectedAnswerIds ?? []).ToHashSet();
                return correctIds.SetEquals(selectedSet);
            }

            return q.Answers.Any(a => a.Id == submitted.SelectedAnswerId && a.IsCorrect);
        });

        return new AttemptResultDto(
            attempt.Id, attempt.Quiz.Title, scorePercent, passed,
            correctCount, attempt.Quiz.Questions.Count, earnedPoints, totalPoints,
            attempt.FinishedAt!.Value - attempt.StartedAt, certId);
    }

    public async Task<PagedResult<LeaderboardEntryDto>> GetLeaderboardAsync(Guid quizId, int page, int pageSize)
    {
        var query = db.Attempts
            .Where(a => a.QuizId == quizId && a.Status == AttemptStatus.Completed && a.Passed);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.ScorePercent)
            .ThenBy(a => a.FinishedAt - a.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .GroupJoin(
                db.Users,
                attempt => attempt.UserId,
                user => user.Id,
                (attempt, users) => new { attempt, username = users.Select(u => u.Username).FirstOrDefault() })
            .Select(x => new LeaderboardEntryDto(
                0,
                x.username ?? x.attempt.UserId.ToString(),
                x.attempt.ScorePercent,
                x.attempt.FinishedAt!.Value))
            .ToListAsync();

        var ranked = items
            .Select((item, idx) => item with { Rank = (page - 1) * pageSize + idx + 1 })
            .ToList();

        return new PagedResult<LeaderboardEntryDto>(ranked, total, page, pageSize);
    }
}
