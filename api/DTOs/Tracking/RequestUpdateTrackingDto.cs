using Api.model.enums;

namespace Api.DTOs.Tracking;

public record RequestUpdateTrackingDto(
    string? Description,
    string? Location,
    TrackingStateEnum? CurrentState
);
