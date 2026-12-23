using System.Drawing;
using NewLib;

namespace CrystalImageLab;

/// <summary>The working image and document state survive all tab presentation changes.</summary>
internal sealed class ImageDocument
{
    internal ImageDocument(FEisel image, string sourcePath)
    {
        Image = image;
        SourcePath = Path.GetFullPath(sourcePath);
        Title = Path.GetFileName(SourcePath);
        SuggestedExportPath = ExportPath = Path.Combine(Path.GetDirectoryName(SourcePath)!, Path.GetFileNameWithoutExtension(SourcePath) + "-export.png");
    }

    internal FEisel Image { get; }
    internal string? SourcePath { get; }
    internal string Title { get; }
    internal string ExportPath { get; set; }
    internal bool IsModified { get; set; }
    internal ImageViewportState Viewport { get; } = new();

    private ImageDocument(FEisel image, string title, string exportPath)
    {
        Image = image;
        Title = title;
        SuggestedExportPath = ExportPath = exportPath;
        IsModified = true;
    }

    internal static ImageDocument Generated(FEisel image, ImageDocument source, string operation, string operationId)
    {
        // Export suggestions derive from a valid original path or a prior generated suggestion;
        // never from an arbitrary display title or a user's partially edited export field.
        string origin = source.SourcePath ?? source.SuggestedExportPath;
        string stem = Path.GetFileNameWithoutExtension(origin);
        if (stem.Length > 100) stem = stem[..100];
        string path = Path.Combine(Path.GetDirectoryName(origin)!, stem + "-" + operationId + ".png");
        return new(image, source.Title + " — " + operation, path);
    }

    internal string SuggestedExportPath { get; private init; } = "";
    internal static ImageDocument Open(string path) => new(WorkingImage.Open(path), path);
    internal void Export()
    {
        string path = Path.GetFullPath(ExportPath.Trim());
        if (string.Equals(path, SourcePath, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            throw new IOException("Choose a path different from the source image.");
        WorkingImage.SavePng(Image, path);
        // Export is lossy and not a document checkpoint; do not clear IsModified here.
    }
}

internal sealed class ImageViewportState
{
    internal FEisel? TypesetPreview { get; set; }
    internal PointF TypesetPreviewShift { get; set; }
    internal float Zoom { get; set; } = 1;
    internal PointF Pan { get; set; }
}
