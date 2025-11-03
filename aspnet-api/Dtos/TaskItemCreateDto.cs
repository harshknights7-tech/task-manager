using System.ComponentModel.DataAnnotations;

namespace aspnet_api.Dtos;

public record TaskItemCreateDto(
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    string Title,
    string? Description,
    DateTime? DueDateUtc
);
