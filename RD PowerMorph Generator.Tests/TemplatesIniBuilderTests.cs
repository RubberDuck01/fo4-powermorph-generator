using System.Globalization;
using System.Xml.Linq;
using RD_PowerMorph_Generator.Controllers;
using RD_PowerMorph_Generator.Helpers;

namespace RD_PowerMorph_Generator.Tests;

public sealed class TemplatesIniBuilderTests : IDisposable {
    private readonly CultureInfo _originalCulture;
    private readonly CultureInfo _originalUiCulture;

    public TemplatesIniBuilderTests() {
        _originalCulture = CultureInfo.CurrentCulture;
        _originalUiCulture = CultureInfo.CurrentUICulture;

        var commaDecimalCulture = CultureInfo.GetCultureInfo("de-DE");
        CultureInfo.CurrentCulture = commaDecimalCulture;
        CultureInfo.CurrentUICulture = commaDecimalCulture;
    }

    [Fact]
    public void BuildTemplateEntry_UsesDotDecimals_UnderCommaDecimalCulture() {
        var preset = XElement.Parse("""
            <Preset name="Test Preset">
              <SetSlider name="Ankle Size" size="big" value="23" />
              <SetSlider name="Armpit Adjustment" size="big" value="4.5" />
              <SetSlider name="Ignored" size="small" value="50" />
            </Preset>
            """);

        var entry = TemplatesIniBuilder.BuildTemplateEntry(preset, "big", 0);

        Assert.NotNull(entry);
        Assert.Equal("Test Preset", entry.Value.PresetName);
        Assert.Equal("Test Preset=Ankle Size@0.23, Armpit Adjustment@0.045", entry.Value.Line);
    }

    [Fact]
    public void BuildTemplateEntry_WithDeviation_UsesDotDecimals_UnderCommaDecimalCulture() {
        var preset = XElement.Parse("""
            <Preset name="Test Preset">
              <SetSlider name="Breasts" size="big" value="50" />
            </Preset>
            """);

        var entry = TemplatesIniBuilder.BuildTemplateEntry(preset, "big", 10);

        Assert.NotNull(entry);
        Assert.Equal("Test Preset=Breasts@0.4:0.6", entry.Value.Line);
    }

    [Fact]
    public void BuildAdjustedTemplateLine_UsesDotDecimals_UnderCommaDecimalCulture() {
        var preset = XElement.Parse("""
            <Preset name="Test Preset">
              <SetSlider name="Breasts" size="big" value="63.5" />
            </Preset>
            """);
        var defaultSliders = new Dictionary<string, double> { ["Breasts"] = 50.25 };

        var line = TemplatesIniBuilder.BuildAdjustedTemplateLine("Test Preset", preset, defaultSliders, "big");

        Assert.Equal("Test Preset=Breasts@0.13", line);
    }

    [Fact]
    public void ParsePresetSliders_ParsesDotDecimals_UnderCommaDecimalCulture() {
        var preset = XElement.Parse("""
            <Preset name="Test Preset">
              <SetSlider name="Breasts" size="big" value="63.5" />
            </Preset>
            """);

        var sliders = TemplatesIniBuilder.ParsePresetSliders(preset, "big");

        Assert.Equal(63.5, sliders["Breasts"], 10);
    }

    [Fact]
    public void DeviationInput_ParsesDotDecimal_UnderCommaDecimalCulture() {
        var parsed = InvariantNumber.TryParse("5.5", out double deviation);

        Assert.True(parsed);
        Assert.Equal(5.5, deviation, 10);
    }

    [Fact]
    public void InvariantNumber_RejectsCommaDecimal() {
        Assert.False(InvariantNumber.TryParse("5,5", out _));
    }

    public void Dispose() {
        CultureInfo.CurrentCulture = _originalCulture;
        CultureInfo.CurrentUICulture = _originalUiCulture;
    }
}
