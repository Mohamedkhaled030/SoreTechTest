namespace SoretechTest.Services
{
    using SoretechTest.IpBlockerApi.Models;
    using System.Collections.Concurrent;

    namespace IpBlockerApi.Services
    {


        public class BlockService : IBlockService
        {

            private readonly ConcurrentDictionary<string, BlockedCountry> _blockedCountries = new(StringComparer.OrdinalIgnoreCase);
            private readonly ConcurrentDictionary<string, TemporalBlock> _temporalBlocks = new(StringComparer.OrdinalIgnoreCase);
            private readonly ConcurrentBag<BlockAttemptLog> _logs = new();

            public bool BlockCountry(string code, string name = "")
            {
                var country = new BlockedCountry { Code = code.ToUpper(), Name = name };
                return _blockedCountries.TryAdd(code.ToUpper(), country);
            }

            public bool UnblockCountry(string code)
            {
                _temporalBlocks.TryRemove(code.ToUpper(), out _);
                return _blockedCountries.TryRemove(code.ToUpper(), out _);
            }

            public PagedResult<BlockedCountry> GetBlockedCountries(int page, int pageSize, string search)
            {
                var query = _blockedCountries.Values.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {

                    query = query.Where(c => c.Code.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                             (c.Name != null && c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)));
                }

                var total = query.Count();
                var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                return new PagedResult<BlockedCountry> { TotalCount = total, Items = items };
            }

            public bool AddTemporalBlock(string code, int durationMinutes)
            {
                var expiryTime = DateTime.UtcNow.AddMinutes(durationMinutes);
                var tempBlock = new TemporalBlock { CountryCode = code.ToUpper(), ExpirationTime = expiryTime };

                // حظر الدولة في القائمة الرئيسية أيضاً
                BlockCountry(code.ToUpper(), "Temp Block");
                return _temporalBlocks.TryAdd(code.ToUpper(), tempBlock);
            }

            public void RemoveExpiredBlocks()
            {
                var now = DateTime.UtcNow;
                foreach (var kvp in _temporalBlocks)
                {
                    if (kvp.Value.ExpirationTime <= now)
                    {
                        UnblockCountry(kvp.Key); // إزالة الحظر تماماً
                    }
                }
            }

            public bool IsCountryBlocked(string code)
            {
                return _blockedCountries.ContainsKey(code.ToUpper());
            }

            public void LogAttempt(BlockAttemptLog log)
            {
                _logs.Add(log);
            }

            public PagedResult<BlockAttemptLog> GetLogs(int page, int pageSize)
            {
                var total = _logs.Count;
                var items = _logs.OrderByDescending(l => l.Timestamp).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                return new PagedResult<BlockAttemptLog> { TotalCount = total, Items = items };
            }
        }
    }
}
