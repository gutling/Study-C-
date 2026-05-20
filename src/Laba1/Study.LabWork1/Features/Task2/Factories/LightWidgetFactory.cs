using Study.LabWork1.Features.Task2.Abstractions;
using Study.LabWork1.Features.Task2.Widgets;

namespace Study.LabWork1.Features.Task2.Factories;

public sealed class LightWidgetFactory : IWidgetFactory
{
    public IButton CreateButton() => new LightButton();

    public ITextField CreateTextField() => new LightTextField();
}
