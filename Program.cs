using DesignPatternsLab.Decorator;
using DesignPatternsLab.Adapter;
static void TestDecoratorPattern() // для тест декоратор
{
    Console.WriteLine("=== Тестирование паттерна Декоратор ===");
    IBeverage beverage1 = new Espresso();
    Console.WriteLine($"{beverage1.GetDescription()} - {beverage1.Cost()} тг.");
    
    beverage1 = new Milk(beverage1);
    beverage1 = new Sugar(beverage1);
    Console.WriteLine($"{beverage1.GetDescription()} - {beverage1.Cost()} Тг.");
    
    IBeverage beverage2 = new Tea();
    beverage2 = new Sugar(beverage2);
    beverage2 = new WhippedCream(beverage2);
    Console.WriteLine($"{beverage2.GetDescription()} - {beverage2.Cost()} тг.");
    
    IBeverage beverage3 = new Latte();
    beverage3 = new Syrup(beverage3, "карамельный");
    beverage3 = new Ice(beverage3);
    Console.WriteLine($"{beverage3.GetDescription()} - {beverage3.Cost()} ТГ.");
    
    IBeverage beverage4 = new Mocha();
    beverage4 = new Milk(beverage4);
    beverage4 = new Sugar(beverage4);
    beverage4 = new WhippedCream(beverage4);
    Console.WriteLine($"{beverage4.GetDescription()} - {beverage4.Cost()} Тг.");
    Console.WriteLine();
}
static void TestAdapterPattern()
{
    Console.WriteLine("=== Тестирование паттерна Адаптер ===");
    
    IPaymentProcessor payPalProcessor = new PayPalPaymentProcessor();
    payPalProcessor.ProcessPayment(1500.0);
    Console.WriteLine();
    
    StripePaymentService stripeService = new StripePaymentService();
    IPaymentProcessor stripeAdapter = new StripePaymentAdapter(stripeService);
    stripeAdapter.ProcessPayment(2000.0);
    
    Console.WriteLine();
}
Console.WriteLine("Добро пожаловать");
Console.WriteLine();
// Основной метод
TestDecoratorPattern();
TestAdapterPattern();

Console.WriteLine("Тестирование завершено.");
Console.ReadKey();