// Empty list of apps that holds all user apps
using System.Linq.Expressions;

List<App> installedApps = await AppScanner.GetInstalledAppsAsync();

List<App> candidates = AppFilter.FilterApps(installedApps);

foreach (App app in candidates)
{
    Console.WriteLine($"{app.Name} ({app.PackageName})");
}

while (true)
{
    Console.WriteLine("\n=== Windows App Cleaner ===");
    Console.WriteLine("1. List and Select Applications");
    Console.WriteLine("2. Delete Selected Applications");
    Console.WriteLine("3. Exit");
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
        List<App> selectedApps = candidates.Where(app => app.Selected).ToList();

        if (selectedApps.Count == 0)
        {
            Console.WriteLine("No applications selected.");
            continue;
        }

        // Check eligibility and add to list
        List<App> eligibleApps = [];

        foreach (App app in selectedApps)
        {
            var eligibility = AppManager.CanRemove(app);
            if (eligibility.Allowed)
            {
                eligibleApps.Add(app);
                Console.WriteLine($"{app.Name}: {eligibility.Reason}");
            }
            else
            {
                Console.WriteLine($"{app.Name}: Not eligible({eligibility.Reason}).");
            }
        }

        // Show the applications that could be removed
        Console.WriteLine("\nRemoval preview:");

        foreach (App app in eligibleApps)
        {
            Console.WriteLine($"- {app.Name}");
        }

        Console.WriteLine($"\n{eligibleApps.Count} application(s) eligible.");

        // No applications are uninstalled
    }
    else if (choice == "3")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option.");
    }
}