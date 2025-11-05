namespace DesignPatternsLab.Adapter;
public class StripePaymentAdapter : IPaymentProcessor
{
    private readonly StripePaymentService _stripeService;
    public StripePaymentAdapter(StripePaymentService stripeService)
    {
        _stripeService = stripeService;
    }
    public bool ProcessPayment(double amount)
    {
        return _stripeService.MakeTransaction(amount);
    }
}