using FactoryPatternDemo;

Console.WriteLine("What kind of phone do you have? ('Iphone/Apple', 'Android', 'Google')");
var phoneType = Console.ReadLine();

var phone = PhoneFactory.BuildPhone(phoneType);

phone.Call();
phone.Text();