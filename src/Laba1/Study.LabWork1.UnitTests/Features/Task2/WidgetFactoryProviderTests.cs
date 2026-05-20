using Study.LabWork1.Features.Task2.Factories;
using Study.LabWork1.Features.Task2.Widgets;
using Task2 = Study.LabWork1.Features.Task2;

namespace Study.LabWork1.UnitTests.Features.Task2;

[TestFixture]
public sealed class WidgetFactoryProviderTests
{
    [Test]
    public void GetFactory_WithLightTheme_ShouldReturnLightFactory()
    {
        var provider = new Task2.WidgetFactoryProvider();
        var factory = provider.GetFactory(Task2.ThemeType.Light);

        Assert.That(factory, Is.TypeOf<LightWidgetFactory>());
    }

    [Test]
    public void GetFactory_WithDarkTheme_ShouldReturnDarkFactory()
    {
        var provider = new Task2.WidgetFactoryProvider();
        var factory = provider.GetFactory(Task2.ThemeType.Dark);

        Assert.That(factory, Is.TypeOf<DarkWidgetFactory>());
    }

    [Test]
    public void LightFactory_ShouldCreateLightWidgets()
    {
        var provider = new Task2.WidgetFactoryProvider();
        var factory = provider.GetFactory(Task2.ThemeType.Light);

        var button = factory.CreateButton();
        var textField = factory.CreateTextField();

        Assert.That(button, Is.TypeOf<LightButton>());
        Assert.That(textField, Is.TypeOf<LightTextField>());
    }

    [Test]
    public void DarkFactory_ShouldCreateDarkWidgets()
    {
        var provider = new Task2.WidgetFactoryProvider();
        var factory = provider.GetFactory(Task2.ThemeType.Dark);

        var button = factory.CreateButton();
        var textField = factory.CreateTextField();

        Assert.That(button, Is.TypeOf<DarkButton>());
        Assert.That(textField, Is.TypeOf<DarkTextField>());
    }

    [Test]
    public void ButtonRender_ShouldReturnButtonColorText()
    {
        var provider = new Task2.WidgetFactoryProvider();
        var lightFactory = provider.GetFactory(Task2.ThemeType.Light);
        var darkFactory = provider.GetFactory(Task2.ThemeType.Dark);

        var lightRender = lightFactory.CreateButton().Render();
        var darkRender = darkFactory.CreateButton().Render();

        Assert.That(lightRender, Is.EqualTo("Button color: white"));
        Assert.That(darkRender, Is.EqualTo("Button color: black"));
    }

    [Test]
    public void GetFactory_WithUnknownTheme_ShouldThrow()
    {
        var provider = new Task2.WidgetFactoryProvider();

        Assert.Throws<NotSupportedException>(() => provider.GetFactory((Task2.ThemeType)999));
    }
}
