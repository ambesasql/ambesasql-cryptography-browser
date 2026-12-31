using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using AmbesaSql.Entities.Interfaces.Cryptography;

namespace AmbesaSql.Cryptography.Browser;

/// <summary>
/// AES-256-GCM with the WebCrypto of the browser: the bytes are copied to JavaScript, the key is imported at each call and
/// never kept, and WebCrypto gives the cipher text with the tag at its end.
/// </summary>
internal sealed class WebCryptoCipher : IAmbesaSqlCipher
{
    public async Task EncryptAsync(AmbesaSqlCryptographicAlgorithm algorithm, ReadOnlyMemory<byte> key, ReadOnlyMemory<byte> nonce, ReadOnlyMemory<byte> plainText,
        ReadOnlyMemory<byte> associatedData, Memory<byte> cipherText, Memory<byte> tag, CancellationToken cancellationToken)
    {
        ThrowIfNotAesGcm(algorithm);
        await WebCryptoModule.ImportedAsync();
        using JSObject keyBytes = CopyIn(key);
        using JSObject nonceBytes = CopyIn(nonce);
        using JSObject plainTextBytes = CopyIn(plainText);
        using JSObject associatedDataBytes = CopyIn(associatedData);
        using JSObject cipherTextAndTag = await WebCryptoInterop.EncryptAsync(keyBytes, nonceBytes, plainTextBytes, associatedDataBytes);
        WebCryptoInterop.CopyOut(cipherTextAndTag, 0, cipherText.Span);
        WebCryptoInterop.CopyOut(cipherTextAndTag, cipherText.Length, tag.Span);
    }

    public async Task<bool> DecryptAsync(AmbesaSqlCryptographicAlgorithm algorithm, ReadOnlyMemory<byte> key, ReadOnlyMemory<byte> nonce, ReadOnlyMemory<byte> cipherText,
        ReadOnlyMemory<byte> tag, ReadOnlyMemory<byte> associatedData, Memory<byte> plainText, CancellationToken cancellationToken)
    {
        ThrowIfNotAesGcm(algorithm);
        await WebCryptoModule.ImportedAsync();
        using JSObject keyBytes = CopyIn(key);
        using JSObject nonceBytes = CopyIn(nonce);
        using JSObject cipherTextBytes = CopyIn(cipherText);
        using JSObject tagBytes = CopyIn(tag);
        using JSObject associatedDataBytes = CopyIn(associatedData);
        using JSObject? decrypted = await WebCryptoInterop.DecryptAsync(keyBytes, nonceBytes, cipherTextBytes, tagBytes, associatedDataBytes);
        if(decrypted is not null)
            WebCryptoInterop.CopyOut(decrypted, 0, plainText.Span);
        return decrypted is not null;
    }

    private static JSObject CopyIn(ReadOnlyMemory<byte> bytes) => WebCryptoInterop.CopyIn(MemoryMarshal.AsMemory(bytes).Span);

    private static void ThrowIfNotAesGcm(AmbesaSqlCryptographicAlgorithm algorithm)
    {
        if(algorithm != AmbesaSqlCryptographicAlgorithm.Aes256Gcm)
            throw new NotSupportedException($"The cryptography of the browser in AmbesaSQL does not do {algorithm} here.");
    }
}
