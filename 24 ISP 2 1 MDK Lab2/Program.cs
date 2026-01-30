Console.Write("Введите сторону a:");
double a = double.Parse(Console.ReadLine()!);
Console.Write("Введите сторону b:");
double b = double.Parse(Console.ReadLine()!);
Console.Write("Введите сторону c:");
double c = double.Parse(Console.ReadLine()!);
Console.Write("Введите 1 угол:");
double ang1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите 2 угол:");
double ang2 = double.Parse(Console.ReadLine()!);
Console.Write("Введите 3 угол:");
double ang3 = double.Parse(Console.ReadLine()!);
Triangle newTriangle = new Triangle(a, b, c, ang1 , ang2, ang3);
Console.WriteLine(newTriangle);
abstract class Figure
{
    public abstract double getArea();
    public abstract double getPerimetr();
    public abstract double getHeight();
    public abstract string getType();

}
class Triangle : Figure
{
    private double a;
    private double b;
    private double c;
    private double ang1;
    private double ang2;
    private double ang3;
    public double A
    {
        get { return a; }
        set { if (value > 0) a = value; }
    }
    public double B
    {
        get { return b; }
        set { if (value > 0) b = value; }
    }
    public double C
    {
        get { return c; }
        set { if (value > 0) c = value; }
    }
    public double Ang1
    {
        get { return ang1; }
        set { if (value > 0) ang1 = value; }
    }
    public double Ang2
    {
        get { return ang2; }
        set { if (value > 0) ang2 = value; }
    }
    public double Ang3
    {
        get { return ang3; }
        set { if (value > 0) ang3 = value; }
    }
    public Triangle(double a, double b, double c, double ang1, double ang2, double ang3)
    {
        this.a = a;
        this.b = b;
        this.c = c;
        this.ang1 = ang1;
        this.ang2 = ang2;
        this.ang3 = ang3;
    }
    public override string getType()
    {
        double A = a;
        double B = b;
        double C = c;
        double Ang1 = ang1;
        double Ang2 = ang2;
        double Ang3 = ang3;
        if ((A == C && A == B) || (C == B && C == A) || (B == A && B == C)) return "Равносторонний";
        else if (A == C) return "Равнобедренный";
        else if ((Ang1 == 90) || (Ang2 == 90) || (Ang3 == 90)) return "Прямоугольный";
        else return "Обычный";
    }
    public override double getArea() => (b*2)/2;
    public override double getPerimetr() => a+b+c;
    public override double getHeight() => Math.Sqrt(a*a - Math.Pow(b/2, 2));
    public override string? ToString()
    {
        return $"{getType()} Треугольник со сторонами {A},{B},{C}, площадью {getArea()} и периметром {getPerimetr()} ";
    }
}