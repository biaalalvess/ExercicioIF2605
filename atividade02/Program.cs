// See https://aka.ms/new-console-template for more information
using System.Numerics;

string nome;
int mes;
double valor;
double total1;
double total2;

Console.WriteLine("Digite o seu primeiro nome: ");
nome = Console.ReadLine();

Console.WriteLine("Qual o seu mes de nascimento: ");
mes = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor total da compra: ");
valor = double.Parse(Console.ReadLine());

if (mes <= 6)
{
    total1 = (valor * 0.10);
    Console.WriteLine($"{nome}, o desconto sera de 10% o total a ser pago é " + total1);
}

else if (mes > 6)
{
    total2 = (valor * 0.05);
    Console.WriteLine($"{nome}, o desconto sera de 5% o total a ser pago é " + total2);
}