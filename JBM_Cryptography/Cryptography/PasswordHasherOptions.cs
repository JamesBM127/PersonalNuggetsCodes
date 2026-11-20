namespace JBM_Cryptography;

/// <summary>
/// Configura os parâmetros usados para criar hashes de senha.
/// </summary>
public sealed class PasswordHasherOptions
{
    /// <summary>
    /// Número de iterações PBKDF2. O padrão e mínimo recomendado são 600.000.
    /// </summary>
    public int Iterations { get; init; } = 600_000;

    /// <summary>
    /// Tamanho do salt em bytes. O padrão é 16.
    /// </summary>
    public int SaltSizeInBytes { get; init; } = 16;

    /// <summary>
    /// Tamanho do hash derivado em bytes. O padrão é 32.
    /// </summary>
    public int HashSizeInBytes { get; init; } = 32;

    internal void Validate()
    {
        if (Iterations is < PasswordHasher.MinimumConfiguredIterations or > PasswordHasher.MaximumAcceptedIterations)
        {
            throw new ArgumentOutOfRangeException(
                nameof(Iterations),
                $"Iterations must be between {PasswordHasher.MinimumConfiguredIterations} and {PasswordHasher.MaximumAcceptedIterations}.");
        }

        if (SaltSizeInBytes is < PasswordHasher.MinimumSaltSizeInBytes or > PasswordHasher.MaximumSaltSizeInBytes)
        {
            throw new ArgumentOutOfRangeException(
                nameof(SaltSizeInBytes),
                $"SaltSizeInBytes must be between {PasswordHasher.MinimumSaltSizeInBytes} and {PasswordHasher.MaximumSaltSizeInBytes}.");
        }

        if (HashSizeInBytes is < PasswordHasher.MinimumHashSizeInBytes or > PasswordHasher.MaximumHashSizeInBytes)
        {
            throw new ArgumentOutOfRangeException(
                nameof(HashSizeInBytes),
                $"HashSizeInBytes must be between {PasswordHasher.MinimumHashSizeInBytes} and {PasswordHasher.MaximumHashSizeInBytes}.");
        }
    }
}
