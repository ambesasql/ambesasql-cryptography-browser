# AmbesaSql.Cryptography.Browser

The cryptography of the browser for [AmbesaSQL®](https://ambesasql.com), the SQL database that returns complete objects as nested JSON: what the engine uses to encrypt databases and to protect passwords inside a WebAssembly application.

- It encrypts with AES-256-GCM of WebCrypto, the cryptography of the browser itself, because .NET does not have it in WebAssembly.
- The rest is the cryptography of .NET, from `AmbesaSql.Cryptography.DotNet`, which this package brings.
- What it encrypts is the same as on .NET: a database encrypted in one opens in the other.

Browsers only offer WebCrypto on HTTPS pages and on `localhost`.

## You may not need it alone

`AmbesaSql.Browser` brings the engine with this cryptography, the storage and the random generator already chosen:

```
dotnet add package AmbesaSql.Browser
```

Use this package to choose each piece yourself:

```
dotnet add package AmbesaSql.Storage.Browser
dotnet add package AmbesaSql.Cryptography.Browser
dotnet add package AmbesaSql.Randomness.DotNet
```

```csharp
builder.Services.AddAmbesaSql(options => options
    .UseBrowserStorage()
    .UseBrowserCryptography()
    .UseDotNetRandomGenerator());
```

It needs .NET 11.

## License

Its use is governed by the `EULA.txt` of the package. The source is visible in the [repository](https://github.com/ambesasql/ambesasql-cryptography-browser), under its own license.

© Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.
