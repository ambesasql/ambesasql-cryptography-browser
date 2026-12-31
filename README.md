# AmbesaSQL® cryptography of the browser

The encryption of the engine with the cryptography of the browser (WebCrypto), for WebAssembly: `options.UseBrowserCryptography()`.

| Project | How you get it |
|---|---|
| `AmbesaSql.Cryptography.Browser` | NuGet: `AmbesaSql.Cryptography.Browser` |

Its tests run in a real browser together with the storage and the random generator, so they are not in this repository. They include the contract tests of `ambesasql-abstractions`.

## Building

```
dotnet build
```

It needs the .NET 11 SDK, the engine (`AmbesaSql`) and `AmbesaSql.Cryptography.DotNet`, as NuGet packages. They are not on nuget.org yet: until they are, this repository can be read but not built.

## License

The source is visible, not free: you may read it, not use, change or redistribute it. See [LICENSE.md](LICENSE.md). What is compiled from it is used under the EULA ([EULA.txt](EULA.txt)).

© Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.