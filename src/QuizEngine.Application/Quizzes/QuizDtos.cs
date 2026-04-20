using QuizEngine.Domain.Enums;

namespace QuizEngine.Application.Quizzes;

public record CreateQuizRequest(
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    List<CreateQuestionRequest> Questions
);

public record CreateQuestionRequest(
    string Text,
    QuestionType Type,
    int Order,
    int Points,
    List<CreateAnswerRequest> Answers
);

public record CreateAnswerRequest(string Text, bool IsCorrect);

public record QuizSummaryDto(
    Guid Id,
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    int QuestionCount,
    bool IsPublished,
    Guid CreatedByUserId,
    DateTime CreatedAt
);

public record QuizDetailDto(
    Guid Id,
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    Guid CreatedByUserId,
    List<QuestionDto> Questions
);

public record QuestionDto(
    Guid Id,
    string Text,
    QuestionType Type,
    int Order,
    int Points,
    List<AnswerDto> Answers
);

public record AnswerDto(Guid Id, string Text);

public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public record UpdateQuizRequest(
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    bool IsPublished,
    List<CreateQuestionRequest> Questions
);

public record QuizEditDto(
    Guid Id,
    string Title,
    string Description,
    int TimeLimitSeconds,
    int PassingScorePercent,
    bool IsPublished,
    List<QuestionEditDto> Questions
);

public record QuestionEditDto(
    Guid Id,
    string Text,
    QuestionType Type,
    int Order,
    int Points,
    List<AnswerEditDto> Answers
);

public record AnswerEditDto(Guid Id, string Text, bool IsCorrect);