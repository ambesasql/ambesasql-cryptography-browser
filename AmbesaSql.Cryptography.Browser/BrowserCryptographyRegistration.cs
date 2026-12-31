using AmbesaSql.Cryptography.Browser;

namespace Microsoft.Extensions.DependencyInjection;

public static class BrowserCryptographyRegistration
{
    /// <summary>
    /// Encrypts with the WebCrypto of the browser, and derives keys and hashes passwords with the cryptography of .NET:
    /// <c>AddAmbesaSql(options => options.UseBrowserCryptography())</c>.
    /// </summary>
    public static AmbesaSqlOptions UseBrowserCryptography(this AmbesaSqlOptions options) => options.UseCryptography<BrowserCryptography>();
}
