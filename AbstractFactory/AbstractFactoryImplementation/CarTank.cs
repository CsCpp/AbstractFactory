namespace AbstractFactory.AbstractFactoryImplementation
{
    public class CarTank : ITank
    {
        public double MaxVolume => 30;

        public double Volume { get; private set; }

        public bool Empty => Volume == 0;

        public double SpeedFactor
        {
            get
            {
                var currentVolumePercent = Volume / MaxVolume;
                return -0.4 * currentVolumePercent + 1.2;
            }
        }

        public string Name => "Ziguli";

        public decimal Price => 2000;

        public double Weight => 45 + Volume;

        public CarTank()
        {
            Volume = MaxVolume;
        }
        /// <summary>
        /// Слить тоопливо из бака
        /// </summary>
        /// <param name="fuel"></param>
        /// <returns></returns>
        public double Spend(double fuel)
        {
            if (fuel <= Volume)
            {
                Volume -= fuel;
                return 1;
            }
            else
            {
                var WayPercent = Volume / fuel;
                Volume = 0;
                return WayPercent;
            }
        }
    }
}