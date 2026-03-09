namespace GeometricFigures.Backend
{
    public class Square : GeometricFigure
    {
        private double _a;

        public double A
        {
            get => _a;
            set
            {
                _a = value;
                ValidateA();
            }
        }

        public Square(string name, double a)
        {
            Name = name;
            A = a;
        }

        private void ValidateA()
        {
            if (A <= 0)
                throw new Exception("Side must be positive");
        }

        public override double GetArea()
        {
            return A * A;
        }

        public override double GetPerimeter()
        {
            return 4 * A;
        }
    }
}