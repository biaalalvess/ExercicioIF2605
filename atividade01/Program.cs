// See https://aka.ms/new-console-template for more information
string nome;
int chamada;

Console.WriteLine("Digite o seu nome completo:");
 nome = Console.ReadLine();

Console.WriteLine("Digite o seu numero de chamada: ");
chamada = int.Parse(Console.ReadLine());

if (chamada %2 == 0)
{
    Console.WriteLine($"{nome}, o acesso é liberado as terças e quintas");
}
else if (chamada %2 == 1)
{
    Console.WriteLine($"{nome}, o acesso é liberado as segundas e quartas");
}

