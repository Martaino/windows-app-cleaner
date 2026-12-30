// Empty list of apps that holds all user apps
List<InstalledApp> candidates = await RefreshAppsAsync();

foreach (InstalledApp app in candidates)
{
    Console.WriteLine($"{app.Name} ({app.PackageName})");
}

while (true)
{
    Console.WriteLine("\n=== Windows App Cleaner ===");
    Console.WriteLine("1. List and Select Applications");
    Console.WriteLine("2. Delete Selected Applications");
    Console.WriteLine("3. Refresh Applications");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {

        while (true)
        {
            // List out current eligible apps
            Console.WriteLine("\nApplications:");

            for (int i = 0; i < candidates.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {candidates[i].Name} {candidates[i].Selected}");
            }

            // Get user to pick which apps to remove
            Console.WriteLine("0. Return To Mode Select");
            Console.WriteLine("Choose which applications to remove: ");
            string? listInput = Console.ReadLine();

            if (listInput == null)
            {
                System.Console.WriteLine("Invalid Input");
                continue;
            }

            if (!int.TryParse(listInput, out int selection))
            {
                Console.WriteLine("Invalid Input");
                continue;
            }

            if (selection == 0)
            {
                break;
            }
            else if (selection < 1 || selection > candidates.Count)
            {
                Console.WriteLine("Invalid Input");
                continue;
            }
            else
            {
                candidates[selection - 1].Selected = !candidates[selection - 1].Selected;
            }
        }
    }
    else if (choice == "2")
    {
        // Get all selected applications
        List<InstalledApp> selectedApps = candidates.Where(app => app.Selected).ToList();

        if (selectedApps.Count == 0)
        {
            Console.WriteLine("No applications selected.");
            continue;
        }

        // Write out the selected apps for removal

        System.Console.WriteLine("\nApplication selected for removal:");
        foreach (InstalledApp app in selectedApps)
        {
            System.Console.WriteLine($"- {app.Name}");
        }

        // Confirm if user wants the removal
        System.Console.WriteLine("Confirm uninstallation? (y/n): ");

        if(Console.ReadLine()?.ToLower() != "y")
        {
            System.Console.WriteLine("Removal cancelled.");
            continue;
        }

        int removed = 0;
        int failed = 0;

        // If user wants the removal then call the removal function in AppManager for all selected apps
        foreach (InstalledApp app in selectedApps)
        {
            var result = await AppManager.RemoveAppAsync(app);
            System.Console.WriteLine(result.Message);

            if (result.Status == true)
            {
                // remove from installed apps
                candidates.Remove(app);
                removed++;
            }
            else
            {
                failed++;
            }
        }

        Console.WriteLine("\n=== Removal Summary ===");
        Console.WriteLine($"Successfully removed: {removed}");
        Console.WriteLine($"Failed: {failed}");

        // Refreshes candidates to ensure that eligible apps are accurate
        candidates = await RefreshAppsAsync();
    }
    else if (choice == "3")
    {
        System.Console.WriteLine("Refreshing applications...");
        candidates = await RefreshAppsAsync();
        System.Console.WriteLine($"Found {candidates.Count} eligible applications.");
    }
    else if (choice == "4")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option.");
    }
}

// Returns the list of eligible candidate applications
static async Task<List<InstalledApp>> RefreshAppsAsync()
{
    var installedApps = await AppScanner.GetInstalledAppsAsync();
    return AppFilter.FilterApps(installedApps.apps);
}