namespace FactoryPatternDemo;

public class Google : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Calling with a Google phone");
    }

    public void Text()
    {
        Console.WriteLine("Texting with a Google phone");
    }
}