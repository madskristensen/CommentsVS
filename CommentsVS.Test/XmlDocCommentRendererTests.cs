using CommentsVS.Services;
using static CommentsVS.Services.RenderedSegment;

namespace CommentsVS.Test;

[TestClass]
public sealed class XmlDocCommentRendererTests
{
    private const string NoSummaryPlaceholder = "(No summary provided)";

    #region Markdown Bold Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithBold_DoubleAsterisk_CreatesBoldSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is **bold** text");

        Assert.HasCount(3, segments, "Expected 3 segments: before, bold, after");
        Assert.AreEqual("This is ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("bold", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Bold, segments[1].Type);
        Assert.AreEqual(" text", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithBold_DoubleUnderscore_CreatesBoldSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is __bold__ text");

        Assert.HasCount(3, segments, "Expected 3 segments: before, bold, after");
        Assert.AreEqual("This is ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("bold", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Bold, segments[1].Type);
        Assert.AreEqual(" text", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    #endregion

    #region Markdown Italic Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithItalic_SingleAsterisk_CreatesItalicSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is *italic* text");

        Assert.HasCount(3, segments, "Expected 3 segments: before, italic, after");
        Assert.AreEqual("This is ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("italic", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Italic, segments[1].Type);
        Assert.AreEqual(" text", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithItalic_InSentence_CreatesItalicSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Represents a user with *basic* contact information.");

        RenderedSegment italicSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Italic);
        Assert.IsNotNull(italicSegment, "Expected an italic segment for *basic*");
        Assert.AreEqual("basic", italicSegment.Text);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithItalic_ReturnsItalicSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("with *basic* contact");

        Assert.HasCount(3, segments, "Expected 3 segments: before, italic, after");
        Assert.AreEqual("with ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("basic", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Italic, segments[1].Type);
        Assert.AreEqual(" contact", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithItalic_SingleUnderscore_CreatesItalicSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is _italic_ text");

        Assert.HasCount(3, segments, "Expected 3 segments: before, italic, after");
        Assert.AreEqual("This is ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("italic", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Italic, segments[1].Type);
        Assert.AreEqual(" text", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    #endregion

    #region Markdown Code Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithInlineCode_CreatesCodeSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Use the `GetValue` method");

        Assert.HasCount(3, segments, "Expected 3 segments: before, code, after");
        Assert.AreEqual("Use the ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("GetValue", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Code, segments[1].Type);
        Assert.AreEqual(" method", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_BoldInsideCode_CodeTakesPrecedence()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Use `**not bold**` for emphasis");

        RenderedSegment codeSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Code);
        Assert.IsNotNull(codeSegment, "Expected a code segment");
        Assert.AreEqual("**not bold**", codeSegment.Text);

        RenderedSegment boldSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Bold);
        Assert.IsNull(boldSegment, "Should not have a bold segment when ** is inside code");
    }

    #endregion

    #region Markdown Strikethrough Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithStrikethrough_CreatesStrikethroughSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is ~~removed~~ text");

        Assert.HasCount(3, segments, "Expected 3 segments: before, strikethrough, after");
        Assert.AreEqual("This is ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("removed", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Strikethrough, segments[1].Type);
        Assert.AreEqual(" text", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    #endregion

    #region Multiple Markdown Formats Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithMultipleFormats_CreatesCorrectSegments()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is **bold** and *italic* and `code`");

        RenderedSegment boldSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Bold);
        RenderedSegment italicSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Italic);
        RenderedSegment codeSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Code);

        Assert.IsNotNull(boldSegment, "Expected a bold segment");
        Assert.AreEqual("bold", boldSegment.Text);

        Assert.IsNotNull(italicSegment, "Expected an italic segment");
        Assert.AreEqual("italic", italicSegment.Text);

        Assert.IsNotNull(codeSegment, "Expected a code segment");
        Assert.AreEqual("code", codeSegment.Text);
    }

    #endregion

    #region Plain Text Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithNoMarkdown_CreatesTextSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("This is plain text");

        Assert.HasCount(1, segments);
        Assert.AreEqual("This is plain text", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithEmptyString_ReturnsEmptyList()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("");

        Assert.IsEmpty(segments);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithNull_ReturnsEmptyList()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText(null!);

        Assert.IsEmpty(segments);
    }

    #endregion

    #region Markdown Link Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithLink_CreatesLinkSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("See the [API docs](https://example.com/api) for details");

        Assert.HasCount(3, segments, "Expected 3 segments: before, link, after");
        Assert.AreEqual("See the ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("API docs", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Link, segments[1].Type);
        Assert.AreEqual("https://example.com/api", segments[1].LinkTarget);
        Assert.AreEqual(" for details", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithAutoLink_CreatesLinkSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Visit <https://example.com> for more info");

        Assert.HasCount(3, segments, "Expected 3 segments: before, link, after");
        Assert.AreEqual("Visit ", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[0].Type);
        Assert.AreEqual("https://example.com", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Link, segments[1].Type);
        Assert.AreEqual("https://example.com", segments[1].LinkTarget);
        Assert.AreEqual(" for more info", segments[2].Text);
        Assert.AreEqual(RenderedSegmentType.Text, segments[2].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithLinkInMiddle_CreatesLinkSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("See the [docs](https://example.com) here");

        RenderedSegment linkSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Link);
        Assert.IsNotNull(linkSegment, "Expected a link segment");
        Assert.AreEqual("docs", linkSegment.Text);
        Assert.AreEqual("https://example.com", linkSegment.LinkTarget);
    }

    #endregion

    #region Edge Case Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithBoldAtStart_CreatesBoldSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("**bold** at start");

        Assert.HasCount(2, segments);
        Assert.AreEqual("bold", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Bold, segments[0].Type);
        Assert.AreEqual(" at start", segments[1].Text);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithBoldAtEnd_CreatesBoldSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("ends with **bold**");

        Assert.HasCount(2, segments);
        Assert.AreEqual("ends with ", segments[0].Text);
        Assert.AreEqual("bold", segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Bold, segments[1].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithOnlyBold_CreatesBoldSegment()
    {
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("**bold**");

        Assert.HasCount(1, segments);
        Assert.AreEqual("bold", segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Bold, segments[0].Type);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithNestedFormatting_HandlesCorrectly()
    {
        // Markdown doesn't support nested formatting like **_text_**
        // but we should handle it gracefully
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Text with **bold text** here");

        RenderedSegment boldSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Bold);
        Assert.IsNotNull(boldSegment);
        Assert.AreEqual("bold text", boldSegment.Text);
    }

    #endregion

    #region Issue Reference Tests

    [TestMethod]
    public void ProcessMarkdownInText_WithIssueReference_WithoutRepoInfo_TreatsAsPlainText()
    {
        // Without repo info, issue references should be treated as plain text
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("See issue #123 for details");

        // All should be plain text since no repo info provided
        Assert.IsTrue(segments.All(s => s.Type == RenderedSegmentType.Text), "Without repo info, issue refs should be plain text");
        var joined = string.Join("", segments.Select(s => s.Text));
        Assert.Contains("#123", joined, "Original text should be preserved");
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithIssueReference_WithRepoInfo_CreatesIssueReferenceSegment()
    {
        // Create a mock repo info for GitHub
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "testowner", "testrepo", "https://github.com");

        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("See issue #123 for details", repoInfo);

        RenderedSegment issueSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.IssueReference);
        Assert.IsNotNull(issueSegment, "Should have an IssueReference segment");
        Assert.AreEqual("#123", issueSegment.Text, "Issue reference text should be preserved");
        Assert.AreEqual("https://github.com/testowner/testrepo/issues/123", issueSegment.LinkTarget, "Should have correct issue URL");
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithIssueReference_AtStartOfText_CreatesIssueReferenceSegment()
    {
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("#42 is the issue", repoInfo);

        RenderedSegment issueSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.IssueReference);
        Assert.IsNotNull(issueSegment, "Should have an IssueReference segment");
        Assert.AreEqual("#42", issueSegment.Text);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithIssueReference_AfterParenthesis_CreatesIssueReferenceSegment()
    {
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Fixed bug (#99)", repoInfo);

        RenderedSegment issueSegment = segments.FirstOrDefault(s => s.Type == RenderedSegmentType.IssueReference);
        Assert.IsNotNull(issueSegment, "Should have an IssueReference segment");
        Assert.AreEqual("#99", issueSegment.Text);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithMultipleIssueReferences_CreatesMultipleSegments()
    {
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("See #10 and #20", repoInfo);

        List<RenderedSegment> issueSegments = [.. segments.Where(s => s.Type == RenderedSegmentType.IssueReference)];
        Assert.HasCount(2, issueSegments, "Should have two IssueReference segments");
        Assert.AreEqual("#10", issueSegments[0].Text);
        Assert.AreEqual("#20", issueSegments[1].Text);
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithIssueReferenceAndMarkdown_HandlesBoth()
    {
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Fix for **bug** #123", repoInfo);

        Assert.IsTrue(segments.Any(s => s.Type == RenderedSegmentType.Bold), "Should have bold segment");
        Assert.IsTrue(segments.Any(s => s.Type == RenderedSegmentType.IssueReference), "Should have issue reference segment");
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithHashtagInCode_NotTreatedAsIssueReference()
    {
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        // Code blocks have higher priority than issue references
        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText("Use `#123` in code", repoInfo);

        // The #123 inside code should not be an issue reference
        Assert.IsFalse(segments.Any(s => s.Type == RenderedSegmentType.IssueReference && s.Text == "#123"),
            "Issue refs inside code blocks should not be converted");
    }

    [TestMethod]
    public void ProcessMarkdownInText_WithIssueLinkAndCode_CreatesDistinctSegmentTypes()
    {
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        List<RenderedSegment> segments = XmlDocCommentRenderer.ProcessMarkdownInText(
            "Track #42 in [docs](https://example.com) with `#literal`",
            repoInfo);

        Assert.IsTrue(segments.Any(s => s.Type == RenderedSegmentType.IssueReference && s.Text == "#42"));
        Assert.IsTrue(segments.Any(s => s.Type == RenderedSegmentType.Link && s.LinkTarget == "https://example.com"));
        Assert.IsTrue(segments.Any(s => s.Type == RenderedSegmentType.Code && s.Text == "#literal"));
    }

    [TestMethod]
    public void RenderXmlContent_WithSummaryContainingIssueAndCode_RendersBothSegments()
    {
        var xml = "<summary>Fix #7 using <c>Apply()</c>.</summary>";
        var repoInfo = new GitRepositoryInfo(GitHostingProvider.GitHub, "owner", "repo", "https://github.com");

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml, repoInfo);

        List<RenderedSegment> summarySegments = [.. result.Summary!.Lines.SelectMany(l => l.Segments)];
        Assert.IsTrue(summarySegments.Any(s => s.Type == RenderedSegmentType.IssueReference && s.Text == "#7"));
        Assert.IsTrue(summarySegments.Any(s => s.Type == RenderedSegmentType.Code && s.Text == "Apply()"));
    }

    #endregion

    #region Missing Summary Tests

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithoutSummary_ReturnsPlaceholder()
    {
        var xml = "<remarks>Only remarks.</remarks>";

        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(xml);

        Assert.AreEqual(NoSummaryPlaceholder, result);
    }

    [TestMethod]
    public void RenderXmlContent_WithoutSummary_AddsPlaceholderSummarySection()
    {
        var xml = "<remarks>Only remarks.</remarks>";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary, "Summary section should be created when missing.");
        Assert.IsFalse(result.Summary.IsEmpty, "Summary section should contain placeholder text.");
        Assert.IsTrue(result.Summary.Lines.SelectMany(l => l.Segments)
            .Any(s => s.Text == NoSummaryPlaceholder),
            "Summary should include the placeholder text.");
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_PlainTextOnly_ReturnsText()
    {
        // Reproduces issue #62: PowerShell '#' comments produce a block whose
        // XmlContent has no <summary> element (it's just plain text). The
        // renderer should treat that text as the summary instead of returning
        // the "(No summary provided)" placeholder.
        var xml = "---------------------------------------------------------------------------\nHelpers\n---------------------------------------------------------------------------";

        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(xml);

        Assert.AreNotEqual(NoSummaryPlaceholder, result, "Plain-text comments should not be rendered as the no-summary placeholder.");
        Assert.Contains("Helpers", result, $"Expected the rendered summary to contain the comment text. Got: '{result}'.");
    }

    [TestMethod]
    public void RenderXmlContent_PlainTextOnly_DoesNotAddPlaceholder()
    {
        var xml = "---------------------------------------------------------------------------\nHelpers\n---------------------------------------------------------------------------";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary, "Summary section should be present.");
        Assert.IsFalse(result.Summary.Lines.SelectMany(l => l.Segments).Any(s => s.Text == NoSummaryPlaceholder),
            "Plain-text comments should not produce the no-summary placeholder.");
        Assert.IsTrue(result.Summary.Lines.SelectMany(l => l.Segments).Any(s => s.Text != null && s.Text.Contains("Helpers")),
            "Summary should contain the original comment text.");
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_PlainTextWithSeparatorLines_StripsSeparators()
    {
        // Issue #62: separator runs like "----" used as decorative dividers in
        // PowerShell '#' comments should not be rendered.
        var xml = "---------------------------------------------------------------------------\nHelpers\n---------------------------------------------------------------------------";

        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(xml);

        Assert.AreEqual("Helpers", result.Trim(), "Separator-only lines should be stripped from the rendered summary.");
    }

    [TestMethod]
    public void RenderXmlContent_PlainTextWithSeparatorLines_StripsSeparators()
    {
        var xml = "---------------------------------------------------------------------------\nHelpers\n---------------------------------------------------------------------------";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        var allText = string.Concat(result.Summary.Lines.SelectMany(l => l.Segments).Select(s => s.Text));
        Assert.DoesNotContain("----", allText, $"Rendered summary should not contain separator runs. Got: '{allText}'.");
        Assert.Contains("Helpers", allText, $"Rendered summary should still contain content. Got: '{allText}'.");
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithEmptySummary_ReturnsPlaceholder()
    {
        var xml = "<summary>   </summary><returns>value</returns>";

        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(xml);

        Assert.AreEqual(NoSummaryPlaceholder, result);
    }

    [TestMethod]
    public void RenderXmlContent_WithEmptySummary_AddsPlaceholderSummarySection()
    {
        var xml = "<summary>   </summary><returns>value</returns>";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary, "Summary section should exist.");
        Assert.IsFalse(result.Summary.IsEmpty, "Summary section should contain placeholder when empty.");
        Assert.IsTrue(result.Summary.Lines.SelectMany(l => l.Segments)
            .Any(s => s.Text == NoSummaryPlaceholder));
    }

    #endregion

    #region Inheritdoc Tests

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithInheritdoc_ReturnsInheritedMessage()
    {
        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml("<inheritdoc/>");

        Assert.AreEqual("(Documentation inherited)", result);
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithInheritdocAndCref_ReturnsInheritedMessageWithTypeName()
    {
        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml("<inheritdoc cref=\"IDisposable.Dispose\"/>");

        Assert.AreEqual("(Documentation inherited from Dispose)", result);
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithInheritdocFullCref_ReturnsInheritedMessageWithTypeName()
    {
        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml("<inheritdoc cref=\"T:System.IDisposable\"/>");

        Assert.AreEqual("(Documentation inherited from IDisposable)", result);
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithSeeLangword_IncludesKeywords()
    {
        // Issue #81: <see langword="..."/> was rendered as an empty string.
        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(
            "<summary>The value can be <see langword=\"true\"/>, <see langword=\"false\"/> or <see langword=\"null\"/>.</summary>");

        Assert.Contains("true", result);
        Assert.Contains("false", result);
        Assert.Contains("null", result);
    }

    [TestMethod]
    public void RenderXmlContent_WithSeeLangword_RendersAsCodeSegments()
    {
        // Issue #81: <see langword="..."/> should render (preferably as code).
        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(
            "<summary>The value can be <see langword=\"true\"/> or <see langword=\"false\"/>.</summary>");

        Assert.IsNotNull(result.Summary, "Should have a summary section");
        List<RenderedSegment> allSegments = [.. result.Summary.Lines.SelectMany(l => l.Segments)];
        Assert.IsTrue(allSegments.Any(s => s.Type == RenderedSegmentType.Code && s.Text == "true"),
            "Should render 'true' langword as a code segment");
        Assert.IsTrue(allSegments.Any(s => s.Type == RenderedSegmentType.Code && s.Text == "false"),
            "Should render 'false' langword as a code segment");
    }

    [TestMethod]
    public void RenderXmlContent_WithInheritdoc_CreatesSummarySection()
    {
        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent("<inheritdoc/>");

        Assert.IsNotNull(result.Summary, "Should have a summary section");
        Assert.IsFalse(result.Summary.IsEmpty, "Summary section should not be empty");
        Assert.IsTrue(result.Summary.Lines.Any(l => l.Segments.Any(s => s.Text.Contains("Documentation inherited"))),
            "Should contain inherited documentation message");
    }

    [TestMethod]
    public void RenderXmlContent_WithInheritdocAndCref_IncludesTypeNameInMessage()
    {
        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent("<inheritdoc cref=\"ICloneable.Clone\"/>");

        Assert.IsNotNull(result.Summary, "Should have a summary section");
        List<RenderedSegment> allSegments = [.. result.Summary.Lines.SelectMany(l => l.Segments)];
        Assert.IsTrue(allSegments.Any(s => s.Type == RenderedSegmentType.Code && s.Text == "Clone"),
            "Should have code segment with type name");
    }

    [TestMethod]
    public void RenderXmlContent_WithInheritdoc_UsesItalicForMessage()
    {
        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent("<inheritdoc/>");

        List<RenderedSegment> allSegments = [.. result.Summary.Lines.SelectMany(l => l.Segments)];
        Assert.IsTrue(allSegments.Any(s => s.Type == RenderedSegmentType.Italic),
            "Inherited documentation message should use italic styling");
    }

    #endregion

    #region Remarks with XML Tags Tests

    [TestMethod]
    public void RenderXmlContent_RemarksWithXmlTagsOnMultipleLines_PreservesLineBreaks()
    {
        // This is the exact scenario from issue #31
        var xml = """
            <summary>Test summary</summary>
            <remarks>
            Line 1 with <c>SomeType</c> reference.
            Line 2 with <c>AnotherType</c> reference.
            </remarks>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection remarksSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Remarks);
        Assert.IsNotNull(remarksSection, "Should have a remarks section");

        // Filter out blank lines to count content lines
        List<RenderedLine> contentLines = [.. remarksSection.Lines.Where(l => !l.IsBlank)];
        Assert.IsGreaterThanOrEqualTo(2, contentLines.Count, $"Expected at least 2 content lines in remarks, got {contentLines.Count}");

        // Verify both lines have code segments
        var linesWithCode = contentLines.Where(l => l.Segments.Any(s => s.Type == RenderedSegmentType.Code)).ToList();
        Assert.IsGreaterThanOrEqualTo(2, linesWithCode.Count, $"Expected at least 2 lines with code segments, got {linesWithCode.Count}");
    }

    [TestMethod]
    public void RenderXmlContent_RemarksWithMixedContent_PreservesStructure()
    {
        var xml = """
            <remarks>
            First paragraph with <c>Code1</c>.
            Second paragraph with <see cref="Type"/> reference.
            </remarks>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection remarksSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Remarks);
        Assert.IsNotNull(remarksSection, "Should have a remarks section");

        // Verify content is not collapsed to a single line
        List<RenderedLine> contentLines = [.. remarksSection.Lines.Where(l => !l.IsBlank)];
        Assert.IsGreaterThanOrEqualTo(2, contentLines.Count, $"Content should span multiple lines, got {contentLines.Count}");
    }

    [TestMethod]
    public void RenderXmlContent_RemarksWithInlineCode_RendersCodeSegments()
    {
        var xml = """
            <remarks>
            Use <c>MyMethod</c> for processing.
            </remarks>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection remarksSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Remarks);
        Assert.IsNotNull(remarksSection, "Should have a remarks section");

        List<RenderedSegment> allSegments = [.. remarksSection.Lines.SelectMany(l => l.Segments)];
        RenderedSegment codeSegment = allSegments.FirstOrDefault(s => s.Type == RenderedSegmentType.Code);
        Assert.IsNotNull(codeSegment, "Should have a code segment");
        Assert.AreEqual("MyMethod", codeSegment.Text);
    }

    [TestMethod]
    public void RenderXmlContent_SummaryWithParaTags_SeparatesParagraphsWithBlankLines()
    {
        var xml = """
            <summary>
            This is the first line of a summary.
            <para>This is the first paragraph.</para>
            <para>This is the second paragraph.</para>
            </summary>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection summary = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Summary);
        Assert.IsNotNull(summary);

        List<string> contentLines = [.. summary.Lines
            .Where(l => !l.IsBlank)
            .Select(l => string.Concat(l.Segments.Select(s => s.Text)).Trim())];

        Assert.HasCount(3, contentLines);
        Assert.AreEqual("This is the first line of a summary.", contentLines[0]);
        Assert.AreEqual("This is the first paragraph.", contentLines[1]);
        Assert.AreEqual("This is the second paragraph.", contentLines[2]);

        // Each paragraph should be on a distinct line, with at least one blank line between adjacent
        // content lines so the QuickInfo tooltip renders them as visually separate paragraphs.
        var contentIndices = summary.Lines
            .Select((line, idx) => (line, idx))
            .Where(t => !t.line.IsBlank)
            .Select(t => t.idx)
            .ToList();

        Assert.HasCount(3, contentIndices);
        Assert.IsGreaterThan(contentIndices[0], contentIndices[1] - 1, "Expected blank line between leading text and first <para>");
        Assert.IsGreaterThan(contentIndices[1], contentIndices[2] - 1, "Expected blank line between first and second <para>");
    }

    #endregion

    #region Parameter Section Tests

    [TestMethod]
    [DataRow("param")]
    [DataRow("typeparam")]
    public void RenderXmlContent_MultilineParameter_KeepsLinesAndInlinePunctuation(string tag)
    {
        var xml = $"""
            <{tag} name="value">
            <b/><i/>
            Read <c>value</c>,
            then return.
            </{tag}>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);
        RenderedCommentSection section = result.Sections.Single(s => s.Name == "value");

        CollectionAssert.AreEqual(new[] { "Read value,", "then return." }, section.PlainTextLines.ToArray());
    }

    [TestMethod]
    public void RenderXmlContent_WithParamTag_CreatesParameterSectionWithNameAndHeading()
    {
        var xml = """
            <summary>Does work.</summary>
            <param name="value">The value to process.</param>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection paramSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Param);
        Assert.IsNotNull(paramSection, "Should have a param section");
        Assert.AreEqual("value", paramSection.Name);
        Assert.AreEqual("Parameter 'value':", paramSection.Heading);

        var renderedText = string.Concat(paramSection.Lines.SelectMany(l => l.Segments).Select(s => s.Text));
        Assert.Contains("The value to process.", renderedText);
    }

    [TestMethod]
    public void RenderXmlContent_WithTypeParamTag_CreatesTypeParameterSectionWithNameAndHeading()
    {
        var xml = """
            <summary>Does generic work.</summary>
            <typeparam name="TItem">The item type.</typeparam>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection typeParamSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.TypeParam);
        Assert.IsNotNull(typeParamSection, "Should have a type param section");
        Assert.AreEqual("TItem", typeParamSection.Name);
        Assert.AreEqual("Type parameter 'TItem':", typeParamSection.Heading);

        var renderedText = string.Concat(typeParamSection.Lines.SelectMany(l => l.Segments).Select(s => s.Text));
        Assert.Contains("The item type.", renderedText);
    }

    [TestMethod]
    public void RenderXmlContent_WithMultipleParamTags_PreservesDeclarationOrder()
    {
        var xml = """
            <summary>Multiple parameters.</summary>
            <param name="first">First value.</param>
            <param name="second">Second value.</param>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        List<RenderedCommentSection> paramSections = [.. result.Sections.Where(s => s.Type == CommentSectionType.Param)];
        Assert.HasCount(2, paramSections);
        Assert.AreEqual("first", paramSections[0].Name);
        Assert.AreEqual("second", paramSections[1].Name);
    }

    [TestMethod]
    public void RenderXmlContent_WithParamAndNoSummary_KeepsParamAndAddsSummaryPlaceholder()
    {
        var xml = """
            <param name="path">Path to file.</param>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary, "Should add a summary section when missing");
        Assert.IsTrue(result.Summary.Lines.SelectMany(l => l.Segments)
            .Any(s => s.Text == NoSummaryPlaceholder), "Summary should contain placeholder text");

        RenderedCommentSection paramSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Param);
        Assert.IsNotNull(paramSection, "Should keep param section when adding summary placeholder");
        Assert.AreEqual("path", paramSection.Name);
    }

    [TestMethod]
    public void RenderXmlContent_MalformedXml_FallsBackToPlainTextSummary()
    {
        var xml = "<summary>Broken <c>tag";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary);
        List<RenderedSegment> summarySegments = [.. result.Summary!.Lines.SelectMany(l => l.Segments)];
        Assert.IsTrue(summarySegments.Any(s => s.Text.Contains("Broken", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_MalformedXml_StripsTagsAndReturnsText()
    {
        var xml = "<summary>Broken <c>tag";

        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(xml);

        Assert.AreEqual("Broken tag", result);
    }

    #endregion

    #region Ampersand Handling Tests (Issue #65)

    [TestMethod]
    public void RenderXmlContent_SummaryWithUnescapedAmpersand_RendersAsStructuredSummary()
    {
        var xml = "<summary>Foo & bar</summary><remarks>R&amp;D notes</remarks>";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary);
        List<RenderedSegment> summarySegments = [.. result.Summary!.Lines.SelectMany(l => l.Segments)];
        var summaryText = string.Concat(summarySegments.Select(s => s.Text));
        Assert.AreEqual("Foo & bar", summaryText.Trim());

        // Ensure the renderer didn't collapse everything into a fallback plain-text run-on
        // by verifying a remarks section was also produced.
        RenderedCommentSection remarks = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Remarks);
        Assert.IsNotNull(remarks, "Remarks section should be rendered when an ampersand appears in the XML.");
    }

    [TestMethod]
    public void RenderXmlContent_BareUnescapedAmpersand_DoesNotCollapseToPlainText()
    {
        var xml = "<summary>Tom & Jerry</summary>";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary);
        List<RenderedSegment> summarySegments = [.. result.Summary!.Lines.SelectMany(l => l.Segments)];
        var summaryText = string.Concat(summarySegments.Select(s => s.Text)).Trim();
        Assert.AreEqual("Tom & Jerry", summaryText);
    }

    [TestMethod]
    public void GetStrippedSummaryFromXml_WithUnescapedAmpersand_ReturnsCleanText()
    {
        var xml = "<summary>R&D department</summary>";

        var result = XmlDocCommentRenderer.GetStrippedSummaryFromXml(xml);

        Assert.AreEqual("R&D department", result);
    }

    [TestMethod]
    public void RenderXmlContent_PreservesValidEntityReferences()
    {
        var xml = "<summary>1 &lt; 2 &amp;&amp; 3 &gt; 2</summary>";

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        Assert.IsNotNull(result.Summary);
        List<RenderedSegment> summarySegments = [.. result.Summary!.Lines.SelectMany(l => l.Segments)];
        var summaryText = string.Concat(summarySegments.Select(s => s.Text)).Trim();
        Assert.AreEqual("1 < 2 && 3 > 2", summaryText);
    }

    #endregion

    #region List Item Inline Tag Tests

    [TestMethod]
    public void RenderXmlContent_ListItemWithSelfClosingSeeCref_RendersTypeNameAsCodeSegment()
    {
        // A self-closing <see cref="..."/> carries its content in an attribute, so the old
        // XElement.Value flattening rendered it as an empty string: the item below came out
        // as "behind the wall ()." with the reference gone.
        var xml = """
            <summary>Caps exposure.</summary>
            <remarks>
            <list type="bullet">
            <item>behind the wall (<see cref="MaxExposure"/>).</item>
            </list>
            </remarks>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        RenderedCommentSection remarksSection = result.Sections.FirstOrDefault(s => s.Type == CommentSectionType.Remarks);
        Assert.IsNotNull(remarksSection, "Should have a remarks section");

        List<RenderedLine> contentLines = [.. remarksSection.Lines.Where(l => !l.IsBlank)];
        Assert.HasCount(1, contentLines, "The list item should render as a single bullet line");

        var lineText = string.Concat(contentLines[0].Segments.Select(s => s.Text));
        Assert.AreEqual("  • behind the wall (MaxExposure).", lineText);

        RenderedSegment crefSegment = contentLines[0].Segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Code);
        Assert.IsNotNull(crefSegment, "The cref should render as a code segment, like it does in prose");
        Assert.AreEqual("MaxExposure", crefSegment.Text);
    }

    [TestMethod]
    public void RenderXmlContent_ListItemWithInlineCode_RendersCodeSegment()
    {
        var xml = """
            <summary>
            <list type="bullet">
            <item>calls <c>Apply()</c> per delta</item>
            </list>
            </summary>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        List<RenderedLine> contentLines = [.. result.Summary!.Lines.Where(l => !l.IsBlank)];
        Assert.HasCount(1, contentLines, "The list item should render as a single bullet line");

        var lineText = string.Concat(contentLines[0].Segments.Select(s => s.Text));
        Assert.AreEqual("  • calls Apply() per delta", lineText);

        RenderedSegment codeSegment = contentLines[0].Segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Code);
        Assert.IsNotNull(codeSegment, "The <c> content should keep its code styling inside a list item");
        Assert.AreEqual("Apply()", codeSegment.Text);
    }

    [TestMethod]
    public void RenderXmlContent_ListItemPlainText_RendersBulletAndTextUnchanged()
    {
        var xml = """
            <summary>
            <list type="bullet">
            <item>plain item</item>
            </list>
            </summary>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        List<RenderedLine> contentLines = [.. result.Summary!.Lines.Where(l => !l.IsBlank)];
        Assert.HasCount(1, contentLines);

        // The common plain-text case must be untouched: bullet segment + one text segment.
        Assert.HasCount(2, contentLines[0].Segments);
        Assert.AreEqual("  • ", contentLines[0].Segments[0].Text);
        Assert.AreEqual(RenderedSegmentType.Text, contentLines[0].Segments[0].Type);
        Assert.AreEqual("plain item", contentLines[0].Segments[1].Text);
        Assert.AreEqual(RenderedSegmentType.Text, contentLines[0].Segments[1].Type);
    }

    [TestMethod]
    public void RenderXmlContent_ListItemWithTermAndDescription_KeepsTermBoldAndRendersInlineTags()
    {
        var xml = """
            <summary>
            <list type="bullet">
            <item><term>Fast</term><description>uses <see cref="Span"/> throughout</description></item>
            </list>
            </summary>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        List<RenderedLine> contentLines = [.. result.Summary!.Lines.Where(l => !l.IsBlank)];
        Assert.HasCount(1, contentLines);

        var lineText = string.Concat(contentLines[0].Segments.Select(s => s.Text));
        Assert.AreEqual("  • Fast – uses Span throughout", lineText);

        RenderedSegment termSegment = contentLines[0].Segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Bold);
        Assert.IsNotNull(termSegment, "The term should stay bold");
        Assert.AreEqual("Fast", termSegment.Text);

        RenderedSegment crefSegment = contentLines[0].Segments.FirstOrDefault(s => s.Type == RenderedSegmentType.Code);
        Assert.IsNotNull(crefSegment, "A cref inside the description should render as a code segment");
        Assert.AreEqual("Span", crefSegment.Text);
    }

    [TestMethod]
    public void RenderXmlContent_ListItemWrappedAcrossSourceLines_StaysOnOneBulletLine()
    {
        // Item content spanning source lines must not fall into RenderTextNode's line
        // splitting, which would detach the bullet from its text.
        var xml = """
            <summary>
            <list type="bullet">
            <item>
            wrapped across
            source lines
            </item>
            </list>
            </summary>
            """;

        RenderedComment result = XmlDocCommentRenderer.RenderXmlContent(xml);

        List<RenderedLine> contentLines = [.. result.Summary!.Lines.Where(l => !l.IsBlank)];
        Assert.HasCount(1, contentLines, "A wrapped item should still render as a single bullet line");

        var lineText = string.Concat(contentLines[0].Segments.Select(s => s.Text));
        Assert.AreEqual("  • wrapped across source lines", lineText);
    }

    #endregion
}
