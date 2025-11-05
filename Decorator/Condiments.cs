namespace DesignPatternsLab.Decorator;
public class Milk : BeverageDecorator
{
    public Milk(IBeverage beverage) : base(beverage) { }
    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Молоко";
    }
    public override double Cost()
    {
        return _beverage.Cost() + 20.0;
    }
}
public class Sugar : BeverageDecorator
{
    public Sugar(IBeverage beverage) : base(beverage) { }
    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Сахар";
    }
    public override double Cost()
    {
        return _beverage.Cost() + 5.0;
    }
}
public class WhippedCream : BeverageDecorator
{
    public WhippedCream(IBeverage beverage) : base(beverage) { }

    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Взбитые сливки";
    }
    public override double Cost()
    {
        return _beverage.Cost() + 30.0;
    }
}
// Доп добавки 
public class Syrup : BeverageDecorator
{
    private readonly string _syrupType;

    public Syrup(IBeverage beverage, string syrupType = "ванильный") : base(beverage)
    {
        _syrupType = syrupType;
    }
    public override string GetDescription()
    {
        return _beverage.GetDescription() + $", {_syrupType} сироп";
    }
    public override double Cost()
    {
        return _beverage.Cost() + 25.0;
    }
}
public class Ice : BeverageDecorator
{
    public Ice(IBeverage beverage) : base(beverage) { }
    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Лёд";
    }
    public override double Cost()
    {
        return _beverage.Cost() + 10.0;
    }
}