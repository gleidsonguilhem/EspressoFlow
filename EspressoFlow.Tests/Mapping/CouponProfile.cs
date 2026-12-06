using EspressoFlow.CouponAPI.Models;
using EspressoFlow.CouponAPI.Models.Dtos;
using AutoMapper;

namespace EspressoFlow.Tests.Mapping
{

    /*
     * Profile is a base class provided by AutoMapper
     * It allows you to define mapping configurations between source and destination types.
     */

    public class CouponProfile : Profile
    {
        public CouponProfile()
        {
            CreateMap<Coupon, CouponDto>().ReverseMap();
        }   



    }
}
