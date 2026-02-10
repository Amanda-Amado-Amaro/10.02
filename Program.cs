using _01._02;
Triangulo trianguloUm = new Triangulo();
Triangulo trianguloDois = new Triangulo();

Console.WriteLine("Entre com os valores do triangulo A");
trianguloUm.A = double.Parse(Console.ReadLine());
trianguloUm.B = double.Parse(Console.ReadLine());
trianguloUm.C = double.Parse(Console.ReadLine());

double AreaUm = trianguloUm.Area();

Console.WriteLine("Entre com os valores do triangulo B");
trianguloDois.A = double.Parse(Console.ReadLine());
trianguloDois.B = double.Parse(Console.ReadLine());
trianguloDois.C = double.Parse(Console.ReadLine());

double AreaDois = trianguloDois.Area();

Console.WriteLine($"a area do triangulo A é:{AreaUm}");
Console.WriteLine($"a area do triangulo B é:{AreaDois}");



if (AreaUm < AreaDois)
{
    Console.WriteLine($"a area do triangulo B é maior");
}
else
{
    Console.WriteLine($"a area do triangulo A é maior");
}