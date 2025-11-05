namespace DesignPatternsLab.Adapter;
public interface IPaymentProcessor
{
    bool ProcessPayment(double amount);
}