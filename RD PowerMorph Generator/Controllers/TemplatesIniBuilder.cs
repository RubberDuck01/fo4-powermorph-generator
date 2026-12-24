using RD_PowerMorph_Generator.Helpers;
using System.Xml.Linq;

namespace RD_PowerMorph_Generator.Controllers {
    internal static class TemplatesIniBuilder {
        internal readonly record struct TemplateEntry(string PresetName, string Line);

        public static TemplateEntry? BuildTemplateEntry(XElement preset, string sizeFilter, double deviation) {
            string? presetName = preset.Attribute("name")?.Value;
            if (string.IsNullOrEmpty(presetName)) {
                return null;
            }

            var sliderList = preset.Descendants("SetSlider")
                .Where(slider => string.Equals(slider.Attribute("size")?.Value, sizeFilter, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (sliderList.Count == 0) {
                return null;
            }

            var sliderDataList = new List<string>();
            foreach (var slider in sliderList) {
                string? sliderName = slider.Attribute("name")?.Value;
                if (string.IsNullOrEmpty(sliderName)) {
                    continue;
                }

                if (!InvariantNumber.TryParse(slider.Attribute("value")?.Value, out double value)) {
                    continue;
                }

                string sliderData;
                if (Math.Abs(deviation) < 0.001) {
                    sliderData = $"{sliderName}@{InvariantNumber.Format(value / 100.0)}";
                } else {
                    double valDevNeg = Math.Clamp(value - deviation, 0, 100);
                    double valDevPos = Math.Clamp(value + deviation, 0, 100);
                    sliderData = $"{sliderName}@{InvariantNumber.Format(valDevNeg / 100.0)}:{InvariantNumber.Format(valDevPos / 100.0)}";
                }

                sliderDataList.Add(sliderData);
            }

            if (sliderDataList.Count == 0) {
                return null;
            }

            return new TemplateEntry(presetName, $"{presetName}={string.Join(", ", sliderDataList)}");
        }

        public static string BuildAdjustedTemplateLine(string presetName, XElement presetElement, IReadOnlyDictionary<string, double> defaultSliders, string sizeFilter) {
            var presetSliders = ParsePresetSliders(presetElement, sizeFilter);
            var adjustedSliders = ComputeAdjustedSliders(presetSliders, defaultSliders);
            var sliderEntries = adjustedSliders.Select(s => $"{s.Key}@{InvariantNumber.FormatAdjusted(s.Value)}");

            return $"{presetName}={string.Join(", ", sliderEntries)}";
        }

        public static Dictionary<string, double> ParsePresetSliders(XElement? presetElement, string sizeFilter) {
            var sliders = new Dictionary<string, double>();
            if (presetElement == null) {
                return sliders;
            }

            var sliderElements = presetElement.Descendants("SetSlider");
            if (!string.IsNullOrEmpty(sizeFilter)) {
                sliderElements = sliderElements.Where(s => s.Attribute("size")?.Value?.Equals(sizeFilter, StringComparison.OrdinalIgnoreCase) == true);
            }

            foreach (var slider in sliderElements) {
                string sliderName = slider.Attribute("name")?.Value!;
                if (string.IsNullOrEmpty(sliderName)) {
                    continue;
                }

                if (InvariantNumber.TryParse(slider.Attribute("value")?.Value, out double sliderValue)) {
                    sliders[sliderName] = sliderValue;
                }
            }

            return sliders;
        }

        private static Dictionary<string, double> ComputeAdjustedSliders(Dictionary<string, double> presetSliders, IReadOnlyDictionary<string, double> defaultSliders) {
            var adjustedSliders = new Dictionary<string, double>();
            var sliderNames = new HashSet<string>(presetSliders.Keys.Concat(defaultSliders.Keys));

            foreach (var sliderName in sliderNames) {
                presetSliders.TryGetValue(sliderName, out double presetValue);
                defaultSliders.TryGetValue(sliderName, out double defaultValue);

                double adjustedValue = (presetValue - defaultValue) / 100.0;
                adjustedSliders[sliderName] = adjustedValue;
            }

            return adjustedSliders;
        }
    }
}
