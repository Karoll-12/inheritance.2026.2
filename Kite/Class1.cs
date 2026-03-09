namespace Kite
{
    public class Kite : Rhombus
    {
        private double _b;

        public double B
        {
            get => _b;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Side must be positive");
                _b = value;
            }
        }

        public Kite(string name, double a, double b, double d1, double d2)
            : base(name, a, d1, d2)
        {
            B = b;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
    }
}
