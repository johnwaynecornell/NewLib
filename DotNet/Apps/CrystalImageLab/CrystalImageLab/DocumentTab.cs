using System.Drawing;
using System.Globalization;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Adapts a document to the logical tab contract. Header controls are created only while visible.</summary>
internal sealed class DocumentTab : ICrystalTabItem
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly Action<DocumentTab> select, close;
    private readonly Dictionary<CrystalPresentation, Header> headers = new(ReferenceEqualityComparer.Instance);
    internal DocumentTab(ImageDocument document, AnsiSkiaRenderer renderer, Action<DocumentTab> select, Action<DocumentTab> close, Func<ImageDocument,bool>? canDrag=null, Action<ImageDocument,float,float>? drag=null)
    {
        Document = document;
        this.renderer = renderer;
        this.select = select;
        this.close = close;
        this.canDrag=canDrag; this.drag=drag;
        HeaderLayout = new LayoutOfferParticipant((owner, offer, _) =>
        {
            float natural = Math.Clamp(70 + Document.Title.Length * 7, 120, 265);
            float width = Math.Min(natural, offer.Width ?? natural);
            float height = Math.Min(30, offer.Height ?? 30);
            return width >= 45 && height >= 15 ? [new(owner, (width, height), "Document header")] : [];
        });
    }

    private readonly Func<ImageDocument,bool>? canDrag;
    private readonly Action<ImageDocument,float,float>? drag;
    internal ImageDocument Document { get; }
    public ILayoutParticipant HeaderLayout { get; }
    public event Action? HeaderLayoutChanged;
    internal void RefreshHeader()
    {
        foreach (var header in headers.Values) header.Refresh();
        HeaderLayoutChanged?.Invoke();
    }

    public CrystalPresentation AcquireHeader()
    {
        var header = new Header(this);
        var presentation = new CrystalPresentation(header.Host.Layout, header.Host.OnDraw, header.Host, header.Host);
        headers.Add(presentation, header);
        return presentation;
    }

    public void ReleaseHeader(CrystalPresentation presentation)
    {
        if (!headers.Remove(presentation, out var header)) throw new InvalidOperationException("Unknown header lease.");
        header.Dispose();
    }

    public CrystalPresentation AcquireContent() => new ImageViewport(Document,canDrag,drag).Presentation;
    public void ReleaseContent(CrystalPresentation presentation) { } // ephemeral viewport has no native or owned resources

    private sealed class Header : IDisposable
    {
        private readonly DocumentTab tab;
        private readonly CrystalText titleText, closeText;
        private readonly CrystalButton title, close;

        internal Header(DocumentTab tab)
        {
            this.tab = tab;
            titleText = new(DisplayTitle(), tab.renderer) { SizeRange = new(new(0, 10), new(230, 15)) };
            closeText = new("×", tab.renderer) { SizeRange = new(new(0, 10), new(18, 16)) };
            title = new(titleText) { Style = Ion.TabButton, Cursor = new StandardCrystalCursor(CrystalCursor.Hand) };
            close = new(closeText) { Style = Ion.TabButton with { Padding = new SizeF(4, 2) }, Cursor = new StandardCrystalCursor(CrystalCursor.Hand) };
            title.Activated += _ => tab.select(tab);
            close.Activated += _ => tab.close(tab);
            Host = new(new LayoutParticipant(Suggest, Arrange));
            Host.Bind(title);
            Host.Bind(close);
            Host.ContextMenuProvider = position => CrystalContextMenu.Create(
                position ?? new PointF(0, Host.Bounds.Height), "Document",
                [new("Select document", () => tab.select(tab)), new("Close document", () => tab.close(tab))],
                tab.renderer.GetFont(tab.renderer.GetTypeface(Ion.Family), 14, false, false), Ion.ContextMenu);
            Refresh();
        }

        internal CrystalLayoutHost Host { get; }
        private string DisplayTitle()
        {
            string name = tab.Document.Title.Replace('\n', ' ').Replace('\r', ' ');
            var elements = StringInfo.ParseCombiningCharacters(name);
            if (elements.Length > 28)
                name = name[..elements[18]] + "…" + name[elements[^9]..];
            return (tab.Document.IsModified ? "* " : "") + name;
        }
        internal void Refresh()
        {
            titleText.Text = DisplayTitle();
            title.Style = Ion.TabButton with { Font = Ion.TabButton.Font with { Foreground = tab.Document.IsModified ? Ion.Amber : Ion.Foreground } };
        }
        private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner, (float Width, float Height) size, LayoutOrientation orientation)
        {
            float closeWidth = Math.Min(28, size.Width / 3);
            var slots = new List<LayoutSlot>();
            if (title.Layout.Suggest((size.Width - closeWidth, size.Height)).FirstOrDefault() is { } a)
                slots.Add(new(a, (0, 0)));
            if (close.Layout.Suggest((closeWidth, size.Height)).FirstOrDefault() is { } b)
                slots.Add(new(b, (size.Width - closeWidth, 0)));
            yield return new(owner, size, "Image document header", orientation, slots);
        }
        private static void Arrange(LayoutProposition plan, (float X, float Y) at)
        {
            foreach (var slot in plan.Children) slot.Proposition.Participant.Arrange(slot.Proposition, (at.X + slot.Offset.X, at.Y + slot.Offset.Y));
        }
        public void Dispose()
        {
            Host.Dispose();
            title.Dispose();
            close.Dispose();
            titleText.Dispose();
            closeText.Dispose();
        }
    }
}
