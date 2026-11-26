using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenHarbor.PluginContracts;
using OpenHarbor.Plugins.CargoHold.Options;
using OpenHarbor.Plugins.CargoHold.Services;

namespace OpenHarbor.Plugins.CargoHold;

public class CargoHoldPluginEntry : IPluginEntry
{
    public string Name => "Cargo Hold";

    public string Description => "File manager";

    public string Version => "1.0.0";

    public PluginApplicationDescriptor? Application => new(
        "Cargo Hold",
        "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M3 6h7l2 2h9v11H3z\" fill=\"none\" stroke=\"currentColor\" stroke-linejoin=\"round\" stroke-width=\"2\"/></svg>",
        PluginApplicationLaunchMode.DashboardWindow);

    public PluginDashboardCapability? Dashboard => null;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(FileManagerOptions.SectionName).Get<FileManagerOptions>() ?? new FileManagerOptions();
        services.AddSingleton(options);
        services.AddSingleton<IFileManagerReader, FileManagerReader>();
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapGroup("/api/cargo-hold").RequireAuthorization("Admin");
        api.MapGet("/locations", (IFileManagerReader reader) => Results.Ok(reader.GetLocations()));
        api.MapGet("/locations/{locationId}", (string locationId, string? path, IFileManagerReader reader) =>
        {
            try { return Results.Ok(reader.GetListing(locationId, path)); }
            catch (FileManagerNotFoundException) { return Results.NotFound(new { error = "Location or folder was not found." }); }
            catch (FileNotFoundException) { return Results.NotFound(new { error = "Location or folder was not found." }); }
            catch (DirectoryNotFoundException) { return Results.NotFound(new { error = "Location or folder was not found." }); }
            catch (UnauthorizedAccessException) { return Results.Problem("This folder is not accessible.", statusCode: StatusCodes.Status403Forbidden); }
            catch (IOException) { return Results.Problem("This folder could not be read.", statusCode: StatusCodes.Status500InternalServerError); }
        });
    }
}
