using AmbesaSql.Cryptography.DotNet;
using AmbesaSql.Entities.Interfaces.Cryptography;

namespace AmbesaSql.Cryptography.Browser;

/// <summary>
/// The cryptography of the browser: AES-256-GCM with WebCrypto, because .NET has none in WebAssembly, and the keys, the
/// password hashes and the random bytes of .NET, which works there.
/// </summary>
public sealed class BrowserCryptography : IAmbesaSqlCryptography
{
    private readonly WebCryptoCipher WebCryptoCipher = new WebCryptoCipher();
    private readonly DotNetCryptography DotNetCryptography = new DotNetCryptography();

    public Task EncryptAsync(AmbesaSqlCryptographicAlgorithm algorithm, ReadOnlyMemory<byte> key, ReadOnlyMemory<byte> nonce, ReadOnlyMemory<byte> plainText,
        ReadOnlyMemory<byte> associatedData, Memory<byte> cipherText, Memory<byte> tag, CancellationToken cancellationToken) =>
        WebCryptoCipher.EncryptAsync(algorithm, key, nonce, plainText, associatedData, cipherText, tag, cancellationToken);

    public Task<bool> DecryptAsync(AmbesaSqlCryptographicAlgorithm algorithm, ReadOnlyMemory<byte> key, ReadOnlyMemory<byte> nonce, ReadOnlyMemory<byte> cipherText,
        ReadOnlyMemory<byte> tag, ReadOnlyMemory<byte> associatedData, Memory<byte> plainText, CancellationToken cancellationToken) =>
        WebCryptoCipher.DecryptAsync(algorithm, key, nonce, cipherText, tag, associatedData, plainText, cancellationToken);

    public byte[] DeriveKeyFromPassword(AmbesaSqlCryptographicAlgorithm algorithm, string password, ReadOnlySpan<byte> salt, int iterations, int length) =>
        DotNetCryptography.DeriveKeyFromPassword(algorithm, password, salt, iterations, length);

    public byte[] DeriveSubkey(AmbesaSqlCryptographicAlgorithm algorithm, ReadOnlySpan<byte> key, ReadOnlySpan<byte> purpose, int length) =>
        DotNetCryptography.DeriveSubkey(algorithm, key, purpose, length);

    public byte[] Authenticate(AmbesaSqlCryptographicAlgorithm algorithm, ReadOnlySpan<byte> key, ReadOnlySpan<byte> data) =>
        DotNetCryptography.Authenticate(algorithm, key, data);

    public byte[] HashPassword(AmbesaSqlCryptographicAlgorithm algorithm, string password) => DotNetCryptography.HashPassword(algorithm, password);

    public byte[] HashPassword(AmbesaSqlCryptographicAlgorithm algorithm, string password, ReadOnlySpan<byte> salt, int iterations, int length) =>
        DotNetCryptography.HashPassword(algorithm, password, salt, iterations, length);

    public void FillWithRandomBytes(Span<byte> destination) => DotNetCryptography.FillWithRandomBytes(destination);
}
