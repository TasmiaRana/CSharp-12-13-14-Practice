using System;

public class UserProfile
{
    public string Settings { get; set; } = string.Empty;
}

class Program
{
    static void Main()
    {
        string updatedSettings = "Dark Mode";

        // 1. When GetUserProfile returns an object (not null)
        UserProfile? userProfile = GetUserProfile(returnNull: false);

        // Before C# 14
        if (userProfile != null)
        {
            userProfile.Settings = updatedSettings;
        }
        // C# 14 -> Null-conditional assignment operator (?.=)
        userProfile?.Settings = updatedSettings;
        Console.WriteLine($"Profile 1 Settings: {userProfile?.Settings}"); // Output: Dark Mode

        // 2. When GetUserProfile returns null (safely skipped, no exception)
        UserProfile? missingProfile = GetUserProfile(returnNull: true);
        missingProfile?.Settings = updatedSettings;
        Console.WriteLine($"Profile 2 Settings: {missingProfile?.Settings ?? "null"}"); // Output: null
    }

    static UserProfile? GetUserProfile(bool returnNull = false)
    {
        return returnNull ? null : new UserProfile { Settings = "Default" };
    }
}