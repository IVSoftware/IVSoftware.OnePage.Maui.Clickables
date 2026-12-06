#if DEBUG
using IVSoftware.OnePage.Maui.Clickables;
using IVSoftware.OnePage.Portable.Demo.ClickableStack;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable;
using Microsoft.Maui.Platform;
using System.Reflection;
using System.Text.Json;

namespace IVSoftware.OnePage.Maui.OPClickableStack.Demo
{
    public partial class MainPage
    {
        /// <summary>
        /// Records opt-in evidence from attached demo buttons and conflicting font declarations.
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
            var enumFamilyAbsent = !config.IsDefined(typeof(OnePageFontFamilyAttribute), false);
            var declaredType = config.GetField(nameof(DemoStackConfig.InfoOverlay))!
                .GetCustomAttribute<OnePageGlyphAttribute>()!.GetType().GetGenericArguments().Single();
            var family = typeof(StdOnePageIcons).ToCssFontName();
            var providerKey = $"{config.Assembly.GetName().Name}.{family}";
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
                    expectedIcon = expected[index].ToString(),
                    attributeType = declaration?.GetType().ToString(),
                    fontFamily = button.FontFamily,
                    registeredFont = registrar?.GetFont(button.FontFamily),
                    glyph = button.Text,
                    expectedGlyph,
                    attached = button.Handler is not null,
                    passed = declaration?.GetType() == typeof(OnePageGlyphAttribute<StdOnePageIcons>)
                        && declaredType == typeof(StdOnePageIcons)
                        && family == "onepage-icons"
                        && provider?.Key == providerKey
                        && button.FontFamily == family
                        && button.Text == expectedGlyph
                        && button.Handler is not null
                        && !string.IsNullOrEmpty(registrar?.GetFont(button.FontFamily)),
                };
            }).ToArray();
            var precedence = new[]
            {
                (Name: "MemberFontPrecedenceVerification", ExpectedFamily: "onepage-icons", ExpectedGlyph: StdOnePageIcons.Search.ToGlyph()),
                (Name: "EnumFontFallbackVerification", ExpectedFamily: "icon-basics", ExpectedGlyph: GlyphProvider.IconBasics.Search.ToGlyph()),
            }.SelectMany(test =>
            {
                var type = config.Assembly.GetType($"{config.Namespace}.{test.Name}", throwOnError: true)!;
                var stack = new IVSoftware.OnePage.Maui.Clickables.OPClickableStack();
                stack.Configure(type);
                return stack.PortableContext.Buttons.Select(peer =>
                {
                    var identity = peer.OnePageId;
                    var button = (OPButton)peer.PlatformContext!;
                    var handler = button.ToHandler(DemoStack.Handler!.MauiContext!);
                    try
                    {
                        return new
                        {
                            scenario = $"{test.Name}.{identity}",
                            enumFamily = type.GetCustomAttribute<OnePageFontFamilyAttribute>()!.FontFamily,
                            expectedFamily = test.ExpectedFamily,
                            actualFamily = button.FontFamily,
                            expectedGlyph = test.ExpectedGlyph,
                            actualGlyph = button.Text,
                            attached = button.Handler is not null,
                            passed = button.Handler is not null
                                && button.FontFamily == test.ExpectedFamily && button.Text == test.ExpectedGlyph,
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
                declaredType = declaredType.FullName,
                enumFamilyAbsent,
                providerKey = provider?.Key,
                passed = enumFamilyAbsent && results.Length == expected.Length
                    && results.All(result => result.passed)
                    && precedence.Length == 5 && precedence.All(result => result.passed),
                results,
                precedence,
            };
            File.WriteAllText(reportPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
#endif