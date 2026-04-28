using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Localization;
using demo.Authorization;

namespace demo.Web.Startup;

/// <summary>
/// This class defines menus for the application.
/// </summary>
public class demoNavigationProvider : NavigationProvider
{
    public override void SetNavigation(INavigationProviderContext context)
    {
        context.Manager.MainMenu

            .AddItem(
                new MenuItemDefinition(
                    "Expenses",
                    new FixedLocalizableString("My Expenses"),
                    url: "Expenses",
                    icon: "fas fa-receipt",
                    requiresAuthentication: true
                )
            )

            .AddItem(
                new MenuItemDefinition(
                    "ExpenseManagement",
                    new FixedLocalizableString("Expense Management"),
                    url: "ExpenseManagement",
                    icon: "fas fa-check-circle",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
                )
            )

            .AddItem(
                new MenuItemDefinition(
                    PageNames.Users,
                    L("Users"),
                    url: "Users",
                    icon: "fas fa-users",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Users)
                )
            )

            .AddItem(
                new MenuItemDefinition(
                    PageNames.Roles,
                    L("Roles"),
                    url: "Roles",
                    icon: "fas fa-theater-masks",
                    permissionDependency: new SimplePermissionDependency(PermissionNames.Pages_Roles)
                )
            );
    }
    

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, demoConsts.LocalizationSourceName);
    }
}