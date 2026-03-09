namespace GeometricFigures.Backend
{
    public class Rhombus : Square
    {
        private double _d1;
        private double _d2;

        public double D1
        {
            get => _d1;
            set
            {
                _d1 = value;
                ValidateD1();
            }
        }

        public double D2
        {
            get => _d2;
            set
            {
                _d2 = value;
                ValidateD2();
            }
        }

        public Rhombus(string name, double a, double d1, double d2) : base(name, a)
        {
            D1 = d1;
            D2 = d2;
        }

        private void ValidateD1()
        {
            if (D1 <= 0)
                throw new Exception("Diagonal 1 must be positive");
        }

        private void ValidateD2()
        {
            if (D2 <= 0)
                throw new Exception("Diagonal 2 must be positive");
        }

        public override double GetArea()
        {
            return (D1 * D2) / 2;
        }

        public override double GetPerimeter()
        {
            return 4 * A;
        }
    }
}