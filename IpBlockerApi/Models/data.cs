namespace SoretechTest.IpBlockerApi.Models
{
    public class BlockedCountry
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class TemporalBlock
    {
        public string CountryCode { get; set; }
        public DateTime ExpirationTime { get; set; }
    }

    public class BlockAttemptLog
    {
        public string IpAddress { get; set; }
        public DateTime Timestamp { get; set; }
        public string CountryCode { get; set; }
        public bool IsBlocked { get; set; }
        public string UserAgent { get; set; }
    }

    // نموذج لدعم الـ Pagination
    public class PagedResult<T>
    {
        public int TotalCount { get; set; }
        public IEnumerable<T> Items { get; set; }
    }
}