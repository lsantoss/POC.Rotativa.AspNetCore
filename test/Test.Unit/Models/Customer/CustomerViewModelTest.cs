using POC.Rotativa.AspNetCore.Models.Customer;

namespace POC.Rotativa.AspNetCore.Test.Unit.Models.Customer;

[TestFixture]
[TestOf(typeof(CustomerViewModel))]
[Category("Unit")]
internal class CustomerViewModelTest
{
    [Test]
    [Description("Verifies that a new customer has the default values.")]
    public void Constructor_WithoutParameters_ShouldSetDefaultValues()
    {
        //Act
        var customer = new CustomerViewModel();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customer.Cpf, Is.Null);
            Assert.That(customer.Name, Is.Null);
            Assert.That(customer.Gender, Is.Null);
            Assert.That(customer.Age, Is.Zero);
            Assert.That(customer.Telephone, Is.Null);
        }
    }

    [Test]
    [Description("Verifies that a customer keeps the values of its fields.")]
    public void Constructor_WithValues_ShouldSetValues()
    {
        //Act
        var customer = new CustomerViewModel { Cpf = "111.222.333-44", Name = "Name", Gender = "Female", Age = 30, Telephone = "1234-5678" };

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customer.Cpf, Is.EqualTo("111.222.333-44"));
            Assert.That(customer.Name, Is.EqualTo("Name"));
            Assert.That(customer.Gender, Is.EqualTo("Female"));
            Assert.That(customer.Age, Is.EqualTo(30));
            Assert.That(customer.Telephone, Is.EqualTo("1234-5678"));
        }
    }
}
