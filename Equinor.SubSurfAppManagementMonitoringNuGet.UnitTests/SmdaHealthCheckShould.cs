using Equinor.SubSurfAppManagementMonitoringNuGet.Authentication;
using Equinor.SubSurfAppManagementMonitoringNuGet.HealthServices.smda;
using Equinor.SubSurfAppManagementMonitoringNuGet.HttpClients;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Equinor.SubSurfAppManagementMonitoringNuGet.UnitTests;

public class SmdaHealthCheckShould
{
    [TestCase(null, typeof(ArgumentNullException))]
    [TestCase("", typeof(ArgumentException))]
    [TestCase(" \t", typeof(ArgumentException))]
    public void RejectInvalidRequestPath(string? requestPath, Type exceptionType)
    {
        var exception = (ArgumentException)Assert.Throws(exceptionType, () =>
            CreateHealthCheck(requestPath!, "resource-id"))!;

        Assert.That(exception.ParamName, Is.EqualTo("requestPath"));
        Assert.That(exception.Message, Does.StartWith("RequestPath is required"));
    }

    [TestCase(null, typeof(ArgumentNullException))]
    [TestCase("", typeof(ArgumentException))]
    [TestCase(" \t", typeof(ArgumentException))]
    public void RejectInvalidResourceId(string? resourceId, Type exceptionType)
    {
        var exception = (ArgumentException)Assert.Throws(exceptionType, () =>
            CreateHealthCheck("/health", resourceId!))!;

        Assert.That(exception.ParamName, Is.EqualTo("resourceId"));
        Assert.That(exception.Message, Does.StartWith("ResourceId is required"));
    }

    [Test]
    public void AcceptValidRequestPathAndResourceId()
    {
        Assert.DoesNotThrow(() => CreateHealthCheck("/health", "resource-id"));
    }

    private static SmdaHealthCheck CreateHealthCheck(string requestPath, string resourceId) =>
        new(Mock.Of<ISmdaClient>(), Mock.Of<IAccessTokenService>(), requestPath, resourceId,
            NullLogger<SmdaHealthCheck>.Instance);
}
