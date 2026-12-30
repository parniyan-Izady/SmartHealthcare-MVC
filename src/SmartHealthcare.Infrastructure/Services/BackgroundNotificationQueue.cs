using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.DTOs;

namespace SmartHealthcare.Infrastructure.Services;

public class BackgroundNotificationQueue : INotificationSender
{
    private readonly Channel<NotificationMessage> _channel;
    private readonly ILogger<BackgroundNotificationQueue> _logger;

    public BackgroundNotificationQueue(ILogger<BackgroundNotificationQueue> logger)
    {
        _logger = logger;
        _channel = Channel.CreateBounded<NotificationMessage>(new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });
    }

    public ChannelReader<NotificationMessage> Reader => _channel.Reader;

    public async Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        if (_channel.Writer.TryWrite(message))
        {
            return;
        }

        _logger.LogWarning("Notification queue is full; waiting to enqueue message for {Recipient}.", message.Recipient);
        await _channel.Writer.WriteAsync(message, cancellationToken);
    }
}
