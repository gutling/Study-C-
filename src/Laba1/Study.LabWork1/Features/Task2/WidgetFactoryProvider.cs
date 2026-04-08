using Study.LabWork1.Features.Task2.Abstractions;
using Study.LabWork1.Features.Task2.Factories;

namespace Study.LabWork1.Features.Task2;

public sealed class WidgetFactoryProvider
{
    public IWidgetFactory GetFactory(ThemeType themeType) =>
        themeType switch
        {
            ThemeType.Light => new LightWidgetFactory(),
            ThemeType.Dark => new DarkWidgetFactory(),
            _ => throw new NotSupportedException($"Theme type '{themeType}' is not supported.")
        };
}
