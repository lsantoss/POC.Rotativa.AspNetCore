# Dependencies

This guide lists the dependencies of `POC.Rotativa.AspNetCore` and explains how to update the ones that are not NuGet packages.

---

## Server

- Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation
- Microsoft.VisualStudio.Azure.Containers.Tools.Targets
- Rotativa.AspNetCore
- wkhtmltopdf

### Updating wkhtmltopdf

Each system has its own file:

- Windows: `src/POC.Rotativa.AspNetCore/Tools/wkhtmltopdf.exe`, from the 64-bit `mxe-cross` package, which does not require the Visual C++ Redistributable
- Linux: address and checksum of the package, in `src/POC.Rotativa.AspNetCore/Dockerfile` and `.github/workflows/build_and_test.yml`, and address in `docs/guides/getting-started.md`

---

## Front-end

- Bootstrap
- IBM Plex Sans

### Updating a library

Change its version in `src/POC.Rotativa.AspNetCore/libman.json` and run in the same folder:

```powershell
dotnet tool install -g Microsoft.Web.LibraryManager.Cli
libman restore
```

In Visual Studio, right-click `libman.json` and select "Restore Client-Side Libraries" instead of running the commands.

Compare the PDF before and after updating IBM Plex Sans, which is the font of the report. wkhtmltopdf only loads its WOFF files, and not the WOFF2 ones, and on Windows it writes the text twice with weights other than Regular and Bold.

---

## Tests

- coverlet.collector
- Microsoft.AspNetCore.Mvc.Testing
- Microsoft.NET.Test.Sdk
- NUnit
- NUnit.Analyzers
- NUnit3TestAdapter
- PdfPig
