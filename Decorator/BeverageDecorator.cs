namespace DesignPatternsLab.Decorator;
public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage _beverage;
    protected BeverageDecorator(IBeverage beverage)
    {
        _beverage = beverage;
    }
    public virtual string GetDescription()
    {
        return _beverage.GetDescription();
    }
    public virtual double Cost()
    {
        return _beverage.Cost();
    }
}