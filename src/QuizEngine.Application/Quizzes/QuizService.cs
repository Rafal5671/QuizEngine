using Microsoft.EntityFrameworkCore;
using QuizEngine.Domain.Entities;
using QuizEngine.Infrastructure.Persistence;

namespace QuizEngine.Application.Quizzes;

public interface IQuizService
{
    Task<Guid> CreateAsync(CreateQuizRequest request, Guid userId);
    Task<PagedResult<QuizSummaryDto>> GetPagedAsync(int page, int pageSize, string? search = null);
    Task<QuizDetailDto?> GetByIdAsync(Guid id);
    Task PublishAsync(Guid id, Guid userId);
    Task<QuizEditDto?> GetByIdForOwnerAsync(Guid id, Guid userId);
    Task UpdateAsync(Guid id, UpdateQuizRequest request, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);
    Task SaveDraftAsync(Guid id, UpdateQuizRequest request, Guid userId);
}

public class QuizService(QuizEngineDbContext db) : IQuizService
{
    public async Task<Guid> CreateAsync(CreateQuizRequest request, Guid userId)
    {
        var quiz = new Quiz
        {
            Title = request.Title,
            Description = request.Description,
            TimeLimitSeconds = request.TimeLimitSeconds,
            PassingScorePercent = request.PassingScorePercent,
            CreatedByUserId = userId,
            Questions = request.Questions.Select(q => new Question
            {
                Text = q.Text,
                Type = q.Type,
                Order = q.Order,
                Points = q.Points,
                Answers = q.Answers.Select(a => new Answer
                {
                    Text = a.Text,
                    IsCorrect = a.IsCorrect
                }).ToList()
            }).ToList()
        };

        db.Quizzes.Add(quiz);
        await db.SaveChangesAsync();
        return quiz.Id;
    }

    public async Task<PagedResult<QuizSummaryDto>> GetPagedAsync(int page, int pageSize, string? search = null)
    {
        var query = db.Quizzes
            .Where(q => q.IsPublished)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(q => q.Title.Contains(search) || q.Description.Contains(search));

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuizSummaryDto(
                q.Id, q.Title, q.Description,
                q.TimeLimitSeconds, q.PassingScorePercent,
                q.Questions.Count, q.IsPublished, q.CreatedByUserId, q.CreatedAt))
            .ToListAsync();

        return new PagedResult<QuizSummaryDto>(items, total, page, pageSize);
    }

    public async Task<QuizDetailDto?> GetByIdAsync(Guid id)
    {
        var quiz = await db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id && q.IsPublished);

        if (quiz is null) return null;

        return new QuizDetailDto(
            quiz.Id, quiz.Title, quiz.Description,
            quiz.TimeLimitSeconds, quiz.PassingScorePercent,
            quiz.CreatedByUserId,
            quiz.Questions.OrderBy(q => q.Order).Select(q => new QuestionDto(
                q.Id, q.Text, q.Type, q.Order, q.Points,
                q.Answers.Select(a => new AnswerDto(a.Id, a.Text)).ToList()
            )).ToList()
        );
    }

    public async Task PublishAsync(Guid id, Guid userId)
    {
        var quiz = await db.Quizzes.FirstOrDefaultAsync(q => q.Id == id && q.CreatedByUserId == userId)
            ?? throw new KeyNotFoundException("Quiz not found");

        quiz.IsPublished = true;
        await db.SaveChangesAsync();
    }

    public async Task<QuizEditDto?> GetByIdForOwnerAsync(Guid id, Guid userId)
    {
        var quiz = await db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id && q.CreatedByUserId == userId);

        if (quiz is null) return null;

        return new QuizEditDto(
            quiz.Id, quiz.Title, quiz.Description,
            quiz.TimeLimitSeconds, quiz.PassingScorePercent, quiz.IsPublished,
            quiz.Questions.OrderBy(q => q.Order).Select(q => new QuestionEditDto(
                q.Id, q.Text, q.Type, q.Order, q.Points,
                q.Answers.Select(a => new AnswerEditDto(a.Id, a.Text, a.IsCorrect)).ToList()
            )).ToList()
        );
    }

    public async Task UpdateAsync(Guid id, UpdateQuizRequest request, Guid userId)
    {
        var quiz = await db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id && q.CreatedByUserId == userId)
            ?? throw new KeyNotFoundException("Quiz not found");

        quiz.Title = request.Title;
        quiz.Description = request.Description;
        quiz.TimeLimitSeconds = request.TimeLimitSeconds;
        quiz.PassingScorePercent = request.PassingScorePercent;

        db.Questions.RemoveRange(quiz.Questions);
        quiz.Questions = request.Questions.Select(q => new Question
        {
            Text = q.Text,
            Type = q.Type,
            Order = q.Order,
            Points = q.Points,
            Answers = q.Answers.Select(a => new Answer
            {
                Text = a.Text,
                IsCorrect = a.IsCorrect
            }).ToList()
        }).ToList();

        await db.SaveChangesAsync();
    }
    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var quiz = await db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id && q.CreatedByUserId == userId)
            ?? throw new KeyNotFoundException("Quiz not found");

        // Wyczyść referencje w AttemptAnswers
        var answerIds = quiz.Questions.SelectMany(q => q.Answers).Select(a => a.Id).ToList();
        var affectedAttemptAnswers = await db.AttemptAnswers
            .Where(aa => aa.SelectedAnswerId != null && answerIds.Contains(aa.SelectedAnswerId.Value))
            .ToListAsync();

        foreach (var aa in affectedAttemptAnswers)
            aa.SelectedAnswerId = null;

        await db.SaveChangesAsync();

        db.Quizzes.Remove(quiz);
        await db.SaveChangesAsync();
    }

    public async Task SaveDraftAsync(Guid id, UpdateQuizRequest request, Guid userId)
    {
        var quiz = await db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id && q.CreatedByUserId == userId)
            ?? throw new KeyNotFoundException("Quiz not found");

        // Krok 1: Wyczyść referencje w AttemptAnswers
        var answerIds = quiz.Questions.SelectMany(q => q.Answers).Select(a => a.Id).ToList();
        if (answerIds.Count > 0)
        {
            await db.AttemptAnswers
                .Where(aa => aa.SelectedAnswerId != null && answerIds.Contains(aa.SelectedAnswerId.Value))
                .ExecuteUpdateAsync(s => s.SetProperty(aa => aa.SelectedAnswerId, (Guid?)null));
        }

        // Krok 2: Usuń stare pytania i odpowiedzi przez SQL (omija tracker)
        var questionIds = quiz.Questions.Select(q => q.Id).ToList();
        if (questionIds.Count > 0)
        {
            await db.Answers
                .Where(a => questionIds.Contains(a.QuestionId))
                .ExecuteDeleteAsync();

            await db.Questions
                .Where(q => q.QuizId == id)
                .ExecuteDeleteAsync();
        }

        // Krok 3: Odśwież encję quizu (tracker może mieć stare dane)
        db.ChangeTracker.Clear();

        var quizToUpdate = await db.Quizzes.FirstAsync(q => q.Id == id);
        quizToUpdate.Title = request.Title;
        quizToUpdate.Description = request.Description;
        quizToUpdate.TimeLimitSeconds = request.TimeLimitSeconds;
        quizToUpdate.PassingScorePercent = request.PassingScorePercent;
        quizToUpdate.IsPublished = request.IsPublished;

        // Krok 4: Dodaj nowe pytania
        var newQuestions = request.Questions.Select(q => new Question
        {
            Text = q.Text,
            Type = q.Type,
            Order = q.Order,
            Points = q.Points,
            QuizId = id,
            Answers = q.Answers.Select(a => new Answer
            {
                Text = a.Text,
                IsCorrect = a.IsCorrect
            }).ToList()
        }).ToList();

        await db.Questions.AddRangeAsync(newQuestions);
        await db.SaveChangesAsync();
    }
}
