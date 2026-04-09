using SoretechTest.IpBlockerApi.Models;

/// <summary>
/// Provides functionality to manage permanently and temporarily blocked countries, 
/// as well as logging and verifying blocked access attempts.
/// </summary>
public interface IBlockService
{
    /// <summary>
    /// Adds a country to the permanent block list.
    /// </summary>
    /// <param name="code">The ISO country code (e.g., "US", "EG").</param>
    /// <param name="name">The optional full name of the country.</param>
    /// <returns><c>true</c> if the country was successfully added; <c>false</c> if it was already blocked.</returns>
    bool BlockCountry(string code, string name = "");

    /// <summary>
    /// Removes a country from the block list (both permanent and temporal).
    /// </summary>
    /// <param name="code">The ISO country code to unblock.</param>
    /// <returns><c>true</c> if the country was successfully unblocked; <c>false</c> if it was not found in the list.</returns>
    bool UnblockCountry(string code);

    /// <summary>
    /// Retrieves a paginated and optionally filtered list of blocked countries.
    /// </summary>
    /// <param name="page">The current page number (starting from 1).</param>
    /// <param name="pageSize">The number of records per page.</param>
    /// <param name="search">An optional search term to filter by country code or name.</param>
    /// <returns>A <see cref="PagedResult{BlockedCountry}"/> containing the filtered and paginated countries.</returns>
    PagedResult<BlockedCountry> GetBlockedCountries(int page, int pageSize, string search);

    /// <summary>
    /// Temporarily blocks a country for a specified duration in minutes.
    /// </summary>
    /// <param name="code">The ISO country code to block.</param>
    /// <param name="durationMinutes">The duration of the block in minutes.</param>
    /// <returns><c>true</c> if the temporal block was added; <c>false</c> if the country is already blocked.</returns>
    bool AddTemporalBlock(string code, int durationMinutes);

    /// <summary>
    /// Sweeps the in-memory storage and removes any temporal blocks that have passed their expiration time.
    /// </summary>
    void RemoveExpiredBlocks();

    /// <summary>
    /// Determines whether a specific country is currently blocked (either permanently or temporarily).
    /// </summary>
    /// <param name="code">The ISO country code to check.</param>
    /// <returns><c>true</c> if the country is blocked; otherwise, <c>false</c>.</returns>
    bool IsCountryBlocked(string code);

    /// <summary>
    /// Records an access attempt (typically a failed attempt from a blocked country) into the in-memory logs.
    /// </summary>
    /// <param name="log">The log details containing IP, timestamp, and user agent.</param>
    void LogAttempt(BlockAttemptLog log);

    /// <summary>
    /// Retrieves a paginated list of access attempt logs.
    /// </summary>
    /// <param name="page">The current page number (starting from 1).</param>
    /// <param name="pageSize">The number of records per page.</param>
    /// <returns>A <see cref="PagedResult{BlockAttemptLog}"/> containing the paginated logs.</returns>
    PagedResult<BlockAttemptLog> GetLogs(int page, int pageSize);
}