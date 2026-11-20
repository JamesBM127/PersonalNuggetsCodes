namespace JBM_Cryptography;

/// <summary>
/// Resultado da verificação de uma senha.
/// </summary>
public enum PasswordVerificationResult
{
    /// <summary>A senha não corresponde ao hash ou o hash não é reconhecido.</summary>
    Failed = 0,

    /// <summary>A senha corresponde ao hash e os parâmetros continuam atuais.</summary>
    Success = 1,

    /// <summary>A senha corresponde, mas o hash deve ser atualizado com os parâmetros atuais.</summary>
    SuccessRehashNeeded = 2
}
