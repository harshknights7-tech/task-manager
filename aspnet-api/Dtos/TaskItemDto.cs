namespace aspnet_api.Dtos;

public record TaskItemDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    DateTime CreatedAtUtc,
    DateTime? DueDateUtc
);
