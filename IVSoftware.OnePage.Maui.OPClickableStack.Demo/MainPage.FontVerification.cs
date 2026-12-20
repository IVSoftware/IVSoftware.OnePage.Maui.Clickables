using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
#if DEBUG
using IVSoftware.OnePage.Maui.Clickables;
using IVSoftware.OnePage.Portable.Clickables;
using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable;
using Microsoft.Maui.Platform;
using System.Reflection;
using System.Text.Json;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage
    {
        /// <summary>
        /// Records opt-in evidence for generic declarations and their attached button projections.
        /// </summary>
        private void VerifyFontFamily(string reportPath)
        {
            var expected = new[]
            {
                StdOnePageIcons.HelpCircledAlt,
                StdOnePageIcons.Search,
                StdOnePageIcons.Doc,
                StdOnePageIcons.EllipsisHorizontal,
                StdOnePageIcons.EllipsisVertical,
            };
            var config = typeof(DemoStackConfig);
            var glyphType = typeof(StdOnePageIcons);
            var family = glyphType.ToCssFontName();
            var providerKey = $"{glyphType.Assembly.GetName().Name}.{family}";
            var provider = GlyphProvider.Providers[providerKey];
            var results = DemoStack.PortableContext.Buttons.Select((peer, index) =>
            {
                var button = (OPButton)peer.PlatformContext!;
                var declaration = config.GetField(peer.OnePageId.ToString())
                    ?.GetCustomAttribute<OnePageGlyphAttribute>();
                var expectedGlyph = expected[index].ToGlyph();
                var registrar = button.Handler?.MauiContext?.Services.GetService(typeof(IFontRegistrar)) as IFontRegistrar;
                return new
                {
                    identity = peer.OnePageId.ToString(),
                    widthTracksHeight = button.WidthTracksHeight,
                    width = button.Width,
                    height = button.Height,
                    inset = button.Padding.Left,
                    expectedIcon = expected[index].ToString(),
                    attributeType = declaration?.GetType().ToString(),
                    fontFamily = button.FontFamily,
                    registeredFont = registrar?.GetFont(button.FontFamily),
                    glyph = button.Text,
                    expectedGlyph,
                    attached = button.Handler is not null,
                    passed = button.WidthTracksHeight
                        && declaration?.GetType() == typeof(OnePageGlyphAttribute<StdOnePageIcons>)
                        && declaration.GlyphType == glyphType
                        && declaration.FontFamily == family
                        && family == "onepage-icons"
                        && provider?.Key == providerKey
                        && button.FontFamily == family
                        && button.Text == expectedGlyph
                        && button.Handler is not null
                        && !string.IsNullOrEmpty(registrar?.GetFont(button.FontFamily)),
                };
            }).ToArray();
            var declarations = new[]
            {
                (Type: typeof(AddEditDeleteMore), Icons: new Enum[] { StdOnePageIcons.Add, StdOnePageIcons.Edit, StdOnePageIcons.Delete, StdOnePageIcons.EllipsisHorizontal }),
                (Type: typeof(GenericGlyphVerification), Icons: new Enum[] { StdOnePageIcons.Search, GlyphProvider.IconBasics.Search }),
            }.SelectMany(test =>
            {
                var stack = new IVSoftware.OnePage.Maui.Clickables.OPClickableStack();
                stack.Configure(test.Type);
                return stack.PortableContext.Buttons.Select((peer, index) =>
                {
                    var identity = peer.OnePageId;
                    var declaration = test.Type.GetField(identity.ToString())
                        ?.GetCustomAttribute<OnePageGlyphAttribute>();
                    var icon = test.Icons[index];
                    var expectedFamily = icon.ToCssFontName();
                    var expectedGlyph = icon.ToGlyph();
                    var expectedAttributeType = typeof(OnePageGlyphAttribute<>).MakeGenericType(icon.GetType());
                    var button = (OPButton)peer.PlatformContext!;
                    var handler = button.ToHandler(DemoStack.Handler!.MauiContext!);
                    try
                    {
                        return new
                        {
                            scenario = $"{test.Type.Name}.{identity}",
                            attributeType = declaration?.GetType().ToString(),
                            expectedFamily,
                            actualFamily = button.FontFamily,
                            expectedGlyph,
                            actualGlyph = button.Text,
                            attached = button.Handler is not null,
                            passed = declaration?.GetType() == expectedAttributeType
                                && declaration.GlyphType == icon.GetType()
                                && declaration.FontFamily == expectedFamily
                                && button.Handler is not null
                                && button.FontFamily == expectedFamily && button.Text == expectedGlyph,
                        };
                    }
                    finally
                    {
                        handler.DisconnectHandler();
                    }
                });
            }).ToArray();
            var report = new
            {
                machine = Environment.MachineName,
                verifiedUtc = DateTimeOffset.UtcNow,
                providerKey = provider?.Key,
                passed = typeof(OnePageGlyphAttribute).IsAbstract
                    && results.Length == expected.Length && results.All(result => result.passed)
                    && declarations.Length == 6 && declarations.All(result => result.passed),
                results,
                declarations,
            };
            File.WriteAllText(reportPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
#endif
