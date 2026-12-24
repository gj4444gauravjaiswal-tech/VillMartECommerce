using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Features.AdminManagement.Interfaces;
using MyApp.Application.Features.AdminManagement.Services;
using MyApp.Application.Features.Auth.Interfaces;
using MyApp.Application.Features.Auth.Services;
using MyApp.Application.Features.Category.Interfaces;
using MyApp.Application.Features.Category.Services;
using MyApp.Application.Features.CategorySection.Interfaces;
using MyApp.Application.Features.CategorySection.Services;
using MyApp.Application.Features.City.Interfaces;
using MyApp.Application.Features.City.Services;
using MyApp.Application.Features.Country.Interfaces;
using MyApp.Application.Features.Country.Services;
using MyApp.Application.Features.Coupon.Interfaces;
using MyApp.Application.Features.Coupon.Services;
using MyApp.Application.Features.Employee.Interfaces;
using MyApp.Application.Features.Employee.Services;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Application.Features.Notification.Services;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Application.Features.Order.Services;
using MyApp.Application.Features.Payment.Interfaces;
using MyApp.Application.Features.Payment.Services;
using MyApp.Application.Features.Product.Interfaces;
using MyApp.Application.Features.Product.Services;
using MyApp.Application.Features.Shopkeeper.Interfaces;
using MyApp.Application.Features.Shopkeeper.Services;
using MyApp.Application.Features.State.Interfaces;
using MyApp.Application.Features.State.Services;
using MyApp.Application.Features.UserAddress.Interfaces;
using MyApp.Application.Features.UserAddress.Services;

namespace MyApp.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationDI(this IServiceCollection services)
        {
            services.AddScoped<ICountryService, CountryService>();
            services.AddScoped<IStateService, StateService>();
            services.AddScoped<ICityService, CityService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICategoryService, CategoryService>();

            // VillageMart E-Commerce Services
            services.AddScoped<ICategorySectionService, CategorySectionService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IShopkeeperService, ShopkeeperService>();
            services.AddScoped<ICouponService, CouponService>();
            services.AddScoped<IUserAddressService, UserAddressService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IAdminService, AdminService>();

            return services;
        }
    }
}
