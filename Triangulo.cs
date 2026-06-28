public class Triangulo
{
    public double _arest1, _arest2, _arest3, _tamanho;

    public void AreaTriangulo()
    {
        Console.Write("Digite o tamanho da primeira aresta: ");
        _arest1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Digite o tamanho da segunda aresta: ");
        _arest2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Digite o tamanho da terceira aresta: ");
        _arest3 = Convert.ToDouble(Console.ReadLine());

        double p = (_arest1 + _arest2 + _arest3) / 2;
        _tamanho = Math.Sqrt(p*(p-_arest1)*(p-_arest2)*(p-_arest3));

        Console.WriteLine($"A área do triângulo é de {_tamanho.ToString("F2")}");
    }
}