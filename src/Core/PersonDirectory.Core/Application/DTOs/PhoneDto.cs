using PersonDirectory.Core.Domain.Entities.PhoneNumber.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record PhoneDto(PhoneType Type, string Number);