namespace FactoryPatternDemo;

public class Android : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Calling with an Android phone");
    }

    public void Text()
    {
        Console.WriteLine("Texting with an Android phone");
    }
}