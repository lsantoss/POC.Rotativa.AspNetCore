using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using POC.Rotativa.AspNetCore.Controllers.Error;
using System.Diagnostics;

namespace POC.Rotativa.AspNetCore.Test.Integration.Controllers.Error;

[TestFixture]
[TestOf(typeof(ErrorController))]
[Category("Integration")]
internal class ErrorControllerTest
{
    [Test]
    [Description("Verifies that the error page has the header, the footer and the request id.")]
    public async Task Error_AnyRequest_ShouldReturnPageWithRequestId()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        //Act
        var html = await client.GetStringAsync("/Error/Error");

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("<title>Rotativa Asp.net Core</title>"));
            Assert.That(html, Does.Contain("<a class=\"navbar-brand\">Rotativa Asp.net Core</a>"));
            Assert.That(html, Does.Contain($"&copy; {DateTime.Now.Year} - Rotativa Asp.net Core"));
            Assert.That(html, Does.Contain("An error occurred while processing your request."));
            Assert.That(html, Does.Match("<strong>Request Id:</strong> <code>.+</code>"));
        }
    }

    [Test]
    [Description("Verifies that the page has no request id when the request does not have one.")]
    public async Task Error_WithoutRequestId_ShouldReturnPageWithoutRequestId()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Program>();
        await using var factoryWithoutId = factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddTransient<IStartupFilter, RemoveRequestIdStartupFilter>()));
        using var client = factoryWithoutId.CreateClient();

        //Act
        var html = await client.GetStringAsync("/Error/Error");

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("An error occurred while processing your request."));
            Assert.That(html, Does.Not.Contain("Request Id:"));
        }
    }

    [Test]
    [Description("Verifies that the error page is never stored in a cache, because it has the id of one request.")]
    public async Task Error_AnyRequest_ShouldNotBeStoredInCache()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        //Act
        using var response = await client.GetAsync("/Error/Error");

        //Assert
        Assert.That(response.Headers.CacheControl.NoStore, Is.True);
    }
}

//==================================================================================================================================
//=========================================================    Helpers     =========================================================
//==================================================================================================================================

file class RemoveRequestIdStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            app.Use((context, nextMiddleware) =>
            {
                Activity.Current = null;
                context.TraceIdentifier = string.Empty;
                return nextMiddleware(context);
            });

            next(app);
        };
    }
}
