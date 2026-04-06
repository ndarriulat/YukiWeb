namespace YukiWeb.Models;

// Type definitions only. All content lives in content.json.

public record SiteContent(
    MetaContent Meta,
    NavContent Nav,
    HeroContent Hero,
    WhyYukiContent WhyYuki,
    SummaryContent Summary,
    VideoContent Video,
    List<ExperienceItem> Experience,
    LeadershipContent Leadership,
    RecommendationsContent Recommendations,
    CvContent Cv,
    ContactContent Contact
);

public record MetaContent(string Title, string Description, string OgTitle, string OgDescription);

public record NavContent(string Brand, List<NavLink> Links);
public record NavLink(string Label, string Href);

public record HeroContent(string Headline, string Subheadline, CtaLink PrimaryCta, CtaLink SecondaryCta, CtaLink TertiaryCta);
public record CtaLink(string Label, string Href);

public record WhyYukiContent(string Headline, string Intro, List<WhyPoint> Points);
public record WhyPoint(string Icon, string Heading, string Body);

public record SummaryContent(string Headline, string Lead, List<Pillar> Pillars);
public record Pillar(string Heading, string Body);

public record VideoContent(string Headline, string? EmbedUrl, string PlaceholderLabel, List<string> Points);

public record ExperienceItem(
    string Role,
    string Company,
    string Period,
    string Summary,
    List<string> Technical,
    List<string> Leadership,
    string RelevanceToYuki
);

public record LeadershipContent(string Headline, string Intro, List<LeadershipBehavior> Behaviors, string Closing);
public record LeadershipBehavior(string Heading, string Body);

public record RecommendationsContent(string Headline, List<Recommendation> Items);
public record Recommendation(string Role, string Relationship, string Quote, string? QuoteTranslation = null);

public record CvContent(string Headline, string Body, string FileName, string ButtonLabel);

public record ContactContent(string Headline, string Body, string Email, string LinkedIn, string GitHub, string Note);
