namespace FactoryPatternDemo;

public class ApplePhone : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Calling with an Iphone");
    }

    public void Text()
    {
        Console.WriteLine("Texting with an Iphone");
    }
}