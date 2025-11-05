namespace DesignPatternsLab.Adapter;
public class PayPalPaymentProcessor : IPaymentProcessor
{
    public bool ProcessPayment(double amount)
    { Console.WriteLine($"Обработка платежа через PayPal: {amount} Тг.");
        Console.WriteLine("Платеж через PayPal успешно обработан!");
        return true;
    }
}