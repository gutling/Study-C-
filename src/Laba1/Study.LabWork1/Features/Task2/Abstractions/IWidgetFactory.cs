namespace Study.LabWork1.Features.Task2.Abstractions;

public interface IWidgetFactory
{
    IButton CreateButton();

    ITextField CreateTextField();
}
