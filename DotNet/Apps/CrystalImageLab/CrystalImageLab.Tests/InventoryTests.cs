using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

// Characterization tests: preserve existing library behavior, not an endorsement
// of its legacy alpha policy for future ImageLab operations.
public sealed class InventoryTests
{
    [Fact]
    public void FillReplacesWhileClearAndArithmeticUseLegacyAlpha()
    {
        var image = new FEisel(2, 1);
        var pixel = new rgba_f(.8f, .4f, -.2f, .5f);
        image.Fill((_, _) => pixel);
        Assert.Equal(pixel, image.m[0, 1]);
        Assert.Equal(AlphaMode.SRC_ALPHA, image.alphaMode);

        var result = image + 0f;
        Assert.Equal(new rgba_f(.4f, .2f, -.1f, .5f), result.m[0, 1]);
        Assert.Equal(pixel, image.m[0, 1]);
        var direct = image.Interpolate(image, .5f);
        Assert.Equal(pixel, direct.m[0, 1]);
    }

    [Fact]
    public void SamplingAndSmoothingUseDistinctBoundaryPolicies()
    {
        var image = new FEisel(3, 2);
        image.Fill((x, y) => new rgba_f(x + y * 3, 0, 0, 1));
        Assert.Equal(2f, image.InterpolPoint(.5f, .5f).r);
        Assert.Throws<IndexOutOfRangeException>(() => image.InterpolPoint(2.5f, 0));
        var smooth = image.Smooth(1);
        Assert.Equal(2f, smooth.m[0, 0].r);
        Assert.Equal(0f, image.m[0, 0].r);
    }

    [Fact]
    public void SobelRetainsSignedValuesAndIncludesAlpha()
    {
        var image = new FEisel(3, 3);
        image.Fill((x, y) => new rgba_f(x, y, 0, 1));
        var horizontal = image.SobelHorz();
        var vertical = image.SobelVert();
        Assert.Equal(-8f, horizontal.m[1, 1].g);
        Assert.Equal(-8f, vertical.m[1, 1].r);
        Assert.Equal(0f, horizontal.m[1, 1].a);
        Assert.NotEqual(0f, horizontal.m[0, 1].a);
        Assert.Equal(8f, FEisel.SobelCombine(horizontal, vertical).m[1, 1].r);
    }
}
