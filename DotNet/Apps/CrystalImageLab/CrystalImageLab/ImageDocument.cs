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
        ExportPath = Path.Combine(Path.GetDirectoryName(SourcePath)!, Path.GetFileNameWithoutExtension(SourcePath) + "-export.png");
    }

    internal FEisel Image { get; }
    internal string SourcePath { get; }
    internal string Title => Path.GetFileName(SourcePath);
    internal string ExportPath { get; set; }
    internal bool IsModified { get; set; }
    internal ImageViewportState Viewport { get; } = new();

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
    internal float Zoom { get; set; } = 1;
    internal PointF Pan { get; set; }
}
