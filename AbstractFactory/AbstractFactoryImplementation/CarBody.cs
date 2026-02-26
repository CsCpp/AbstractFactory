namespace AbstractFactory.AbstractFactoryImplementation
{
    public class CarBody : IBody
    {
        public double Aerodynamic => 1.1;

        public double MaxWeight => 985;

        public string Name => "VAZ 2101";

        public decimal Price => 100;

        public double Weight => 350;
    }
}
