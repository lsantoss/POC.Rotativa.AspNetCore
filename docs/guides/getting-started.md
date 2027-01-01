# Getting Started

This guide walks you through running `POC.Rotativa.AspNetCore` and its tests.

The home page is the PDF. wkhtmltopdf, which generates it, comes with the application on Windows and is already in the Docker image. To run the release file, the source code or the tests directly on Linux, [install it](#linux) first.

---

## Published image

Only requires Docker. Opens at http://localhost:5000:

```powershell
docker run --rm --pull always -p 5000:8080 ghcr.io/lsantoss/poc-rotativa-aspnetcore
```

---

## Release file

Requires the [ASP.NET Core Runtime 11](https://dotnet.microsoft.com/download/dotnet/11.0), already included in the .NET 11 SDK.

**1.** Download `POC.Rotativa.AspNetCore-{version}.zip` from the [latest release](https://github.com/lsantoss/POC.Rotativa.AspNetCore/releases/latest) and extract it.

**2.** Run in the extracted folder. Opens at http://localhost:5000:

```powershell
dotnet POC.Rotativa.AspNetCore.dll
```

---

## Source code

### Prerequisites

- .NET 11 SDK
- Visual Studio or VS Code
- Docker, only for the `Docker` option
- Container Tools extension (`ms-azuretools.vscode-containers`), only for the `Docker` option in VS Code

### First run on a new machine

#### Windows

Trust the HTTPS development certificate and create the folder that Docker reads it from:

```powershell
dotnet dev-certs https --trust
New-Item -ItemType Directory -Force "$env:APPDATA\ASP.NET\Https"
```

#### Linux

Trust the HTTPS development certificate and create the folder that Docker reads it from. Depending on the distribution, the browser may still display a warning:

```bash
dotnet dev-certs https --trust
mkdir -p ~/.aspnet/https
```

Install wkhtmltopdf, not needed for the `Docker` option. Without it, the application starts, but displays the error page in place of the PDF:

```bash
curl -fsSL -o /tmp/wkhtmltox.deb https://github.com/wkhtmltopdf/packaging/releases/download/0.12.6.1-3/wkhtmltox_0.12.6.1-3.jammy_amd64.deb
sudo apt-get update
sudo apt-get install --yes fonts-liberation /tmp/wkhtmltox.deb
```

This package is for Ubuntu on x64. For other distributions, use the one from the [same release](https://github.com/wkhtmltopdf/packaging/releases/tag/0.12.6.1-3). The package of the Ubuntu repositories does not work, because it is installed in another folder.

### Running

Select one of the options in Visual Studio or VS Code. Both open at https://localhost:5001:

- Project: runs on the local machine
- Docker: runs in a container and requires Docker to be running

---

## Testing

Run the unit and integration tests:

```powershell
dotnet test
```
