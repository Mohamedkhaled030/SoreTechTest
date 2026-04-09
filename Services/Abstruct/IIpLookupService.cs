namespace SoretechTest.Services.Abstruct
{
    public interface IIpLookupService
    {
        Task<string> GetCountryCodeAsync(string ipAddress);
    }
}
