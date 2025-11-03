using System.ComponentModel.DataAnnotations;

namespace aspnet_api.Dtos;

public record TaskItemUpdateDto(
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    string Title,
    string? Description,
    bool IsCompleted,
    DateTime? DueDateUtc
);
