namespace MagicBox.Domain.Enums;

public enum JobStatus
{
    Pending,
    Running,
    Completed,
    CompletedWithErrors,
    Failed
}

public enum RowStatus
{
    Ok,
    Error
}
