using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.AdminManagement.Interfaces;
using MyApp.Application.Features.Auth.Interfaces;
using MyApp.Application.Features.Category.Interfaces;
using MyApp.Application.Features.CategorySection.Interfaces;
using MyApp.Application.Features.City.Interfaces;
using MyApp.Application.Features.Country.Interfaces;
using MyApp.Application.Features.Coupon.Interfaces;
using MyApp.Application.Features.Employee.Interfaces;
using MyApp.Application.Features.Notification.Interfaces;
using MyApp.Application.Features.Order.Interfaces;
using MyApp.Application.Features.Payment.Interfaces;
using MyApp.Application.Features.Product.Interfaces;
using MyApp.Application.Features.Shopkeeper.Interfaces;
using MyApp.Application.Features.State.Interfaces;
using MyApp.Application.Features.UserAddress.Interfaces;
using MyApp.Infrastructure.ExternalServices.Common;
using MyApp.Infrastructure.ExternalServices.Email;
using MyApp.Infrastructure.ExternalServices.Notifications;
using MyApp.Infrastructure.ExternalServices.Payments;
using MyApp.Infrastructure.ExternalServices.Storage;
using MyApp.Infrastructure.Persistence;
using MyApp.Infrastructure.Repositories;
using MyApp.Infrastructure.Security;

namespace MyApp.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(config.GetConnectionString("ConStr")));
            services.AddScoped<DbExecuter>();
            services.AddScoped<DapperDBConFactory>();

            // Master & Auth Repositories
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<IStateRepository, StateRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();

            // VillageMart E-Commerce Repositories
            services.AddScoped<ICategorySectionRepository, CategorySectionRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IShopkeeperRepository, ShopkeeperRepository>();
            services.AddScoped<ICouponRepository, CouponRepository>();
            services.AddScoped<IUserAddressRepository, UserAddressRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IAdminRepository, AdminRepository>();

            // Security
            services.Configure<JwtSettings>(config.GetSection(JwtSettings.SectionName));
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITokenService, TokenService>();

            // External Services (Email, Storage, Razorpay, Firebase)
            services.Configure<FrontendSettings>(config.GetSection(FrontendSettings.SectionName));
            services.Configure<EmailSettings>(config.GetSection(EmailSettings.SectionName));
            services.AddScoped<IEmailService, EmailService>();
            services.Configure<FileStorageSettings>(config.GetSection("FileStorage"));
            services.AddScoped<IFileStorageService, FileStorageService>();

            services.Configure<RazorpaySettings>(config.GetSection(RazorpaySettings.SectionName));
            services.AddScoped<IRazorpayService, RazorpayService>();

            services.Configure<FirebaseSettings>(config.GetSection(FirebaseSettings.SectionName));

            services.AddSingleton(sp =>
            {
                FirebaseSettings settings = sp.GetRequiredService<IOptions<FirebaseSettings>>().Value;
                IHostEnvironment environment = sp.GetRequiredService<IHostEnvironment>();
                ILogger<FirebasePushNotificationService> logger = sp.GetRequiredService<ILogger<FirebasePushNotificationService>>();

                if (string.IsNullOrWhiteSpace(settings.ProjectId) || string.IsNullOrWhiteSpace(settings.CredentialsPath))
                {
                    logger.LogWarning("Firebase settings are incomplete. Push notifications will run in DB-only mode.");
                    return new FirebaseMessagingClientAccessor(null);
                }

                string credentialsPath = settings.CredentialsPath.Trim();
                if (!Path.IsPathRooted(credentialsPath))
                {
                    credentialsPath = Path.Combine(environment.ContentRootPath, credentialsPath);
                }
                credentialsPath = Path.GetFullPath(credentialsPath);

                if (!File.Exists(credentialsPath))
                {
                    logger.LogWarning("Firebase service-account file not found at {Path}. Push notifications will run in DB-only mode.", credentialsPath);
                    return new FirebaseMessagingClientAccessor(null);
                }

                FirebaseApp firebaseApp = FirebaseApp.DefaultInstance ?? FirebaseApp.Create(
                    new AppOptions
                    {
                        ProjectId = settings.ProjectId,
                        Credential = GoogleCredential.FromFile(credentialsPath)
                    });

                return new FirebaseMessagingClientAccessor(FirebaseMessaging.GetMessaging(firebaseApp));
            });

            services.AddScoped<IPushNotificationService, FirebasePushNotificationService>();
            return services;
        }
    }
}
