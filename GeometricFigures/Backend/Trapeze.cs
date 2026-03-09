using System;

namespace GeometricFigures.Backend
{
    public class Trapeze : Triangle
    {
        private double _d;

        public double D
        {
            get => _d;
            set
            {
                _d = value;
                ValidateD();
            }
        }

        public Trapeze(string name, double a, double b, double c, double d, double h)
            : base(name, a, b, c, h)
        {
            D = d;
        }

        private void ValidateD()
        {
            if (D <= 0)
            {
                throw new Exception("Side D must be positive");
            }
        }

        public override double GetArea()
        {
            return (A + B) * H;
        }

        public override double GetPerimeter()
        {
            return A + B + C + D;
        }
    }
}