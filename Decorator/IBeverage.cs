namespace DesignPatternsLab.Decorator;
//интерфейс напитков
public interface IBeverage
{
    string GetDescription();
    double Cost();
}