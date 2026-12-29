using System.Text.Json;
using NewLib;
using Xunit;

namespace NewLib_Crystal.Tests;

public sealed class PaletteJsonTests
{
    [Fact]
    public void StandaloneAndNestedPreserveAuthoredAndResolvedContent()
    {
        var palette=new PaletteDefinition([new(-13.25,new(-.12345678901234567,2.7,1.5,0)),
            new(null,new(.1,.2,.3,.5)),new(4.1,new(1.123456789012345,0,0,1))],-20,50,
            PaletteBoundary.Transparent,PaletteBoundary.Hold);
        var json=PaletteJson.Capture(palette,"雪\nCrystal");
        Assert.True(PaletteJson.TryParse(json,out var document,out var error),error);
        Assert.Equal("雪\nCrystal",document!.Name);
        Assert.DoesNotContain("Resolved",json);
        Assert.Contains("\"position\": null",json);
        var restored=document.Value;
        Assert.Equal(palette.DomainMinimum,restored.DomainMinimum);Assert.Equal(palette.DomainMaximum,restored.DomainMaximum);
        Assert.Equal(palette.Lower,restored.Lower);Assert.Equal(palette.Upper,restored.Upper);
        Assert.Equal<PaletteStop>(palette.Stops,restored.Stops);
        foreach(double x in new[]{-40,-13.25,-7,0,4.1,100})
            Assert.Equal(palette.Resolved.Evaluate(x),restored.Resolved.Evaluate(x));
        var options=new JsonSerializerOptions{Converters={new PaletteDefinitionJsonConverter()}};
        var nested=JsonSerializer.Deserialize<PaletteDefinition>(JsonSerializer.Serialize(palette,options),options)!;
        Assert.Equal<PaletteStop>(palette.Stops,nested.Stops);
    }

    [Theory]
    [InlineData("\"version\": 1","\"version\": 2")]
    [InlineData("\"format\": \"NewLib.Palette\"","\"format\": \"Other\"")]
    [InlineData("\"minimum\": -1","\"minimum\": -1, \"minimum\": -2")]
    [InlineData("\"position\": null","\"position\": \"auto\"")]
    [InlineData("\"lowerBoundary\": \"Hold\"","\"lowerBoundary\": \"Unknown\"")]
    public void InvalidDocumentRejected(string before,string after)
    {
        var value=new PaletteDefinition([new(null,new(1,0,0,.5))],-1,1);
        string valid=PaletteJson.Capture(value);
        Assert.Contains(before,valid);
        Assert.False(PaletteJson.TryParse(valid.Replace(before,after),out var parsed,out var error));
        Assert.Null(parsed);Assert.NotNull(error);
    }
}
