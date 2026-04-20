using QuizEngine.Domain.Enums;

namespace QuizEngine.Domain.Entities;

public class Quiz
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TimeLimitSeconds { get; set; }
    public int PassingScorePercent { get; set; } = 70;
    public bool IsPublished { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Question> Questions { get; set; } = [];
    public List<Attempt> Attempts { get; set; } = [];
}

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuizId { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Order { get; set; }
    public int Points { get; set; } = 1;

    public Quiz Quiz { get; set; } = null!;
    public List<Answer> Answers { get; set; } = [];
}

public class Answer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public Question Question { get; set; } = null!;
}

public class Attempt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuizId { get; set; }
    public Guid UserId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
    public int ScorePercent { get; set; }
    public bool Passed { get; set; }
    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;

    public Quiz Quiz { get; set; } = null!;
    public List<AttemptAnswer> AttemptAnswers { get; set; } = [];
    public Certificate? Certificate { get; set; }
}

public class AttemptAnswer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }
    public Guid? SelectedAnswerId { get; set; }
    public string? OpenAnswer { get; set; }

    public Attempt Attempt { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public Answer? SelectedAnswer { get; set; }
}

public class Certificate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AttemptId { get; set; }
    public string RecipientName { get; set; } = string.Empty;
    public int ScorePercent { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public string CertificateNumber { get; set; } = string.Empty;

    public Attempt Attempt { get; set; } = null!;
}
