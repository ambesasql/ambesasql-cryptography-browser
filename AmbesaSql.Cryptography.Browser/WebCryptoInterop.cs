using System.Runtime.InteropServices.JavaScript;

namespace AmbesaSql.Cryptography.Browser;

/// <summary>The functions of <c>ambesasql-webcrypto.js</c>, which encrypt and decrypt AES-GCM with the WebCrypto of the browser.</summary>
internal static partial class WebCryptoInterop
{
    [JSImport("copyIn", WebCryptoModule.MODULE_NAME)]
    [return: JSMarshalAs<JSType.Object>]
    public static partial JSObject CopyIn([JSMarshalAs<JSType.MemoryView>] Span<byte> bytes);

    [JSImport("copyOut", WebCryptoModule.MODULE_NAME)]
    public static partial void CopyOut(JSObject source, int start, [JSMarshalAs<JSType.MemoryView>] Span<byte> destination);

    [JSImport("encrypt", WebCryptoModule.MODULE_NAME)]
    [return: JSMarshalAs<JSType.Promise<JSType.Object>>]
    public static partial Task<JSObject> EncryptAsync(JSObject key, JSObject nonce, JSObject plainText, JSObject associatedData);

    [JSImport("decrypt", WebCryptoModule.MODULE_NAME)]
    [return: JSMarshalAs<JSType.Promise<JSType.Object>>]
    public static partial Task<JSObject?> DecryptAsync(JSObject key, JSObject nonce, JSObject cipherText, JSObject tag, JSObject associatedData);
}
