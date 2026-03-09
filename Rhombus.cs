namespace GeometricFigures.Backend
{
    public class Rhombus : GeometricFigure
    {
        public double A { get; set; }
        public double D1 { get; set; }
        public double D2 { get; set; }

        public Rhombus(string name, double a, double d1, double d2) : base(name)
        {
            A = a;
            D1 = d1;
            D2 = d2;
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
