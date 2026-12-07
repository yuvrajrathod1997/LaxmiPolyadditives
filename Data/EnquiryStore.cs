using System.Collections.Concurrent;
using LaxmiPolyadditives.Models;

namespace LaxmiPolyadditives.Data;

public interface IEnquiryStore
{
    Enquiry Add(Enquiry enquiry);
    IReadOnlyList<Enquiry> GetAll();
}

/// <summary>
/// Keeps enquiries in memory for the lifetime of the app (no database).
/// Swap for an email/SMTP or database implementation before going live.
/// </summary>
public class InMemoryEnquiryStore : IEnquiryStore
{
    private readonly ConcurrentQueue<Enquiry> _items = new();
    private int _nextId;

    public Enquiry Add(Enquiry enquiry)
    {
        enquiry.Id = Interlocked.Increment(ref _nextId);
        enquiry.ReceivedAt = DateTime.UtcNow;
        _items.Enqueue(enquiry);
        return enquiry;
    }

    public IReadOnlyList<Enquiry> GetAll() => _items.OrderByDescending(e => e.ReceivedAt).ToList();
}
