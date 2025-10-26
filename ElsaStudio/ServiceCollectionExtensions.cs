using Elsa.Studio.Contracts;
using Elsa.Studio.Localization;
using Elsa.Studio.Models;
using Microsoft.AspNetCore.Components.Routing;
using MudBlazor;

namespace Elsa.Studio.Dashboard.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddResourcesModule(this IServiceCollection services)
    {
        return services
            .AddScoped<IMenuProvider, ResourcesMenu>();
    }
}
public class ResourcesMenu(ILocalizer localizer) : IMenuProvider
{
    public ValueTask<IEnumerable<MenuItem>> GetMenuItemsAsync(CancellationToken cancellationToken = default)
    {
        var menuItems = new List<MenuItem>
        {
            new()
            {
                Icon = Icons.Material.Outlined.Abc,
                Href = "/Resources",
                Text = localizer["Resources"],
                GroupName = MenuItemGroups.General.Name,
                SubMenuItems = Array.Empty<MenuItem>(),
                Match = NavLinkMatch.All
            }
        };

        return new ValueTask<IEnumerable<MenuItem>>(menuItems);
    }
}