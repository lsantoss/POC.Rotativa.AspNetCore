using POC.Rotativa.AspNetCore.Models.Error;

namespace POC.Rotativa.AspNetCore.Test.Unit.Models.Error;

[TestFixture]
[TestOf(typeof(ErrorViewModel))]
[Category("Unit")]
internal class ErrorViewModelTest
{
    [Test]
    [Description("Verifies that a new model has no request id.")]
    public void Constructor_WithoutParameters_ShouldSetDefaultValues()
    {
        //Act
        var model = new ErrorViewModel();

        //Assert
        Assert.That(model.RequestId, Is.Null);
    }

    [Test]
    [Description("Verifies that the request id is not shown when it is null or empty.")]
    [TestCaseSource(typeof(ErrorViewModelTestCaseSource), nameof(ErrorViewModelTestCaseSource.ShowRequestId_NullOrEmptyRequestId_ShouldReturnFalse))]
    public void ShowRequestId_NullOrEmptyRequestId_ShouldReturnFalse(string requestId)
    {
        //Arrange
        var model = new ErrorViewModel { RequestId = requestId };

        //Act
        var showRequestId = model.ShowRequestId;

        //Assert
        Assert.That(showRequestId, Is.False);
    }

    [Test]
    [Description("Verifies that the request id is shown when it has any character.")]
    [TestCaseSource(typeof(ErrorViewModelTestCaseSource), nameof(ErrorViewModelTestCaseSource.ShowRequestId_FilledRequestId_ShouldReturnTrue))]
    public void ShowRequestId_FilledRequestId_ShouldReturnTrue(string requestId)
    {
        //Arrange
        var model = new ErrorViewModel { RequestId = requestId };

        //Act
        var showRequestId = model.ShowRequestId;

        //Assert
        Assert.That(showRequestId, Is.True);
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class ErrorViewModelTestCaseSource
{
    public static readonly object[] ShowRequestId_NullOrEmptyRequestId_ShouldReturnFalse =
    [
        new object[] { null },
        new object[] { string.Empty }
    ];

    public static readonly object[] ShowRequestId_FilledRequestId_ShouldReturnTrue =
    [
        new object[] { " " },
        new object[] { "request-1" }
    ];
}
