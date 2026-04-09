namespace SoretechTest.Services
{
    using SoretechTest.IpBlockerApi.Models;
    using System.Collections.Concurrent;

    namespace IpBlockerApi.Services
    {
        /// <summary>
        /// Implementation of the IBlockService using thread-safe, in-memory collections.
        /// This ensures data integrity when multiple concurrent HTTP requests attempt to read/write simultaneously.
        /// </summary>
        public class BlockService : IBlockService
        {
            // Using ConcurrentDictionary ensures O(1) thread-safe lookups. 
            // StringComparer.OrdinalIgnoreCase is used to treat "US" and "us" as the same key automatically.
            private readonly ConcurrentDictionary<string, BlockedCountry> _blockedCountries = new(StringComparer.OrdinalIgnoreCase);
            private readonly ConcurrentDictionary<string, TemporalBlock> _temporalBlocks = new(StringComparer.OrdinalIgnoreCase);

            // ConcurrentBag is highly optimized for scenarios where multiple threads are adding items concurrently.
            private readonly ConcurrentBag<BlockAttemptLog> _logs = new();

            /// <summary>
            /// Adds a country to the permanent block list.
            /// Uses TryAdd to guarantee atomic, thread-safe insertion and prevent duplicate entries.
            /// </summary>
            public bool BlockCountry(string code, string name = "")
            {
                var country = new BlockedCountry { Code = code.ToUpper(), Name = name };
                return _blockedCountries.TryAdd(code.ToUpper(), country);
            }

            /// <summary>
            /// Removes a country from all block lists.
            /// Safely attempts removal from both the temporal and permanent dictionaries without throwing exceptions if the key doesn't exist.
            /// </summary>
            public bool UnblockCountry(string code)
            {
                _temporalBlocks.TryRemove(code.ToUpper(), out _);
                return _blockedCountries.TryRemove(code.ToUpper(), out _);
            }

            /// <summary>
            /// Retrieves a paginated list of blocked countries.
            /// Applies LINQ for efficient in-memory filtering and pagination.
            /// </summary>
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

            /// <summary>
            /// Adds a temporal block by calculating the expiration time.
            /// Simultaneously adds the country to the permanent list to ensure unified blocking logic across the application.
            /// </summary>
            public bool AddTemporalBlock(string code, int durationMinutes)
            {
                var expiryTime = DateTime.UtcNow.AddMinutes(durationMinutes);
                var tempBlock = new TemporalBlock { CountryCode = code.ToUpper(), ExpirationTime = expiryTime };

                // Add to the main block list so the standard check (IsCountryBlocked) catches it.
                BlockCountry(code.ToUpper(), "Temp Block");
                return _temporalBlocks.TryAdd(code.ToUpper(), tempBlock);
            }

            /// <summary>
            /// Background cleanup task logic. Iterates through the temporal blocks and removes expired ones.
            /// UnblockCountry handles the safe removal from both underlying dictionaries.
            /// </summary>
            public void RemoveExpiredBlocks()
            {
                var now = DateTime.UtcNow;
                foreach (var kvp in _temporalBlocks)
                {
                    if (kvp.Value.ExpirationTime <= now)
                    {
                        UnblockCountry(kvp.Key); // Remove the block completely
                    }
                }
            }

            /// <summary>
            /// Performs a highly efficient O(1) lookup to check if a country code exists in the block list.
            /// </summary>
            public bool IsCountryBlocked(string code)
            {
                return _blockedCountries.ContainsKey(code.ToUpper());
            }

            /// <summary>
            /// Thread-safe append operation for logging blocked attempts.
            /// </summary>
            public void LogAttempt(BlockAttemptLog log)
            {
                _logs.Add(log);
            }

            /// <summary>
            /// Retrieves logs sorted by the most recent timestamp descending, applying pagination.
            /// </summary>
            public PagedResult<BlockAttemptLog> GetLogs(int page, int pageSize)
            {
                var total = _logs.Count;
                var items = _logs.OrderByDescending(l => l.Timestamp).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                return new PagedResult<BlockAttemptLog> { TotalCount = total, Items = items };
            }
        }
    }
}