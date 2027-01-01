using Microsoft.AspNetCore.Builder;
using POC.Rotativa.AspNetCore.Controllers.Customer;
using POC.Rotativa.AspNetCore.Models.Customer;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;

namespace POC.Rotativa.AspNetCore.Test.Unit.Controllers.Customer;

[TestFixture]
[TestOf(typeof(CustomerController))]
[Category("Unit")]
internal class CustomerControllerTest
{
    [Test]
    [Description("Verifies that the list of customers is converted from its view to a PDF.")]
    public void Index_AnyRequest_ShouldReturnViewAsPdf()
    {
        //Arrange
        using var controller = CreateController();

        //Act
        var result = controller.Index();

        //Assert
        Assert.That(result, Is.TypeOf<ViewAsPdf>().With.Property(nameof(ViewAsPdf.ViewName)).EqualTo("Index"));
    }

    [Test]
    [Description("Verifies that the styles and images are read from the disk, and not from the address of the request.")]
    public void Index_AnyRequest_ShouldReadLocalFiles()
    {
        //Arrange
        using var controller = CreateController();

        //Act
        var result = (ViewAsPdf)controller.Index();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.SetBaseUrl, Is.False);
            Assert.That(result.GetConvertOptions(), Does.Contain("--enable-local-file-access"));
        }
    }

    [Test]
    [Description("Verifies that the address of the footer has no spaces, which would separate it into two options of wkhtmltopdf.")]
    public void Index_FolderWithSpaces_ShouldEscapeAddressOfFooter()
    {
        //Arrange
        using var controller = CreateController();

        //Act
        var result = (ViewAsPdf)controller.Index();

        //Assert
        Assert.That(result.GetConvertOptions(), Does.Match(@"--footer-html file:///\S+/web%20root/html/report-footer\.html "));
    }

    [Test]
    [Description("Verifies that the PDF has a name to be saved, and that the browser displays it instead of downloading it.")]
    public void Index_AnyRequest_ShouldReturnNamedPdf()
    {
        //Arrange
        using var controller = CreateController();

        //Act
        var result = (ViewAsPdf)controller.Index();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.FileName, Is.EqualTo("customer-list.pdf"));
            Assert.That(result.ContentDisposition, Is.EqualTo(ContentDisposition.Inline));
        }
    }

    [Test]
    [Description("Verifies that the report has all the customers, with all the fields filled.")]
    public void Index_AnyRequest_ShouldReturnFilledCustomers()
    {
        //Arrange
        using var controller = CreateController();

        //Act
        var result = (ViewAsPdf)controller.Index();

        //Assert
        var customers = (IEnumerable<CustomerViewModel>)result.Model;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customers.Count(), Is.EqualTo(8));
            Assert.That(customers.Select(x => x.Cpf), Is.Unique.And.All.Match(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$"));
            Assert.That(customers.Select(x => x.Name), Has.All.Not.Empty);
            Assert.That(customers.Select(x => x.Gender), Has.All.AnyOf("Male", "Female"));
            Assert.That(customers.Select(x => x.Age), Has.All.Positive);
            Assert.That(customers.Select(x => x.Telephone), Has.All.Not.Empty);
        }
    }

    private static CustomerController CreateController()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { WebRootPath = "web root" });
        return new CustomerController(builder.Environment);
    }
}
