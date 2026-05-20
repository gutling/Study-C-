using Study.LabWork1.Shared.Abstractions;
using Study.LabWork1.Features.Task1;
using Study.LabWork1.Features.Task2;

namespace Study.LabWork1.Shared.Services;

public class RunService : IRunService
{
    public void RunTask1()
    {
        var left = new ComplexNumber(1.01, 2);
        var right = new ComplexNumber(3, -1);

        Console.WriteLine($"left = {left}");
        Console.WriteLine($"right = {right}");
        Console.WriteLine($"left + right = {left + right}");
        Console.WriteLine($"left - right = {left - right}");
        Console.WriteLine($"left * right = {left * right}");
        Console.WriteLine($"left / right = {left / right}");
        Console.WriteLine($"|left| = {+left:0.##}");
        Console.WriteLine($"conjugate(left) = {-left}");
    }

    public void RunTask2()
    {
        var provider = new WidgetFactoryProvider();
        var lightFactory = provider.GetFactory(ThemeType.Light);
        var darkFactory = provider.GetFactory(ThemeType.Dark);

        var lightButton = lightFactory.CreateButton();
        var darkButton = darkFactory.CreateButton();
        var lightTextField = lightFactory.CreateTextField();
        var darkTextField = darkFactory.CreateTextField();

        Console.WriteLine(lightButton.Render());
        Console.WriteLine(darkButton.Render());
        Console.WriteLine(lightTextField.Render());
        Console.WriteLine(darkTextField.Render());
    }

    public void RunTask3() => throw new NotImplementedException();
}