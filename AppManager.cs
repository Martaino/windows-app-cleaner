class AppManager
{
    public static (bool Allowed, string Reason) CanRemove(App app)
    {
        // Is this package and allowed app
        if (!AppFilter.IsAllowed(app.PackageName))
        {
            return (false, "Not in allowlist");
        }

        // Is this app Removable
        if (app.NonRemovable)
        {
            return (false, "Windows marks this package as non-removable");
        }

        // Do we have an exact package identifier for this app
        if (string.IsNullOrWhiteSpace(app.PackageFullName))
        {
            return (false, "Missing package identifier");
        }

        return (true, "Eligible");
    }
}