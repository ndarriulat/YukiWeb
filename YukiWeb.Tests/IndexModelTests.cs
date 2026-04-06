using Xunit;
using YukiWeb.Models;
using YukiWeb.Pages;

namespace YukiWeb.Tests;

public class IndexModelTests
{
    private static SiteContent BuildMinimalContent() => new(
        Meta: new("Title", "Desc", "OgTitle", "OgDesc"),
        Nav: new("Brand", []),
        Hero: new("Headline", "Sub", new("Watch", "#video"), new("CV", "#cv"), new("Exp", "#exp")),
        WhyYuki: new("Why", "Intro", []),
        Summary: new("Summary", "Lead", []),
        Video: new("Video", null, "Coming soon", []),
        Experience: [],
        Leadership: new("Leadership", "Intro", [], "Closing"),
        Recommendations: new("Recommendations", []),
        Cv: new("CV", "Body", "file.pdf", "Download"),
        Contact: new("Contact", "Body", "a@b.com", "linkedin.com", "github.com", "Note")
    );

    [Fact]
    public void Site_IsSetFromConstructorArgument()
    {
        var content = BuildMinimalContent();
        var model = new IndexModel(content);
        Assert.Same(content, model.Site);
    }

    [Fact]
    public void OnGet_DoesNotThrow()
    {
        var model = new IndexModel(BuildMinimalContent());
        var ex = Record.Exception(() => model.OnGet());
        Assert.Null(ex);
    }

    [Fact]
    public void Site_ReflectsContentValues()
    {
        var content = BuildMinimalContent();
        var model = new IndexModel(content);
        Assert.Equal("Title", model.Site.Meta.Title);
        Assert.Equal("Brand", model.Site.Nav.Brand);
    }
}
