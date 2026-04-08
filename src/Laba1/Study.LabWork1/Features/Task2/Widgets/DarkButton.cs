using Study.LabWork1.Features.Task2.Abstractions;

namespace Study.LabWork1.Features.Task2.Widgets;

public sealed class DarkButton : IButton
{
    public string Render() => "Button color: black";
}
