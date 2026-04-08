using Study.LabWork1.Features.Task2.Abstractions;

namespace Study.LabWork1.Features.Task2.Widgets;

public sealed class DarkTextField : ITextField
{
    public string Render() => "TextField theme: dark";
}
