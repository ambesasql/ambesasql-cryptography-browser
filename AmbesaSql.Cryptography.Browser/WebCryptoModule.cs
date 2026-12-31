using System.Runtime.InteropServices.JavaScript;

namespace AmbesaSql.Cryptography.Browser;

/// <summary>
/// The JavaScript module of this package, served by the application as a static web asset and imported once, the first
/// time something is encrypted or decrypted.
/// </summary>
internal static class WebCryptoModule
{
    public const string MODULE_NAME = "AmbesaSql.Cryptography.Browser";

    private const string MODULE_URL = "../_content/AmbesaSql.Cryptography.Browser/ambesasql-webcrypto.js";

    private static readonly Lazy<Task> Import = new Lazy<Task>(() => JSHost.ImportAsync(MODULE_NAME, MODULE_URL));

    public static Task ImportedAsync() => Import.Value;
}
