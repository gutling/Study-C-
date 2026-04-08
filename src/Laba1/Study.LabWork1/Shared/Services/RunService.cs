using Study.LabWork1.Shared.Abstractions;
using Study.LabWork1.Features.Task2;

namespace Study.LabWork1.Shared.Services;

public class RunService : IRunService
{
    public void RunTask1() => throw new NotImplementedException();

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
