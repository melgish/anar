using System.Diagnostics.CodeAnalysis;

namespace Anar.Services.Notify;

/// <summary>
///     a FIFO queue for in-application alerts
/// </summary>
internal interface INotifyQueue
{
    /// <summary>
    ///     Add an alert to the queue
    /// </summary>
    /// <param name="message"></param>
    void Enqueue(Alert message);

    /// <summary>
    ///     Try to pull an alert from the queue
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    bool TryDequeue([MaybeNullWhen(false)] out Alert? message);
}