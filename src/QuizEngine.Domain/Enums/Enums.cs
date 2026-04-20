namespace QuizEngine.Domain.Enums;

public enum QuestionType
{
    SingleChoice,
    MultiChoice,
    TrueFalse,
    OpenEnded
}

public enum AttemptStatus
{
    InProgress,
    Completed,
    Abandoned,
    TimedOut
}
