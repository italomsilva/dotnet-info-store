using Api.model.enums;

namespace Api.DTOs.Order;

public record RequestUpdateOrderDto(
    decimal? Discount,
    PaymentMethodEnum? PaymentMethod,
    OrderStatusEnum? Status
);
