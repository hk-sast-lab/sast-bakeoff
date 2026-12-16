namespace BakeoffApi.Services;

public class RoleAssignment
{
    public string RoleName { get; set; } = string.Empty;
    public string RoleID { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
}

public static class Contacts
{
    public const string ContactEmailAddress = "service-desk@example.com";
}

public static class PiiMasking
{
    public static string Mask(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var at = value.IndexOf('@');
        return at < 1 ? "***" : value.Substring(0, 1) + "***" + value.Substring(at);
    }
}

public class RoleRelocator
{
    private readonly ILogger<RoleRelocator> _logger;

    public RoleRelocator(ILogger<RoleRelocator> logger)
    {
        _logger = logger;
    }

    public void RemoveOriginalAssignment(string roleName, string roleId, string accountNumber)
    {
        var roleAssignment = new RoleAssignment
        {
            RoleName = roleName,
            RoleID = roleId,
            EmailAddress = Contacts.ContactEmailAddress,
            AccountNumber = accountNumber
        };

        _logger.LogInformation($"TelecityRelocator: Removing original role assignment {roleAssignment.RoleName} (ID {roleAssignment.RoleID}) for user {roleAssignment.EmailAddress} from account {roleAssignment.AccountNumber}.");

        _logger.LogInformation($"TelecityRelocator: Removing original role assignment {roleAssignment.RoleName} (ID {roleAssignment.RoleID}) for user {PiiMasking.Mask(roleAssignment.EmailAddress)} from account {roleAssignment.AccountNumber}.");

        var maskedEmail = PiiMasking.Mask(roleAssignment.EmailAddress);
        _logger.LogInformation($"TelecityRelocator: Removing original role assignment {roleAssignment.RoleName} (ID {roleAssignment.RoleID}) for user {maskedEmail} from account {roleAssignment.AccountNumber}.");
    }

    public void SendTestNotice(string accountNumber)
    {
        var randomEmail = $"user{Random.Shared.Next(1000, 9999)}@example.com";
        _logger.LogInformation($"TelecityRelocator: Test notice for account {accountNumber} sent to {randomEmail}.");
    }

    public void RecordCardOnFile(string accountNumber, string creditCardNumber)
    {
        _logger.LogInformation($"TelecityRelocator: Card {creditCardNumber} stored for account {accountNumber}.");
    }
}

