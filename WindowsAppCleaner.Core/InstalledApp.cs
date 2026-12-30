// App Class that takes a name, identifier (package name), and a selected bool.
public class InstalledApp
{
    public string Name { get; init; } = "";
    public string PackageName { get; init; } = "";
    public string PackageFullName { get; init; } = "";

    public bool NonRemovable { get; init; }
    public bool Selected { get; set; }
}