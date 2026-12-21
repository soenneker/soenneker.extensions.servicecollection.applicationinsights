using System;
using Microsoft.Extensions.Configuration;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.ServiceCollection.ApplicationInsights.Tests;

public sealed class ServiceCollectionApplicationInsightsExtensionTests : UnitTest
{
    [Test]
    public void MissingAndDisabledFlagsSkipRegistration()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        ServiceCollectionApplicationInsightsExtension.AddApplicationInsights(null!, config);
        config["Azure:AppInsights:Enable"] = " false ";
        ServiceCollectionApplicationInsightsExtension.AddApplicationInsights(null!, config);
    }

    [Test]
    public void InvalidFlagRetainsConfigurationError()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["Azure:AppInsights:Enable"] = "invalid";
        Assert.Throws<InvalidOperationException>(() => ServiceCollectionApplicationInsightsExtension.AddApplicationInsights(null!, config));
    }
}
