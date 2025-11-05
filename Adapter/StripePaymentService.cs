namespace DesignPatternsLab.Adapter;
public class StripePaymentService
{
    public bool MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"Выполнение транзакции через Stripe: {totalAmount} Тг.");
        Console.WriteLine("Транзакция Stripe успешно завершена!");
        return true;
    }
}