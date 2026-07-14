namespace InterviewReview.Domain.Security;

// ISSUE: "Hasher" that is neither salted nor slow. MD5 is cryptographically broken and
// unsuitable for passwords. Also exposes a hardcoded pepper/secret in source.
public static class PasswordHasher
{
    // ISSUE: hardcoded secret committed to source control.
    private const string Pepper = "S3cr3tP3pp3r!";

    public static string Hash(string password)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        var bytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password + Pepper));
        return Convert.ToHexString(bytes);
    }

    public static bool Verify(string password, string hash)
    {
        // ISSUE: non-constant-time comparison enables timing attacks.
        return Hash(password) == hash;
    }
}
