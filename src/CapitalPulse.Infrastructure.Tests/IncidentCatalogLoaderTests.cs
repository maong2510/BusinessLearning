using CapitalPulse.Sim.Domain.Street;
using CapitalPulse.Sim.Infrastructure.Config;
using CapitalPulse.Sim.Tests.Support;

namespace CapitalPulse.Infrastructure.Tests;

/// <summary>VS1.5 (04 Sec 20.7): <c>config/streets/incidents.json</c> + loader: INC-01 bat, INC-04 la bo phun loi TAT o ban phat hanh; "chan nap" thieu LO/he qua/bac mo khoa => ep tat; cong CI release.</summary>
public class IncidentCatalogLoaderTests
{
    private static string Path_ => System.IO.Path.Combine(RepoPaths.ConfigDir(), "streets", "incidents.json");

    [Fact]
    public void ShippedFile_LoadsToTheReleaseCatalog_Inc01Active_Inc04FaultInjectorOff_AssertReleaseSafe()
    {
        var res = IncidentCatalogJsonLoader.LoadFromFile(Path_);
        Assert.Empty(res.Warnings);
        res.Catalog.AssertReleaseSafe();
        var a = res.Catalog; var b = IncidentCatalog.Release;
        Assert.True(a.IsActive(1)); Assert.False(a.IsActive(4));
        foreach (int n in new[] { 1, 4 })
        {
            var x = a.Find(n)!; var y = b.Find(n)!;
            Assert.Equal(y.DefCode, x.DefCode); Assert.Equal(y.Scope, x.Scope); Assert.Equal(y.Enabled, x.Enabled); Assert.Equal(y.FaultInjector, x.FaultInjector);
            Assert.Equal(y.Trigger, x.Trigger); Assert.Equal(y.ResponseWindowTicks, x.ResponseWindowTicks); Assert.Equal(y.PpmPerTick, x.PpmPerTick); Assert.Equal(y.CooldownTicks, x.CooldownTicks);
            Assert.Equal(y.DurationTicks, x.DurationTicks); Assert.Equal(y.ArrivalMultiplierBps, x.ArrivalMultiplierBps); Assert.Equal(y.UnlockTier, x.UnlockTier);
            Assert.Equal(y.ApprovedLoIds, x.ApprovedLoIds); Assert.Equal(y.DefaultResponse, x.DefaultResponse);
        }
        Assert.True(a.Find(4)!.FaultInjector);
    }

    [Fact]
    public void MissingLoApprovalOrConsequences_ForcesDisabled_WithWarning_NotAnError()
    {
        string json = File.ReadAllText(Path_).Replace("\"approvedLoIds\": [\"LO-85\"]", "\"approvedLoIds\": []");
        var res = IncidentCatalogJsonLoader.LoadFromJson(json);
        Assert.Single(res.Warnings);
        Assert.Contains("INC-01", res.Warnings[0]);
        Assert.False(res.Catalog.Find(1)!.Enabled);                       // ep enabled=false khi nap
        Assert.False(res.Catalog.IsActive(1));
        res.Catalog.AssertReleaseSafe();                                  // da ep tat nen van "an toan"

        string noTier = File.ReadAllText(Path_).Replace("\"unlockTier\": \"U1\"", "\"unlockTier\": \"\"");
        Assert.Single(IncidentCatalogJsonLoader.LoadFromJson(noTier).Warnings);
        string noCons = File.ReadAllText(Path_).Replace("\"consequenceKinds\": [\"CmLoss\", \"Journal\"]", "\"consequenceKinds\": []");
        Assert.Single(IncidentCatalogJsonLoader.LoadFromJson(noCons).Warnings);   // INC-04 da tat nen khong canh bao; chi INC-01 bi ep tat
    }

    [Fact]
    public void FaultInjectorEnabledInReleaseConfig_FailsTheCiGate()
    {
        string json = File.ReadAllText(Path_).Replace("\"enabled\": false, \"faultInjector\": true", "\"enabled\": true, \"faultInjector\": true");
        var res = IncidentCatalogJsonLoader.LoadFromJson(json);
        Assert.True(res.Catalog.Find(4)!.Enabled);
        Assert.Throws<InvalidOperationException>(() => res.Catalog.AssertReleaseSafe());   // DEC-147: bo phun loi bat trong ban phat hanh => CI release fail
    }

    [Theory]
    [InlineData("{ \"schemaVersion\": 2, \"incidents\": [] }", "schemaVersion")]
    [InlineData("{ \"schemaVersion\": 1 }", "incidents")]
    [InlineData("not json", "JSON khong hop le")]
    public void InvalidRoot_Rejected(string json, string expected)
    {
        var ex = Assert.Throws<IncidentConfigException>(() => IncidentCatalogJsonLoader.LoadFromJson(json));
        Assert.Contains(expected, ex.Message);
    }

    [Fact]
    public void BadDefinitions_AreRejected_WithClearMessages()
    {
        string good = File.ReadAllText(Path_);
        Assert.Contains("code phai la", Assert.Throws<IncidentConfigException>(() => IncidentCatalogJsonLoader.LoadFromJson(good.Replace("\"code\": \"INC-01\"", "\"code\": \"INC-77\""))).Message);
        Assert.Contains("DO_NOTHING", Assert.Throws<IncidentConfigException>(() => IncidentCatalogJsonLoader.LoadFromJson(good.Replace("\"responseWindowTicks\": 30, \"defaultResponse\": \"DO_NOTHING\"", "\"responseWindowTicks\": 30, \"defaultResponse\": \"ADD_STAFF\""))).Message);
        Assert.Contains("cooldownTicks", Assert.Throws<IncidentConfigException>(() => IncidentCatalogJsonLoader.LoadFromJson(good.Replace("\"cooldownTicks\": 120", "\"cooldownTicks\": 60"))).Message);
        Assert.Contains("bi lap", Assert.Throws<IncidentConfigException>(() => IncidentCatalogJsonLoader.LoadFromJson(good.Replace("\"code\": \"INC-04\"", "\"code\": \"INC-01\""))).Message);
    }
}
