using System.Globalization;
using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Portfolio.BusinessLayer;

public sealed class CvPdf
{
    private const string FontName = "Arial";
    private const double Margin = 43;
    private const double SidebarRight = 190;
    private const double MainLeft = 219;
    private const double DividerTop = 125;
    private const double ContentTop = 150;
    private static readonly Color SecondaryText = Color.FromRgb(86, 86, 86);
    private static readonly Color Rule = Color.FromRgb(145, 145, 145);
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    static CvPdf()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        PredefinedFontsAndChars.ErrorFontName = FontName;
    }

    public byte[] Create(Profile profile, CvDetails details, IReadOnlyList<CvProject> projects, SiteLanguage language)
    {
        var main = CreateColumn(MainLeft, Margin, 10.5);
        main.Info.Title = $"{profile.Name} - {language.Text("Özgeçmiş", "Curriculum Vitae")}";
        main.Info.Author = profile.Name;
        var content = main.Sections[0];

        AddHeading(content, language.Text("HAKKIMDA", "PROFILE"), false);
        foreach (var paragraph in Lines(profile.About))
            content.AddParagraph(language.Content(paragraph));
        AddExperience(content, profile.Experiences, language);
        AddRecords(content, language.Text("REFERANSLAR", "REFERENCES"), details.References.Select(entry =>
            (entry.Name ?? "", CvEntries.Join("\n", language.Content(entry.Title), entry.Contact))));
        AddRecords(content, language.Text("SERTİFİKALAR", "CERTIFICATIONS"), details.Certificates.Select(entry =>
            (language.Content(entry.Name), CvEntries.Join("\n", language.Content(entry.Issuer), entry.Date))));
        if (projects.Count > 0)
        {
            AddHeading(content, language.Text("PROJELER", "PROJECTS"), true);
            foreach (var project in projects)
            {
                var title = content.AddParagraph();
                title.Format.Font.Bold = true;
                title.Format.KeepWithNext = true;
                title.Format.SpaceAfter = Unit.FromPoint(2);
                title.AddHyperlink(project.RepositoryUrl, HyperlinkType.Web).AddText(language.Content(project.Title));
                content.AddParagraph(language.Content(project.Summary));
            }
        }

        using var sidebarStream = new MemoryStream();
        var sidebar = CreateColumn(Margin + 11, 595.28 - SidebarRight + 11, 9.5);
        sidebar.Styles[StyleNames.Normal]!.ParagraphFormat.SpaceAfter = Unit.FromPoint(3);
        sidebar.Styles[StyleNames.Heading1]!.ParagraphFormat.SpaceAfter = Unit.FromPoint(7);
        var sideContent = sidebar.Sections[0];
        if (details.Photo is { Length: > 0 } photo)
        {
            using var stream = new MemoryStream(photo);
            using var source = XImage.FromStream(stream);
            var photoParagraph = sideContent.AddParagraph();
            photoParagraph.Format.SpaceAfter = Unit.FromPoint(8);
            var image = photoParagraph.AddImage("base64:" + Convert.ToBase64String(photo));
            image.LockAspectRatio = true;
            image.Width = Unit.FromPoint(Math.Min(86, 110d * source.PixelWidth / source.PixelHeight));
        }
        AddSocialProfiles(sideContent, details.SocialProfiles.ToArray(), language);
        AddRecords(sideContent, language.Text("EĞİTİM", "EDUCATION"), profile.Educations.Select(entry =>
            (language.Content(entry.School), CvEntries.Join("\n", language.Content(entry.Department), language.EducationDates(entry)))));
        AddList(sideContent, language.Text("BECERİLER", "SKILLS"), Lines(profile.Skills).Select(language.Content));
        AddEntries(sideContent, language.Text("DİLLER", "LANGUAGES"), Lines(details.Languages).Select(language.LanguageEntry));
        AddList(sideContent, language.Text("HOBİLER", "INTERESTS"), Lines(details.Hobbies).Select(language.Content));
        var hasSidebar = sideContent.Elements.Count > 0;
        using (var renderedSidebar = hasSidebar ? Render(sidebar).PdfDocument : null)
            renderedSidebar?.Save(sidebarStream, false);
        sidebarStream.Position = 0;
        using var sidebarPdf = hasSidebar ? PdfReader.Open(sidebarStream, PdfDocumentOpenMode.Import) : null;
        sidebarStream.Position = 0;
        using var sidebarForm = hasSidebar ? XPdfForm.FromStream(sidebarStream) : null;
        var renderer = Render(main);
        using var pdf = renderer.PdfDocument;
        while (pdf.PageCount < (sidebarForm?.PageCount ?? 0))
        {
            var page = pdf.AddPage();
            page.Size = PdfSharp.PageSize.A4;
        }

        for (var index = 0; index < pdf.PageCount; index++)
        {
            var page = pdf.Pages[index];
            Decorate(page, profile.Name, details, sidebarForm, index, language);
            if (sidebarPdf is not null && index < sidebarPdf.PageCount)
                CopyWebLinks(sidebarPdf.Pages[index], page);
        }

        using var output = new MemoryStream();
        pdf.Save(output, false);
        return output.ToArray();
    }

    private static Document CreateColumn(double left, double right, double fontSize)
    {
        var document = new Document();
        var normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = FontName;
        normal.Font.Size = Unit.FromPoint(fontSize);
        normal.Font.Color = Colors.Black;
        normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(8);
        normal.ParagraphFormat.WidowControl = true;

        var heading = document.Styles[StyleNames.Heading1]!;
        heading.Font.Name = FontName;
        heading.Font.Color = Colors.Black;
        heading.Font.Size = Unit.FromPoint(15);
        heading.Font.Bold = true;
        heading.ParagraphFormat.SpaceAfter = Unit.FromPoint(10);
        heading.ParagraphFormat.KeepWithNext = true;

        var link = document.Styles[StyleNames.Hyperlink]!;
        link.Font.Color = Colors.Black;
        link.Font.Underline = Underline.Single;
        SetPage(document.AddSection(), left, right);
        return document;
    }

    private static void SetPage(Section section, double left, double right)
    {
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.TopMargin = Unit.FromPoint(ContentTop);
        section.PageSetup.BottomMargin = Unit.FromPoint(Margin + 8);
        section.PageSetup.LeftMargin = Unit.FromPoint(left);
        section.PageSetup.RightMargin = Unit.FromPoint(right);
    }

    private static void AddSocialProfiles(Section section, IReadOnlyList<SocialProfile> profiles, SiteLanguage language)
    {
        if (profiles.Count == 0) return;
        var heading = section.AddParagraph(language.Text("SOSYAL MEDYA PROFİLLERİ", "SOCIAL MEDIA PROFILES"), StyleNames.Heading1);
        heading.Format.Font.Size = Unit.FromPoint(8.5);
        heading.Format.SpaceAfter = Unit.FromPoint(4);
        var links = section.AddParagraph();
        for (var index = 0; index < profiles.Count; index++)
        {
            if (index > 0) links.AddText(" · ");
            links.AddHyperlink(profiles[index].Url, HyperlinkType.Web).AddText(profiles[index].Name);
        }
    }

    private static void AddEntries(Section section, string heading, IEnumerable<string> values)
    {
        var rows = values.ToArray();
        if (rows.Length == 0) return;
        AddHeading(section, heading, section.Elements.Count > 0);

        foreach (var row in rows)
        {
            var parts = row.Split("|", 3, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;
            var name = section.AddParagraph(parts[0]);
            name.Format.Font.Bold = true;
            if (parts.Length == 1) continue;
            name.Format.KeepWithNext = true;
            name.Format.SpaceAfter = Unit.FromPoint(2);
            var details = section.AddParagraph(string.Join("\n", parts.Skip(1)));
            details.Format.Font.Color = SecondaryText;
        }
    }

    private static void AddExperience(Section section, IReadOnlyList<ExperienceEntry> entries, SiteLanguage language)
    {
        if (entries.Count == 0) return;
        AddHeading(section, language.Text("İŞ DENEYİMİ", "WORK EXPERIENCE"), section.Elements.Count > 0);
        foreach (var entry in entries)
        {
            AddRecord(section, language.Content(entry.Title).ToUpper(language.Culture),
                CvEntries.Join(" · ", entry.Company, language.ExperienceDates(entry), entry.Location));
            foreach (var paragraph in Lines(entry.Description))
                section.AddParagraph(language.Content(paragraph));
        }
    }

    private static void AddRecords(Section section, string heading, IEnumerable<(string Name, string Details)> records)
    {
        var entries = records.ToArray();
        if (entries.Length == 0) return;
        AddHeading(section, heading, section.Elements.Count > 0);
        foreach (var entry in entries)
            AddRecord(section, entry.Name, entry.Details);
    }

    private static void AddRecord(Section section, string? name, string details)
    {
        var title = section.AddParagraph(name ?? "");
        title.Format.Font.Bold = true;
        if (details.Length == 0) return;
        title.Format.KeepWithNext = true;
        title.Format.SpaceAfter = Unit.FromPoint(2);
        section.AddParagraph(details).Format.Font.Color = SecondaryText;
    }

    private static void AddList(Section section, string title, IEnumerable<string> values)
    {
        var rows = values.ToArray();
        if (rows.Length == 0) return;
        AddHeading(section, title, section.Elements.Count > 0);
        foreach (var row in rows) section.AddParagraph("•  " + row);
    }

    private static void AddHeading(Section section, string title, bool hasPrevious)
    {
        var heading = section.AddParagraph(title, StyleNames.Heading1);
        if (!hasPrevious) return;
        heading.Format.SpaceBefore = Unit.FromPoint(11);
        heading.Format.Borders.Top.Width = Unit.FromPoint(0.5);
        heading.Format.Borders.Top.Color = Rule;
        heading.Format.Borders.DistanceFromTop = Unit.FromPoint(10);
    }

    private static string[] Lines(string? content) =>
        content?.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];

    private static PdfDocumentRenderer Render(Document document)
    {
        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        return renderer;
    }

    private static void CopyWebLinks(PdfPage source, PdfPage destination)
    {
        for (var index = 0; index < source.Annotations.Count; index++)
        {
            var annotation = source.Annotations[index];
            if (annotation.Elements.GetDictionary("/A")?.Elements.GetString("/URI") is { Length: > 0 } url)
                destination.AddWebLink(annotation.Rectangle, url);
        }
    }

    private static void Decorate(PdfPage page, string name, CvDetails details, XPdfForm? sidebar, int index, SiteLanguage language)
    {
        var width = page.Width.Point;
        var height = page.Height.Point;
        var rule = new XPen(XColor.FromGrayScale(0.57), 0.5);
        using (var background = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Prepend))
        {
            background.DrawRectangle(new XSolidBrush(XColor.FromGrayScale(0.955)),
                Margin, DividerTop, SidebarRight - Margin, height - Margin - DividerTop);
            background.DrawLine(rule, SidebarRight, DividerTop, SidebarRight, height - Margin);
            background.DrawLine(rule, Margin, DividerTop, width - Margin, DividerTop);
        }

        using var graphics = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
        if (sidebar is not null && index < sidebar.PageCount)
        {
            sidebar.PageNumber = index + 1;
            graphics.DrawImage(sidebar, 0, 0, width, height);
        }

        var nameText = name.ToUpper(Turkish);
        var nameFont = new XFont(FontName, 26, XFontStyleEx.Bold);
        var measured = graphics.MeasureString(nameText, nameFont).Width;
        if (measured > 355) nameFont = new XFont(FontName, 26 * 355 / measured, XFontStyleEx.Bold);
        graphics.DrawString(nameText, nameFont, XBrushes.Black, Margin, 68);
        var headline = language.Content(details.Headline).ToUpper(language.Culture);
        graphics.DrawString(headline, FitFont(graphics, headline, 14, 350), XBrushes.Black, Margin, 93);

        var baseline = 38d;
        if (details.PublishContact)
        {
            var address = WrapAddress(graphics, details.Location);
            foreach (var line in new[] { details.Phone, details.Email }.Concat(address))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var font = FitFont(graphics, line, 9, 150);
                var left = width - Margin - graphics.MeasureString(line, font).Width;
                graphics.DrawString(line, font, XBrushes.Black, left, baseline);
                baseline += 12;
            }
        }
    }

    private static IEnumerable<string> WrapAddress(XGraphics graphics, string? address)
    {
        var words = address?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];
        if (words.Length == 0) yield break;

        var font = new XFont(FontName, 9);
        var line = words[0];
        var wrappedLines = 0;
        foreach (var word in words.Skip(1))
        {
            var candidate = line + " " + word;
            if (wrappedLines < 3 && graphics.MeasureString(candidate, font).Width > 150)
            {
                yield return line;
                wrappedLines++;
                line = word;
            }
            else
            {
                line = candidate;
            }
        }
        yield return line;
    }

    private static XFont FitFont(XGraphics graphics, string text, double size, double maxWidth)
    {
        var font = new XFont(FontName, size);
        var width = graphics.MeasureString(text, font).Width;
        return width > maxWidth ? new XFont(FontName, size * maxWidth / width) : font;
    }

}
