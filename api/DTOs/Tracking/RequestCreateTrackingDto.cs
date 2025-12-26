namespace Api.DTOs.Tracking;

public record RequestCreateTrackingDto(
    long OrderId,
    string? Description,
    string? Location
);

