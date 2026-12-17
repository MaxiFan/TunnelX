using AppTunnel.Services;
using Xunit;

namespace AppTunnel.Tests;

public class IpGeoLookupServiceTests
{
    [Theory]
    [InlineData("""{"ip":"8.8.8.8","country_code":"US","country_name":"United States of America","region_name":"California","city_name":"Mountain View","latitude":37.38605,"longitude":-122.08385,"zip_code":"94043","time_zone":"-08:00","asn":"15169","as":"Google LLC","is_proxy":false}""", "US", "United States of America")]
    [InlineData("""{"status":"success","country":"Germany","countryCode":"DE"}""", "DE", "Germany")]
    [InlineData("""{"ip":"1.1.1.1","success":true,"country":"Australia","country_code":"au"}""", "AU", "Australia")]
    public void TryParseGeo_reads_country_from_supported_responses(string body, string code, string country)
    {
        Assert.True(IpGeoLookupService.TryParseGeo(body, out var info));
        Assert.Equal(code, info.CountryCode);
        Assert.Equal(country, info.CountryName);
    }

    [Theory]
    [InlineData("""{"error":{"error_code":10001,"error_message":"Invalid IP address."}}""")]
    [InlineData("""{"error":{"error_code":10000,"error_message":"Insufficient credit."},"country_code":"US","country_name":"United States of America"}""")]
    [InlineData("""{"status":"fail","message":"invalid query"}""")]
    [InlineData("""{"success":false,"message":"Rate limit exceeded"}""")]
    [InlineData("""{"country_code":"US"}""")]
    [InlineData("<html>blocked</html>")]
    [InlineData("")]
    public void TryParseGeo_rejects_errors_and_incomplete_responses(string body)
    {
        Assert.False(IpGeoLookupService.TryParseGeo(body, out _));
    }
}
