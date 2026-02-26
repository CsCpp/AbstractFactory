namespace AbstractFactory.AbstractFactoryImplementation
{
    public interface IEngine : IComponent
    {
        double MaxSpeed { get; }
        double GetConsumption(double speed);    
    }
}
