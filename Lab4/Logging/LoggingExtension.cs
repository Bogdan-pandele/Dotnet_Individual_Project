using Lab4.Features;

namespace Lab4.Logging;

public static class LoggingExtension
{
    public static void LogProductCreationMetrics(this ILogger logger, ProductCreationMetrics productCreationMetrics)
    {
        logger.LogInformation(
            eventId: productCreationMetrics.Success?(int)LogEvents.ProductCreationCompleted : (int)LogEvents.ProductCreationFailed,
            message: "Product creation metrics: Name:{name}, SKU: {SKU}, Category:{Category}" +
                     " ValidationDuration:{ValidationDuration}ms, DatabaseSaveDuration:{DatabaseSaveDuration}ms," +
                     " TotalDuration:{TotalDuration}ms, Success:{Success}, ErrorReason:{ErrorReason}",
            productCreationMetrics.ProductName,
            productCreationMetrics.SKU,
            productCreationMetrics.Category,
            productCreationMetrics.ValidationDuration.TotalMilliseconds,
            productCreationMetrics.DatabaseSaveDuration.TotalMilliseconds,
            productCreationMetrics.TotalDuration.TotalMilliseconds,
            productCreationMetrics.Success,
            productCreationMetrics.ErrorReason != null ? productCreationMetrics.ErrorReason.ToString() : "None"
        );
    }
}