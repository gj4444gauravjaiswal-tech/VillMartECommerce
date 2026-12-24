using Moq;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.AdminManagement.Dtos;
using MyApp.Application.Features.AdminManagement.Interfaces;
using MyApp.Application.Features.AdminManagement.Services;
using MyApp.Application.Features.Category.Dtos;
using MyApp.Application.Features.Category.Interfaces;
using MyApp.Application.Features.Category.Services;
using MyApp.Application.Features.Coupon.Dtos;
using MyApp.Application.Features.Coupon.Interfaces;
using MyApp.Application.Features.Coupon.Services;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Application.Features.Order.Dtos;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Application.Features.Order.Services;
using MyApp.Application.Features.Payment.Dtos;
using MyApp.Application.Features.Payment.Interfaces;
using MyApp.Application.Features.Payment.Services;
using MyApp.Application.Features.Product.Dtos;
using MyApp.Application.Features.Product.Interfaces;
using MyApp.Application.Features.Product.Services;
using MyApp.Application.Features.Shopkeeper.Dtos;
using MyApp.Application.Features.Shopkeeper.Interfaces;
using MyApp.Domain.Entities;
using Xunit;

namespace MyApp.Tests;

public class VillageMartServicesTests
{
    [Fact]
    public async Task CategoryService_ThrowsAppException_WhenNameMissing()
    {
        var service = new CategoryService(Mock.Of<ICategoryRepository>());
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.SaveCategory(new SaveCategoryDto { CategoryName = "   " }, null, CancellationToken.None));

        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task ProductService_ThrowsAppException_WhenShopkeeperMissingProfile()
    {
        var service = new ProductService(Mock.Of<IProductRepository>());
        var dto = new SaveProductDto
        {
            ProductTitle = "Organic Mango",
            ProductName = "Organic Mango",
            ProductCatSec = 1,
            Price = 180,
            StockQuantity = 20
        };

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.SaveAsync(dto, null, null, "Shopkeeper", CancellationToken.None));

        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public async Task CouponService_BroadcastsOfferNotification_WhenNewActiveCouponCreated()
    {
        var couponRepo = new Mock<ICouponRepository>();
        var notifRepo = new Mock<INotificationRepository>();
        var push = new Mock<IPushNotificationService>();

        couponRepo.Setup(r => r.SaveAsync(It.IsAny<CouponEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SpActionResultDto { Success = true, Message = "Coupon created.", Id = 1, PublicId = Guid.NewGuid() });
        notifRepo.Setup(n => n.BroadcastOfferAsync(
                It.IsAny<string>(), It.IsAny<string>(), "web", "offer", "/shop", "SAVE50", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int> { 7, 8 });

        var service = new CouponService(couponRepo.Object, notifRepo.Object, push.Object);

        var res = await service.SaveAsync(new SaveCouponDto
        {
            Code = "save50",
            Title = "Flat ₹50 OFF",
            DiscountType = "Flat",
            DiscountValue = 50,
            MinOrderAmount = 299,
            IsActive = true
        }, null, "Admin", CancellationToken.None);

        Assert.True(res.Success);
        notifRepo.Verify(n => n.BroadcastOfferAsync(
            It.Is<string>(t => t.Contains("SAVE50")), It.IsAny<string>(), "web", "offer", "/shop", "SAVE50", It.IsAny<CancellationToken>()), Times.Once);
        push.Verify(p => p.SendToUserAsync(7, It.IsAny<PushNotification>(), It.IsAny<CancellationToken>()), Times.Once);
        push.Verify(p => p.SendToUserAsync(8, It.IsAny<PushNotification>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task OrderService_CreatesOrderAndNotifiesCustomerAndShopkeeper()
    {
        var orderRepo = new Mock<IOrderRepository>();
        var notifRepo = new Mock<INotificationRepository>();
        var push = new Mock<IPushNotificationService>();
        var shopRepo = new Mock<IShopkeeperRepository>();

        var orderGuid = Guid.NewGuid();
        orderRepo.Setup(r => r.CreateOrderAsync(It.IsAny<OrderEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SpActionResultDto { Success = true, Message = "Order placed.", Id = 101, PublicId = orderGuid, OrderNumber = "VM-20261224-ABC123" });
        orderRepo.Setup(r => r.GetByIdAsync(orderGuid, 101, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OrderResponseDto
            {
                Id = 101,
                PublicId = orderGuid,
                OrderNumber = "VM-20261224-ABC123",
                UserId = 5,
                Subtotal = 120,
                DeliveryFee = 20,
                TotalAmount = 140,
                AdminCommissionTotal = 12,
                ShopkeeperNetTotal = 108
            });
        shopRepo.Setup(s => s.GetAllAsync(It.IsAny<ShopkeeperQueryDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ShopkeeperResponseDto>
            {
                new() { NumericId = 3, UserId = 99, ShopName = "Kisan Mandi Direct" }
            });

        var service = new OrderService(orderRepo.Object, notifRepo.Object, push.Object, shopRepo.Object);

        var res = await service.SaveAsync(new SaveOrderDto
        {
            ShippingName = "Ravi",
            ShippingPhone = "9876543210",
            ShippingAddress = "42 Sector 4",
            ShippingCity = "Lucknow",
            ShippingPincode = "226010",
            Items = new List<OrderItemInputDto>
            {
                new() { ProductId = 1, ShopkeeperId = 3, ProductTitle = "Apples", UnitPrice = 120, Quantity = 1 }
            }
        }, 5, "User", CancellationToken.None);

        Assert.True(res.Success);
        notifRepo.Verify(n => n.InsertAsync(5, It.Is<string>(t => t.Contains("VM-20261224-ABC123")), It.IsAny<string>(), "web", "order", "/orders", "VM-20261224-ABC123", It.IsAny<CancellationToken>()), Times.Once);
        notifRepo.Verify(n => n.InsertAsync(99, It.Is<string>(t => t.Contains("New Order")), It.IsAny<string>(), "web", "order", "/shopkeeper/orders", "VM-20261224-ABC123", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PaymentService_RejectsInvalidRazorpaySignature()
    {
        var paymentRepo = new Mock<IPaymentRepository>();
        var orderRepo = new Mock<IOrderRepository>();
        var razorpay = new Mock<IRazorpayService>();

        razorpay.Setup(r => r.VerifySignature("order_123", "pay_123", "tampered")).Returns(false);

        var service = new PaymentService(paymentRepo.Object, orderRepo.Object, razorpay.Object);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.VerifyRazorpayPaymentAsync(new VerifyRazorpayPaymentDto
            {
                RazorpayOrderId = "order_123",
                RazorpayPaymentId = "pay_123",
                RazorpaySignature = "tampered"
            }, 5, CancellationToken.None));

        Assert.Equal(400, ex.StatusCode);
        paymentRepo.Verify(p => p.FailPaymentAsync(It.Is<PaymentEntity>(e => e.RazorpayOrderId == "order_123"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AdminService_ReturnsCommissionLedgerWithPagination()
    {
        var adminRepo = new Mock<IAdminRepository>();
        adminRepo.Setup(a => a.GetCommissionLedgerAsync(It.IsAny<PaginationRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<AdminCommissionLedgerDto>
            {
                new()
                {
                    OrderItemId = 1,
                    OrderNumber = "VM-1001",
                    ShopName = "Gaushala Dairy Hub",
                    ProductTitle = "A2 Milk",
                    Quantity = 2,
                    LineTotal = 170,
                    CommissionPercent = 10,
                    AdminCommissionAmount = 17,
                    ShopkeeperNetAmount = 153,
                    TotalRecords = 1
                }
            });

        var service = new AdminService(adminRepo.Object);
        var result = await service.GetCommissionLedgerAsync(new PaginationRequestDto { PageNumber = 1, PageSize = 10 }, CancellationToken.None);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data!.Data);
        Assert.Equal(17m, result.Data.Data[0].AdminCommissionAmount);
        Assert.Equal(153m, result.Data.Data[0].ShopkeeperNetAmount);
    }
}
