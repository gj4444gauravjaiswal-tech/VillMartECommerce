using MyApp.Application.Common.Models;

namespace MyApp.Application.Common.Interfaces;

public interface IPushNotificationService
{
    Task SendAsync(string deviceToken,PushNotification notification,CancellationToken cancellationToken = default);
    Task SendToUserAsync(int userId,PushNotification notification,CancellationToken cancellationToken = default);



}