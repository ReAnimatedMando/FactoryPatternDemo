namespace FactoryPatternDemo;

public static class PhoneFactory
{
    public static IMobilePhone BuildPhone(string phoneType)
    {
        switch (phoneType.ToLower())
        {
            case "apple" :
            case "iphone":
                return new ApplePhone();
            case "android":
                return new Android();
            case "google":
                return new Google();
            default:
                return new Android();
        }
    }
}