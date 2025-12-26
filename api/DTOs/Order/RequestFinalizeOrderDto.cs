using Api.model.enums;

namespace Api.DTOs.Order;

public record RequestFinalizeOrderDto(
    PaymentMethodEnum PaymentMethod,
    decimal? Discount
);

