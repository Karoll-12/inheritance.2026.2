namespace GeometricFigures.Backend
{
    public class Triangle : Rectangle
    {
        private double _c;
        private double _h;

        public double C
        {
            get => _c;
            set
            {
                _c = value;
                ValidateC();
            }
        }

        public double H
        {
            get => _h;
            set
            {
                _h = value;
                ValidateH();
            }
        }

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            C = c;
            H = h;
        }

        private void ValidateC()
        {
            if (C <= 0)
                throw new Exception("Side C must be positive");
        }

        private void ValidateH()
        {
            if (H <= 0)
                throw new Exception("Height must be positive");
        }

        public override double GetArea()
        {
            return (B * H) / 2;
        }

        public override double GetPerimeter()
        {
            return A + B + C;
        }
    }
}