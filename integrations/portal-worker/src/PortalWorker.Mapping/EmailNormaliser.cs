using System.Text.RegularExpressions;

namespace PortalWorker.Mapping;

public static class EmailNormaliser
{
    private static readonly Regex ValidEmail =
        new(@"^[^@\s,]+@[^@\s,]+\.[^@\s,.]+$", RegexOptions.Compiled);

    public static string Normalise(string email)
    {
        var normalised = email.Trim().ToLowerInvariant();

        if (!ValidEmail.IsMatch(normalised))
        {
            throw new ArgumentException("Email address is not valid", nameof(email));
        }

        return normalised;
    }
}
