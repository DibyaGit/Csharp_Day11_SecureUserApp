using SecureUserApp;

try
{
    Logger.Log("App started.");

    Console.WriteLine("--- Secure User Management ---");

    Console.Write("Enter Username: ");
    string? username = Console.ReadLine();

    Console.Write("Enter Password: ");
    string? password = Console.ReadLine();

    Console.Write("Enter a Secret (Sensitive Data): ");
    string secret = Console.ReadLine() ?? "";

    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
    {
        throw new Exception("Username and Password are required!");
    }

    string hashedPassword = SecurityHelper.HashPassword(password);
    string encryptedSecret = SecurityHelper.Encrypt(secret);

    Console.WriteLine("\n--- Security Results ---");
    Console.WriteLine("Hashed Password: " + hashedPassword);
    Console.WriteLine("Encrypted Data: " + encryptedSecret);

    string decrypted = SecurityHelper.Decrypt(encryptedSecret);
    Console.WriteLine("Decrypted Data: " + decrypted);

    Logger.Log("Success: User processed.");
}
catch (Exception ex)
{
    Console.WriteLine("\nError: " + ex.Message);
    Logger.Log("ERROR: " + ex.Message);
}
finally
{
    Console.WriteLine("\nPress any key to exit...");
    Console.ReadKey();
}