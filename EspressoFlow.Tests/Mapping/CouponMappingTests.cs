using AutoMapper;
using EspressoFlow.CouponAPI.Models;
using EspressoFlow.CouponAPI.Models.Dtos;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Cryptography.X509Certificates;


namespace EspressoFlow.Tests.Mapping
{
    public class CouponMappingTests
    {
        private readonly IMapper _mapper;


        public CouponMappingTests()
        {
            var configuration = new MapperConfiguration(
                cfg => cfg.AddProfile<CouponProfile>(),
                NullLoggerFactory.Instance
                );

            configuration.AssertConfigurationIsValid();

            _mapper = configuration.CreateMapper();
        }

        [Fact]
        public void Should_Map_Coupon_To_CouponDto()
        {
            //Arrange
            var coupon = new Coupon
            {
                CouponId = 1,
                CouponCode = "DISCOUNT10",
                DiscountAmount = 10.0,
                MinAmount = 50
            };

            //Act
            var result = _mapper.Map<CouponDto>(coupon);

            //Assert
            Assert.Equal(coupon.CouponId, result.CouponId);
            Assert.Equal(coupon.CouponCode, result.CouponCode);
            Assert.Equal(coupon.DiscountAmount, result.DiscountAmount);
            Assert.Equal(coupon.MinAmount, result.MinAmount);
        }

        [Fact]
        public void Should_Map_CouponDto_To_Coupon()
        {
            //Arrange
            var couponDto = new CouponDto
            {
                CouponId = 1,
                CouponCode = "DISCOUNT10",
                DiscountAmount = 10.0,
                MinAmount = 50
            };
            //Act
            var result = _mapper.Map<Coupon>(couponDto);
            //Assert
            Assert.Equal(couponDto.CouponId, result.CouponId);
            Assert.Equal(couponDto.CouponCode, result.CouponCode);
            Assert.Equal(couponDto.DiscountAmount, result.DiscountAmount);
            Assert.Equal(couponDto.MinAmount, result.MinAmount);
        }



    }
}
