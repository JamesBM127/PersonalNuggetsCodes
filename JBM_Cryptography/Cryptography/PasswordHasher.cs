using System.Globalization;
using System.Security.Cryptography;

namespace JBM_Cryptography;

/// <summary>
/// Cria e verifica hashes de senha usando PBKDF2-HMAC-SHA256.
/// </summary>
public sealed class PasswordHasher
{
    internal const int MinimumConfiguredIterations = 600_000;
    internal const int MaximumAcceptedIterations = 5_000_000;
    internal const int MinimumSaltSizeInBytes = 16;
    internal const int MaximumSaltSizeInBytes = 64;
    internal const int MinimumHashSizeInBytes = 16;
    internal const int MaximumHashSizeInBytes = 64;

    private const string FormatMarker = "bds";
    private const string FormatVersion = "1";
    private const string Algorithm = "pbkdf2-sha256";
    private const int MaximumEncodedHashLength = 512;

    private readonly int _iterations;
    private readonly int _saltSizeInBytes;
    private readonly int _hashSizeInBytes;

    /// <summary>
    /// Cria um hasher com parâmetros padrão ou com as opções fornecidas.
    /// </summary>
    public PasswordHasher(PasswordHasherOptions? options = null)
    {
        //if==null create a new one
        options ??= new PasswordHasherOptions();
        options.Validate();

        _iterations = options.Iterations;
        _saltSizeInBytes = options.SaltSizeInBytes;
        _hashSizeInBytes = options.HashSizeInBytes;
    }

    /// <summary>
    /// Gera um hash versionado para a senha informada.
    /// </summary>
    /// <param name="typedPassword">Senha em texto simples. A biblioteca não aplica política de complexidade.</param>
    /// <returns>Hash serializado, adequado para armazenamento como texto.</returns>
    public string HashPassword(string typedPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typedPassword);

        var salt = RandomNumberGenerator.GetBytes(_saltSizeInBytes);
        var derivedKey = Rfc2898DeriveBytes.Pbkdf2(
            typedPassword,
            salt,
            _iterations,
            HashAlgorithmName.SHA256,
            _hashSizeInBytes);

        try
        {
            return string.Join(
                '$',
                FormatMarker,
                FormatVersion,
                Algorithm,
                _iterations.ToString(CultureInfo.InvariantCulture),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(derivedKey));
        }
        finally
        {
            CryptographicOperations.ZeroMemory(derivedKey);
        }
    }

    /// <summary>
    /// Verifica uma senha contra um hash criado por esta biblioteca.
    /// Hashes malformados ou de uma versão não suportada retornam <see cref="PasswordVerificationResult.Failed"/>.
    /// </summary>
    public PasswordVerificationResult VerifyHashedPassword(string typedPassword, string? encodedHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typedPassword);

        if (!TryParse(encodedHash, out var parsed))
        {
            return PasswordVerificationResult.Failed;
        }

        var derivedKey = Rfc2898DeriveBytes.Pbkdf2(
            typedPassword,
            parsed.Salt,
            parsed.Iterations,
            HashAlgorithmName.SHA256,
            parsed.Hash.Length);

        try
        {
            if (!CryptographicOperations.FixedTimeEquals(derivedKey, parsed.Hash))
            {
                return PasswordVerificationResult.Failed;
            }

            bool rehashNeeded = parsed.Iterations < _iterations
                                || parsed.Salt.Length != _saltSizeInBytes
                                || parsed.Hash.Length != _hashSizeInBytes;

            return rehashNeeded
                ? PasswordVerificationResult.SuccessRehashNeeded
                : PasswordVerificationResult.Success;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(derivedKey);
        }
    }

    private static bool TryParse(string? encodedHash, out ParsedHash parsed)
    {
        parsed = default;
        if (string.IsNullOrEmpty(encodedHash) || encodedHash.Length > MaximumEncodedHashLength)
        {
            return false;
        }

        var parts = encodedHash.Split('$');
        if (parts.Length != 6
            || parts[0] != FormatMarker
            || parts[1] != FormatVersion
            || parts[2] != Algorithm
            || !int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations)
            || iterations < 1
            || iterations > MaximumAcceptedIterations)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[4]);
            var hash = Convert.FromBase64String(parts[5]);

            if (salt.Length is < MinimumSaltSizeInBytes or > MaximumSaltSizeInBytes
                || hash.Length is < MinimumHashSizeInBytes or > MaximumHashSizeInBytes
                || Convert.ToBase64String(salt) != parts[4]
                || Convert.ToBase64String(hash) != parts[5])
            {
                return false;
            }

            parsed = new ParsedHash(iterations, salt, hash);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private readonly record struct ParsedHash(int Iterations, byte[] Salt, byte[] Hash);
}
