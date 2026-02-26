
namespace AbstractFactory.AbstractFactoryImplementation
{
    public interface IAutoFactory
    {
        IBody CreateBody();
        IEngine CreateEngine();
        ITank CreateTank();
    }
}
