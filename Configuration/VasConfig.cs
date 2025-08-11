using GTW.API.Model;
using Microsoft.Extensions.Options;
namespace GTW.API.Configuration;

public class VasConfig (IConfiguration configuration) : IConfigureOptions<VasUrl>
{
    private const string SectionName = "VAS";

    public void Configure(VasUrl urls)
    {
        configuration.GetSection(SectionName).Bind(urls);
    }
}