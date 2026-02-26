namespace AbstractFactory.AbstractFactoryImplementation
{
    public interface IBody : IComponent
    {
        double Aerodynamic {get;}
        double MaxWeight { get; }

    }
}
