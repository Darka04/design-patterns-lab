namespace DesignPatternsLab.Decorator;
public class Espresso : IBeverage
{
    public string GetDescription()
    {
        return "Эспрессо";
    }
    public double Cost()
    {
        return 100.0;
    }
}
public class Tea : IBeverage
{
    public string GetDescription()
    {
        return "Чай";
    }
    public double Cost()
    {
        return 50.0;
    }
}
// Доп напитки
public class Latte : IBeverage
{
    public string GetDescription()
    {
        return "Латте";
    }
    public double Cost()
    {
        return 120.0;
    }
}
public class Mocha : IBeverage
{
    public string GetDescription()
    {
        return "Мокка";
    }
    public double Cost()
    {
        return 130.0;
    }
}