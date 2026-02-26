using System;

namespace AbstractFactory.AbstractFactoryImplementation
{
    public class CarEngine : IEngine
    {
        public double MaxSpeed => 80;

        public string Name => "123 DVS";

        public decimal Price => 600;

        public double Weight => 200;
        /// <summary>
        /// Расчет расхода топлива
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public double GetConsumption(double speed)
        {
            if (speed < 0)
            {
                throw new Exception("Скорость отрицательная !");
            }
            if(speed == 0)
            {
                return 0;
            }
            var fuel = 0.0008 * speed * speed - 0.2 * speed + 15;
            return fuel;
        }
    }
}
