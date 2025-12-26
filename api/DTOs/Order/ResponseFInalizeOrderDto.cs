using Api.model.enums;

namespace Api.DTOs.Order;

public record ResponseFinalizeOrderDto(
    PaymentMethodEnum PaymentMethod,
    decimal value,
    OrderStatusEnum Status
);

