// App Class that takes a name, identifier (package name), and a selected bool.
class App
{
    public string Name { get; init; } = "";
    public string PackageName { get; init; } = "";
    public string PackageFullName { get; init; } = "";

    public bool NonRemovable { get; init; }
    public bool Selected { get; set; }
}