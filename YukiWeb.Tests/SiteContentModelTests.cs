using Xunit;
using YukiWeb.Models;

namespace YukiWeb.Tests;

public class SiteContentModelTests
{
    [Fact]
    public void NavLink_RecordEquality()
    {
        var a = new NavLink("Experience", "#experience");
        var b = new NavLink("Experience", "#experience");
        Assert.Equal(a, b);
    }

    [Fact]
    public void NavLink_RecordInequality_WhenLabelDiffers()
    {
        var a = new NavLink("Experience", "#experience");
        var b = new NavLink("Leadership", "#experience");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void CtaLink_StoresLabelAndHref()
    {
        var cta = new CtaLink("Download CV", "#cv");
        Assert.Equal("Download CV", cta.Label);
        Assert.Equal("#cv", cta.Href);
    }

    [Fact]
    public void WhyPoint_StoresAllProperties()
    {
        var point = new WhyPoint("🏢", "Heading", "Body text");
        Assert.Equal("🏢", point.Icon);
        Assert.Equal("Heading", point.Heading);
        Assert.Equal("Body text", point.Body);
    }

    [Fact]
    public void Pillar_StoresHeadingAndBody()
    {
        var pillar = new Pillar("Engineering depth", "Ten years of .NET");
        Assert.Equal("Engineering depth", pillar.Heading);
        Assert.Equal("Ten years of .NET", pillar.Body);
    }

    [Fact]
    public void ExperienceItem_StoresAllFields()
    {
        var item = new ExperienceItem(
            Role: "Developer",
            Company: "Acme",
            Period: "2020–2024",
            Summary: "Built things",
            Technical: ["C# microservices"],
            Leadership: ["Mentored developers"],
            RelevanceToYuki: "Direct SaaS experience"
        );

        Assert.Equal("Developer", item.Role);
        Assert.Equal("Acme", item.Company);
        Assert.Single(item.Technical);
        Assert.Single(item.Leadership);
        Assert.Equal("C# microservices", item.Technical[0]);
    }

    [Fact]
    public void ExperienceItem_AllowsEmptyLeadershipList()
    {
        var item = new ExperienceItem(
            "QA Engineer", "Abstracta", "2014–2016", "Automated tests",
            ["Java/Selenium"], [], "Foundation in quality"
        );
        Assert.Empty(item.Leadership);
    }

    [Fact]
    public void VideoContent_AllowsNullEmbedUrl()
    {
        var video = new VideoContent("Headline", null, "Coming soon", ["Point 1", "Point 2"]);
        Assert.Null(video.EmbedUrl);
        Assert.Equal(2, video.Points.Count);
    }

    [Fact]
    public void LeadershipBehavior_StoresHeadingAndBody()
    {
        var behavior = new LeadershipBehavior("Mentoring", "Regular 1:1s with developers");
        Assert.Equal("Mentoring", behavior.Heading);
        Assert.Equal("Regular 1:1s with developers", behavior.Body);
    }

    [Fact]
    public void MetaContent_RecordEquality()
    {
        var a = new MetaContent("Title", "Desc", "OgTitle", "OgDesc");
        var b = new MetaContent("Title", "Desc", "OgTitle", "OgDesc");
        Assert.Equal(a, b);
    }
}
