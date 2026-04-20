namespace QuizEngine.Web.Models;

// Auth
public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Username, Guid UserId);

public record CreateQuizRequest(
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    List<CreateQuestionRequest> Questions);

public record CreateQuestionRequest(
    string Text,
    QuestionType Type,
    int Order,
    int Points,
    List<CreateAnswerRequest> Answers);

public record CreateAnswerRequest(string Text, bool IsCorrect);

public record QuizSummary(
    Guid Id,
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    int QuestionCount,
    bool IsPublished,
    Guid CreatedByUserId,
    DateTime CreatedAt);

public record QuizDetail(
    Guid Id,
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    Guid CreatedByUserId,
    List<QuestionDto> Questions);

public record QuestionDto(
    Guid Id,
    string Text,
    QuestionType Type,
    int Order,
    int Points,
    List<AnswerDto> Answers);

public record AnswerDto(Guid Id, string Text);

public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);

// Attempts
public record StartAttemptResponse(Guid AttemptId, DateTime StartedAt, int TimeLimitSeconds);
public record SubmitAttemptRequest(List<SubmitAnswerRequest> Answers);
public record SubmitAnswerRequest(Guid QuestionId, Guid? SelectedAnswerId, List<Guid>? SelectedAnswerIds, string? OpenAnswer);
public record AttemptResult(
    Guid AttemptId,
    string QuizTitle,
    int ScorePercent,
    bool Passed,
    int CorrectAnswers,
    int TotalQuestions,
    int EarnedPoints,
    int TotalPoints,
    TimeSpan Duration,
    Guid? CertificateId);

public record LeaderboardEntry(int Rank, string Username, int ScorePercent, DateTime FinishedAt);

public enum QuestionType
{
    SingleChoice,
    MultiChoice,
    TrueFalse,
    OpenEnded
}
public record QuizEditDto(
    Guid Id, string Title, string Description,
    int TimeLimitSeconds, int PassingScorePercent, bool IsPublished,
    List<QuestionEditDto> Questions
);

public record QuestionEditDto(
    Guid Id, string Text, QuestionType Type, int Order, int Points,
    List<AnswerEditDto> Answers
);

public record AnswerEditDto(Guid Id, string Text, bool IsCorrect);

public record UpdateQuizRequest(
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    bool IsPublished,
    List<CreateQuestionRequest> Questions
);