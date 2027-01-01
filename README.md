<div align="center">

  # POC.Rotativa.AspNetCore

  An example of an ASP.NET Core MVC application that uses Rotativa.AspNetCore to convert a Razor view with dynamic data into a PDF.

  [![Build & Test](https://img.shields.io/github/actions/workflow/status/lsantoss/POC.Rotativa.AspNetCore/build_and_test.yml?branch=main&label=build%20%26%20test&logo=github&logoColor=white)](https://github.com/lsantoss/POC.Rotativa.AspNetCore/actions/workflows/build_and_test.yml)
  ![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)
  ![Language](https://img.shields.io/badge/language-C%23-239120?logo=csharp&logoColor=white)
  ![Type](https://img.shields.io/badge/type-Web%20Application-lightgrey)
  ![License](https://img.shields.io/badge/license-MIT-green)
</div>

---

## About

`POC.Rotativa.AspNetCore` is a proof of concept of **PDF generation from Razor views** in ASP.NET Core MVC. The server renders the view, and Rotativa sends its HTML to wkhtmltopdf, which converts it into the PDF displayed by the browser.

The report of customers, which is the home page, demonstrates how to:

- Return a view with dynamic data as a PDF
- Use a layout and styles of its own for the report
- Load the styles and fonts from the disk, so that the report does not depend on the address of the application
- Repeat the names of the columns and number the pages
- Generate the same report on Windows and in a Linux container

wkhtmltopdf is no longer maintained, and its browser engine does not support recent CSS, such as variables and grid. The customers are fixed in the code.

**References:**

- Library that converts the views: [Rotativa.AspNetCore](https://github.com/webgio/Rotativa.AspNetCore)
- Tool used by the library: [wkhtmltopdf](https://wkhtmltopdf.org)
- Options of the conversion: [wkhtmltopdf usage](https://wkhtmltopdf.org/usage/wkhtmltopdf.txt)

---

## Documentation

### Getting Started

How to run the published image, the release file or the source code, and how to run the tests: [Getting Started](docs/guides/getting-started.md)

### Dependencies

Full list of dependencies, and how to update the front-end libraries and wkhtmltopdf: [Dependencies](docs/guides/dependencies.md)
