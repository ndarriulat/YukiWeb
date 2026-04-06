using System.Text.Json;
using Xunit;
using YukiWeb.Models;

namespace YukiWeb.Tests;

public class ContentDeserializationTests
{
    private static readonly SiteContent Content = LoadContent();

    private static SiteContent LoadContent()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "content.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<SiteContent>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("Failed to deserialize content.json");
    }

    [Fact]
    public void Meta_HasRequiredFields()
    {
        Assert.NotEmpty(Content.Meta.Title);
        Assert.NotEmpty(Content.Meta.Description);
        Assert.NotEmpty(Content.Meta.OgTitle);
        Assert.NotEmpty(Content.Meta.OgDescription);
    }

    [Fact]
    public void Nav_HasBrandAndSixLinks()
    {
        Assert.NotEmpty(Content.Nav.Brand);
        Assert.Equal(6, Content.Nav.Links.Count);
        Assert.All(Content.Nav.Links, l => Assert.NotEmpty(l.Label));
        Assert.All(Content.Nav.Links, l => Assert.NotEmpty(l.Href));
    }

    [Fact]
    public void Hero_HasHeadlineAndThreeCtas()
    {
        Assert.NotEmpty(Content.Hero.Headline);
        Assert.NotEmpty(Content.Hero.Subheadline);
        Assert.NotEmpty(Content.Hero.PrimaryCta.Label);
        Assert.NotEmpty(Content.Hero.SecondaryCta.Label);
        Assert.NotEmpty(Content.Hero.TertiaryCta.Label);
    }

    [Fact]
    public void WhyYuki_HasFourPoints()
    {
        Assert.NotEmpty(Content.WhyYuki.Headline);
        Assert.Equal(4, Content.WhyYuki.Points.Count);
        Assert.All(Content.WhyYuki.Points, p => Assert.NotEmpty(p.Heading));
        Assert.All(Content.WhyYuki.Points, p => Assert.NotEmpty(p.Body));
    }

    [Fact]
    public void Summary_HasFourPillars()
    {
        Assert.NotEmpty(Content.Summary.Headline);
        Assert.Equal(4, Content.Summary.Pillars.Count);
        Assert.All(Content.Summary.Pillars, p => Assert.NotEmpty(p.Heading));
        Assert.All(Content.Summary.Pillars, p => Assert.NotEmpty(p.Body));
    }

    [Fact]
    public void Video_HasHeadlineAndThreePoints()
    {
        Assert.NotEmpty(Content.Video.Headline);
        Assert.Equal(3, Content.Video.Points.Count);
        Assert.All(Content.Video.Points, p => Assert.NotEmpty(p));
        // EmbedUrl is intentionally null while video is pending
        Assert.Null(Content.Video.EmbedUrl);
    }

    [Fact]
    public void Experience_HasFourItems_WithRequiredFields()
    {
        Assert.Equal(4, Content.Experience.Count);
        Assert.All(Content.Experience, e =>
        {
            Assert.NotEmpty(e.Role);
            Assert.NotEmpty(e.Company);
            Assert.NotEmpty(e.Period);
            Assert.NotEmpty(e.Summary);
            Assert.NotEmpty(e.RelevanceToYuki);
        });
    }

    [Fact]
    public void Experience_FirstItem_Is5MinsAi()
    {
        var first = Content.Experience[0];
        Assert.Equal("5Mins.ai", first.Company);
        Assert.NotEmpty(first.Technical);
        Assert.NotEmpty(first.Leadership);
    }

    [Fact]
    public void Experience_VismaItem_HasNoEmptyTechnicalEntries()
    {
        var visma = Content.Experience.Single(e => e.Company == "Visma Nmbrs");
        Assert.All(visma.Technical, t => Assert.NotEmpty(t));
        Assert.All(visma.Leadership, l => Assert.NotEmpty(l));
    }

    [Fact]
    public void Leadership_HasSixBehaviors()
    {
        Assert.NotEmpty(Content.Leadership.Headline);
        Assert.NotEmpty(Content.Leadership.Intro);
        Assert.NotEmpty(Content.Leadership.Closing);
        Assert.Equal(6, Content.Leadership.Behaviors.Count);
        Assert.All(Content.Leadership.Behaviors, b =>
        {
            Assert.NotEmpty(b.Heading);
            Assert.NotEmpty(b.Body);
        });
    }

    [Fact]
    public void Cv_HasRequiredFields()
    {
        Assert.NotEmpty(Content.Cv.Headline);
        Assert.NotEmpty(Content.Cv.Body);
        Assert.NotEmpty(Content.Cv.FileName);
        Assert.NotEmpty(Content.Cv.ButtonLabel);
    }

    [Fact]
    public void Contact_HasEmailAndSocialLinks()
    {
        Assert.NotEmpty(Content.Contact.Email);
        Assert.NotEmpty(Content.Contact.LinkedIn);
        Assert.NotEmpty(Content.Contact.GitHub);
        Assert.NotEmpty(Content.Contact.Note);
    }
}
