# tmpl-csharp-dotnet-dotnet-10.0

KubeRocketCI template for an ASP.NET Core web application on .NET 10.0.

It is a Razor Pages site with a home page and a privacy page, plus integration tests that call the running pages.

## Stack

| Component     | Version                                                                 |
| ------------- | ----------------------------------------------------------------------- |
| .NET          | 10.0 (`net10.0`)                                                        |
| ASP.NET Core  | Razor Pages, Bootstrap 5.3, jQuery 3.7                                  |
| Tests         | xUnit 2 with `Microsoft.AspNetCore.Mvc.Testing`, coverlet               |
| Runtime image | `mcr.microsoft.com/dotnet/aspnet:10.0-alpine3.24`, runs as `app` (1654) |

## Commands

```bash
dotnet build
dotnet test aspnetapp.Tests
dotnet run --project aspnetapp      # the URL is printed on start, see Properties/launchSettings.json
```

## Docker

The Dockerfile copies the published output from `app/`, so publish first:

```bash
dotnet publish --configuration Release --output app
docker build -t tmpl-csharp-dotnet-10.0 .
docker run --rm -p 8080:8080 tmpl-csharp-dotnet-10.0
curl localhost:8080/
```

## Layout

```
aspnetapp.sln         classic solution file, the CI pipeline looks for *.sln
aspnetapp/            the web application (Pages, wwwroot, Program.cs)
aspnetapp.Tests/      integration tests, the pipeline runs every *Tests*/*.csproj
Directory.Build.props keeps "dotnet pack" on the Debug build that the pipeline produces
```

The pipeline reads the application version from `<Version>` in `aspnetapp/aspnetapp.csproj` and finds the project through `<DeployableModule>`. Keep both when you rename the project.

## License

Apache License 2.0, see [LICENSE](LICENSE).
