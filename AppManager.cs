using System.Diagnostics;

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

    // Implementation for removing the app
    public static async Task<bool> RemoveAppAsync(App app)
    {

        // Check if the app can be removed
        var result = CanRemove(app);
        if (!result.Allowed)
        {
            Console.WriteLine($"Cannot remove {app.Name}: {result.Reason}");
            return false;
        }

        // PowerShell script to safely remove app and return 1 or 0 specifically.
        string script = """
            $ErrorActionPreference = "Stop"

            try {
                # Find the package to remove based on the provided package name and full name
                $package = Get-AppxPackage | Where-Object {
                    $_.Name -eq $env:TARGET_PACKAGE_NAME -and
                    $_.PackageFullName -eq $env:TARGET_PACKAGE_FULLNAME
                }

                # Check if the package was found
                if ($null -eq $package) {
                    throw "Package not found."
                }

                # Check the current Windows Restrictions for the package
                if ($package.NonRemovable -ne $false) {
                    throw "Package cannot be removed."
                }

                # Uninstall the package
                Remove-AppxPackage -Package $package.PackageFullName

                # Check if the package is still installed after removal
                $remaining = Get-AppxPackage | Where-Object {
                    $_.PackageFullName -eq $env:TARGET_PACKAGE_FULLNAME
                }

                if ($null -ne $remaining) {
                    throw "Package is still installed after removal."
                }

                exit 0
            }
            catch {
                # Error handling messages
                [Console]::Error.WriteLine($_.Exception.Message)
                [Console]::Error.WriteLine($_.InvocationInfo.PositionMessage)
                [Console]::Error.WriteLine($_.FullyQualifiedErrorId)
                exit 1
            }
            """;

        // Create the process with all the necessary parameters and environment variables
        ProcessStartInfo info = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        // Environment variables to pass into the PowerShell script
        info.EnvironmentVariables["TARGET_PACKAGE_NAME"] = app.PackageName;
        info.EnvironmentVariables["TARGET_PACKAGE_FULLNAME"] = app.PackageFullName;

        info.ArgumentList.Add("-NoProfile");
        info.ArgumentList.Add("-NonInteractive");
        info.ArgumentList.Add("-Command");
        info.ArgumentList.Add(script);

        try
        {
            // Start process in powershell
            using Process process = Process.Start(info) ?? throw new Exception("Could not start PowerShell.");

            Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
            Task<string> errorTask = process.StandardError.ReadToEndAsync();
            
            await process.WaitForExitAsync();

            string output = await outputTask;
            string error = await errorTask;

            // If the exit code is not 0 then there is an error so display it and return false 
            if (process.ExitCode != 0)
            {
                Console.WriteLine($"Error removing {app.Name}: {error}");
                return false;
            }

            // if not error then display success message and return true
            Console.WriteLine($"{app.Name} removed successfully.");
            return true;
            
        }
        catch (Exception err)
        {
            Console.WriteLine($"Error removing {app.Name}: {err.Message}");
            return false;
        }
    }
}