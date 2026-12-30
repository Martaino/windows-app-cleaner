public class AppFilter
{
    // List of eligible removable apps
    private static readonly HashSet<string> removableApps = new(StringComparer.OrdinalIgnoreCase)
    {
        "Microsoft.MicrosoftSolitaireCollection",
        "Clipchamp.Clipchamp",
        "Microsoft.BingWeather",
        "Microsoft.BingNews",
        "Microsoft.Todos",
        "Microsoft.WindowsFeedbackHub",
        "Microsoft.WindowsMaps",
        "Microsoft.MicrosoftOfficeHub",
        "Microsoft.People",
        "Microsoft.Copilot",
        "Microsoft.OutlookForWindows",
        "Microsoft.MicrosoftStickyNotes",
        "Microsoft.GamingApp",
        "Microsoft.PowerAutomateDesktop"
    };

    public static bool IsAllowed(string packageName)
    {
        return removableApps.Contains(packageName);
    }

    public static List<InstalledApp> FilterApps(IEnumerable<InstalledApp> apps)
    {
        return apps.Where(app => IsAllowed(app.PackageName)).ToList();
    }
}