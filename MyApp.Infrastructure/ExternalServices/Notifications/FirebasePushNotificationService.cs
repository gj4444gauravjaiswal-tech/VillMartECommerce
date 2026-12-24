using FirebaseAdmin.Messaging;
using Microsoft.Extensions.Logging;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Auth.Dtos;
using MyApp.Application.Features.Auth.Interfaces;

namespace MyApp.Infrastructure.ExternalServices.Notifications;

public sealed class FirebaseMessagingClientAccessor
{
    public FirebaseMessaging? Messaging { get; }

    public FirebaseMessagingClientAccessor(FirebaseMessaging? messaging)
    {
        Messaging = messaging;
    }
}

public sealed class FirebasePushNotificationService : IPushNotificationService
{
    private const int FirebaseMaximumTokensPerRequest = 500;

    private readonly FirebaseMessaging? _messaging;
    private readonly IAuthRepository _authRepository;
    private readonly ILogger<FirebasePushNotificationService> _logger;

    public FirebasePushNotificationService(
        FirebaseMessagingClientAccessor accessor,
        IAuthRepository authRepository,
        ILogger<FirebasePushNotificationService> logger)
    {
        _messaging = accessor.Messaging;
        _authRepository = authRepository;
        _logger = logger;
    }

    public async Task SendAsync(string deviceToken, PushNotification notification, CancellationToken cancellationToken = default)
    {
        if (_messaging is null)
        {
            _logger.LogInformation("Firebase Messaging is not configured; skipping push to device token.");
            return;
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(deviceToken);
        ArgumentNullException.ThrowIfNull(notification);

        Message message = new()
        {
            Token = deviceToken,
            Notification = new FirebaseAdmin.Messaging.Notification
            {
                Title = notification.Title,
                Body = notification.Body
            },
            Data = CreateData(notification)
        };

        string messageId = await _messaging.SendAsync(message, dryRun: false, cancellationToken);
        _logger.LogInformation("Firebase notification sent. MessageId: {MessageId}", messageId);
    }

    public async Task SendToUserAsync(int userId, PushNotification notification, CancellationToken cancellationToken = default)
    {
        if (_messaging is null)
        {
            _logger.LogInformation("Firebase Messaging is not configured; skipping push for UserId {UserId}.", userId);
            return;
        }

        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId), "User ID must be greater than zero.");

        ArgumentNullException.ThrowIfNull(notification);

        IReadOnlyList<DeviceTokenDto> tokenRecords = await _authRepository.GetDeviceTokensAsync(userId);

        List<string> tokens = tokenRecords
            .Where(token => token.IsActive && !string.IsNullOrWhiteSpace(token.FcmToken))
            .Select(token => token.FcmToken.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (tokens.Count == 0)
        {
            _logger.LogInformation("No active Firebase tokens found for UserId {UserId}.", userId);
            return;
        }

        Dictionary<string, string> data = CreateData(notification);

        foreach (IReadOnlyList<string> tokenBatch in tokens.Chunk(FirebaseMaximumTokensPerRequest))
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<string> batchTokens = tokenBatch.ToList();

            MulticastMessage message = new()
            {
                Tokens = batchTokens,
                Notification = new FirebaseAdmin.Messaging.Notification
                {
                    Title = notification.Title,
                    Body = notification.Body
                },
                Data = data
            };

            BatchResponse response = await _messaging.SendEachForMulticastAsync(message, cancellationToken);

            _logger.LogInformation(
                "Firebase notification result for UserId {UserId}: Success={SuccessCount}, Failure={FailureCount}.",
                userId, response.SuccessCount, response.FailureCount);

            for (int index = 0; index < response.Responses.Count; index++)
            {
                SendResponse sendResponse = response.Responses[index];
                if (sendResponse.IsSuccess) continue;

                string failedToken = batchTokens[index];
                _logger.LogWarning(
                    "Firebase notification failed for UserId {UserId}. Token={Token}, Error={Error}.",
                    userId, failedToken, sendResponse.Exception?.Message);

                if (ShouldDeactivateToken(sendResponse.Exception))
                {
                    try
                    {
                        await _authRepository.DeactivateDeviceTokenAsync(failedToken);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(exception, "Could not deactivate Firebase token.");
                    }
                }
            }
        }
    }

    private static Dictionary<string, string> CreateData(PushNotification notification)
    {
        return notification.Data is null
            ? new Dictionary<string, string>()
            : new Dictionary<string, string>(notification.Data, StringComparer.Ordinal);
    }

    private static bool ShouldDeactivateToken(Exception? exception)
    {
        if (exception is not FirebaseMessagingException firebaseException)
            return false;

        return firebaseException.MessagingErrorCode is MessagingErrorCode.Unregistered or MessagingErrorCode.InvalidArgument;
    }
}
