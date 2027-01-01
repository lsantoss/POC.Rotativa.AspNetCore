using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;

namespace POC.Rotativa.AspNetCore.Test.Integration;

[TestFixture]
[TestOf(typeof(Program))]
[Category("Integration")]
internal class ProgramTest
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    [Description("Verifies that all the styles and images of the page exist.")]
    public async Task StaticFiles_UsedByPage_ShouldExist()
    {
        //Arrange
        var html = await _client.GetStringAsync("/Error/Error");
        var files = Regex.Matches(html, "<(?:link|img)[^>]* (?:href|src)=\"([^\"]+)\"").Select(x => x.Groups[1].Value).ToList();

        //Act
        var missing = new List<string>();
        foreach (var file in files)
        {
            using var response = await _client.GetAsync(file);
            if (!response.IsSuccessStatusCode)
                missing.Add(file);
        }

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(files, Is.Not.Empty);
            Assert.That(missing, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that the browser must check if its copy of a static file is current, and that a current copy is not sent again.")]
    public async Task StaticFiles_CurrentCopy_ShouldReturnNotModified()
    {
        //Arrange
        const string url = "/css/site.css";
        using var firstResponse = await _client.GetAsync(url);
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.IfNoneMatch.Add(EntityTagHeaderValue.Parse(firstResponse.Headers.ETag.ToString()));

        //Act
        using var response = await _client.SendAsync(request);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(firstResponse.Headers.CacheControl.NoCache, Is.True);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotModified));
        }
    }

    [Test]
    [Description("Verifies that an address that does not exist is not found.")]
    [TestCaseSource(typeof(ProgramTestCaseSource), nameof(ProgramTestCaseSource.Request_UnknownAddress_ShouldReturnNotFound))]
    public async Task Request_UnknownAddress_ShouldReturnNotFound(string url)
    {
        //Act
        using var response = await _client.GetAsync(url);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    [Description("Verifies that a request without HTTPS is redirected to the HTTPS port.")]
    public async Task Request_WithoutHttps_ShouldRedirectToHttps()
    {
        //Arrange
        await using var factory = _factory.WithWebHostBuilder(builder => builder.UseSetting("https_port", "5001"));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        //Act
        using var response = await client.GetAsync("/Error/Error");

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.TemporaryRedirect));
            Assert.That(response.Headers.Location, Is.EqualTo(new Uri("https://localhost:5001/Error/Error")));
        }
    }

    [Test]
    [Description("Verifies that an exception displays the error page, without the details of the exception.")]
    public async Task Request_UnhandledException_ShouldReturnErrorPage()
    {
        //Arrange
        await using var factory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddControllersWithViews().AddApplicationPart(typeof(ThrowController).Assembly)));
        using var client = factory.CreateClient();

        //Act
        using var response = await client.GetAsync("/Throw/Index");

        //Assert
        var html = await response.Content.ReadAsStringAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(html, Does.Contain("An error occurred while processing your request."));
            Assert.That(html, Does.Not.Contain(ThrowController.Message));
        }
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

public class ThrowController : Controller
{
    public const string Message = "Details of the exception";

    public IActionResult Index() => throw new InvalidOperationException(Message);
}

file static class ProgramTestCaseSource
{
    public static readonly object[] Request_UnknownAddress_ShouldReturnNotFound =
    [
        new object[] { "/Unknown" },
        new object[] { "/Customer/Unknown" },
        new object[] { "/css/unknown.css" }
    ];
}
