using AutoMapper;
using Api.DTOs.Customer;
using Api.DTOs.Product;
using Api.DTOs.Order;
using Api.DTOs.OrderItem;
using Api.DTOs.Tracking;
using Api.model;

namespace Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RequestCreateCustomerDto, CustomerModel>();
        CreateMap<RequestUpdateCustomerDto, CustomerModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<RequestCreateProductDto, ProductModel>();
        CreateMap<RequestUpdateProductDto, ProductModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<RequestCreateOrderDto, OrderModel>()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<RequestUpdateOrderDto, OrderModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<RequestCreateOrderItemDto, OrderItemModel>();
        CreateMap<RequestUpdateOrderItemDto, OrderItemModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<RequestCreateTrackingDto, TrackingModel>();
        CreateMap<RequestUpdateTrackingDto, TrackingModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<OrderModel, ResponseFinalizeOrderDto>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<RequestUpdateTrackingDto, TrackingModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<RequestCreateTrackingDto, TrackingModel>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

    }
}
