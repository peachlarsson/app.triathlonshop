namespace Peach.TriathlonShop.FunctionApp.Extensions.Options;

public class OpenSkyOptions
{
    public const string SectionName = "OpenSky";

    public string? ClientId { get; init; }
    public string? ClientSecret { get; init; }
}
