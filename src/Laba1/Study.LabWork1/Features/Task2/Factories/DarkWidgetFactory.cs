using Study.LabWork1.Features.Task2.Abstractions;
using Study.LabWork1.Features.Task2.Widgets;

namespace Study.LabWork1.Features.Task2.Factories;

public sealed class DarkWidgetFactory : IWidgetFactory
{
    public IButton CreateButton() => new DarkButton();

    public ITextField CreateTextField() => new DarkTextField();
}
