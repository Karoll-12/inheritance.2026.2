using System;

namespace GeometricFigures.Backend
{
    public class Circle : GeometricFigure
    {
        private double _r;

        public double R
        {
            get => _r;
            set
            {
                _r = value;
                ValidateR();
            }
        }

        public Circle(string name, double r)
        {
            Name = name;
            R = r;
        }

        private void ValidateR()
        {
            if (R <= 0)
                throw new Exception("Radius must be positive");
        }

        public override double GetArea()
        {
            return Math.PI * R * R;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * R;
        }
    }
}