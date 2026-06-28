Funcionario c1 = new Funcionario();

c1._matricula = "00001";
c1._nome = "Joao";
c1._cPF = "010102";
c1._salario = 4500;

Funcionario c2 = new Funcionario();

c2._matricula = "00002";
c2._nome = "Maria";
c2._cPF = "010103";
c2._salario = 3500;

if(c1._salario > c2._salario)
{
    Console.WriteLine($"O funcionário {c1._nome} tem o maior salario");
}
else
    if(c1._salario < c2._salario)
{
    Console.WriteLine($"O funcionário {c2._nome} tem o maior salario");

}
else
{
    Console.WriteLine($"Os funcionários tem o mesmo salario");
}


Triangulo t1 = new Triangulo();
t1.AreaTriangulo();