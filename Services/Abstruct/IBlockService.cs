using SoretechTest.IpBlockerApi.Models;

/// <summary>
/// Manages blocked countries, temporal restrictions, and access logging.
/// </summary>
public interface IBlockService
{
    bool BlockCountry(string code, string name = "");

    bool UnblockCountry(string code);

    PagedResult<BlockedCountry> GetBlockedCountries(int page, int pageSize, string search);

    /// <summary>
    /// Temporarily blocks a country. Automatically expires after durationMinutes.
    /// </summary>
    bool AddTemporalBlock(string code, int durationMinutes);

    void RemoveExpiredBlocks();

    bool IsCountryBlocked(string code);

    void LogAttempt(BlockAttemptLog log);

    PagedResult<BlockAttemptLog> GetLogs(int page, int pageSize);
}