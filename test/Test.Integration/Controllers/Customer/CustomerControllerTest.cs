using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using POC.Rotativa.AspNetCore.Controllers.Customer;
using POC.Rotativa.AspNetCore.Models.Customer;
using Rotativa.AspNetCore;
using System.Globalization;
using System.Net;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace POC.Rotativa.AspNetCore.Test.Integration.Controllers.Customer;

[TestFixture]
[TestOf(typeof(CustomerController))]
[Category("Integration")]
internal class CustomerControllerTest
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddControllersWithViews().AddApplicationPart(typeof(ReportController).Assembly)));
        _client = _factory.CreateClient();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    [Description("Verifies that the report is a PDF displayed by the browser, with a name to be saved, in the addresses that lead to it.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Index_AnyAddress_ShouldReturnPdf))]
    public async Task Index_AnyAddress_ShouldReturnPdf(string url)
    {
        //Act
        using var response = await _client.GetAsync(url);

        //Assert
        using var document = PdfDocument.Open(await response.Content.ReadAsByteArrayAsync());
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content.Headers.ContentType.MediaType, Is.EqualTo("application/pdf"));
            Assert.That(response.Content.Headers.ContentDisposition.DispositionType, Is.EqualTo("inline"));
            Assert.That(response.Content.Headers.ContentDisposition.FileName, Is.EqualTo("customer-list.pdf"));
            Assert.That(document.NumberOfPages, Is.EqualTo(1));
        }
    }

    [Test]
    [Description("Verifies that the report has its title, the name of the columns, all the customers and the footer, in this order.")]
    public async Task Index_WithCustomers_ShouldReturnReportWithCustomers()
    {
        //Act
        using var document = await GetReportAsync("/");

        //Assert
        string[] expectedLines =
        [
            "REPORT",
            $"Issued on {DateTime.Now.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture)} Total customers 8",
            "Customer List",
            "CPF NAME GENDER AGE TELEPHONE",
            "382.256.369-35 Lucas Santos Male 23 3841-3856",
            "185.989.636-85 Júlia Almeida Female 13 3142-3885",
            "589.245.854-14 Carlos Cesar Male 35 3885-1212",
            "753.357.147-25 Altair Silva Male 58 3696-1296",
            "441.258.369-85 Ana Clara Female 21 3758-4745",
            "758.969.354-14 Lara Magalhães Female 18 3996-6658",
            "894.758.263-21 Ronaldo Santos Male 40 3745-7585",
            "141.456.251-32 Marcus Vinícius Male 32 3442-3365",
            $"© {DateTime.Now.Year} - Rotativa Asp.net Core Page 1 of 1"
        ];
        Assert.That(GetText(document.GetPage(1)), Is.EqualTo(string.Join(' ', expectedLines)));
    }

    [Test]
    [Description("Verifies that the report without customers has a message in place of them.")]
    public async Task Index_WithoutCustomers_ShouldReturnReportWithMessage()
    {
        //Act
        using var document = await GetReportAsync("/Report/Index?customers=0");

        //Assert
        Assert.That(GetText(document.GetPage(1)), Does.Contain("Total customers 0 Customer List CPF NAME GENDER AGE TELEPHONE No registered customers"));
    }

    [Test]
    [Description("Verifies that a report with several pages has the name of the columns on each page, and all the customers.")]
    public async Task Index_WithManyCustomers_ShouldRepeatColumnsOnEachPage()
    {
        //Act
        using var document = await GetReportAsync("/Report/Index?customers=100");

        //Assert
        var pages = document.GetPages().Select(GetText).ToList();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(pages, Has.Count.GreaterThan(1));
            Assert.That(pages, Has.All.Contains("CPF NAME GENDER AGE TELEPHONE"));
            Assert.That(pages.Sum(x => x.Split(' ').Count(y => y == "Customer")), Is.EqualTo(101), "Customers and title");
        }
    }

    [Test]
    [Description("Verifies that the styles and fonts of the application are in the report, which has no access to the address of the request.")]
    public async Task Index_AnyRequest_ShouldReturnReportWithStylesAndFonts()
    {
        //Act
        using var document = await GetReportAsync("/");

        //Assert
        var page = document.GetPage(1);
        var colors = page.Paths.Where(x => x.IsFilled).Select(x => x.FillColor.ToRGBValues()).Select(x => (Math.Round(x.r * 255), Math.Round(x.g * 255), Math.Round(x.b * 255)));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(colors, Does.Contain((0xEE, 0xF2, 0xF6)), "Background of the names of the columns");
            Assert.That(page.Letters.Select(x => x.FontName), Has.All.Contains("IBMPlexSans"));
        }
    }

    private async Task<PdfDocument> GetReportAsync(string url) => PdfDocument.Open(await _client.GetByteArrayAsync(url));

    private static string GetText(Page page) => string.Join(' ', page.GetWords().Select(x => x.Text));
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

public class ReportController : Controller
{
    public IActionResult Index(int customers) =>
        new ViewAsPdf("/Views/Customer/Index.cshtml", Enumerable.Repeat(new CustomerViewModel { Name = "Customer" }, customers), setBaseUrl: false) { CustomSwitches = "--enable-local-file-access" };
}

file static class CustomerControllerTestCaseSource
{
    public static readonly object[] Index_AnyAddress_ShouldReturnPdf =
    [
        new object[] { "/" },
        new object[] { "/Customer" },
        new object[] { "/Customer/Index" }
    ];
}
