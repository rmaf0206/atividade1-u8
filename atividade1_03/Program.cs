Console.WriteLine("Digite Seu Nome");
string nome = Console.ReadLine();
Console.WriteLine("Digite a primeira nota");
double nota1 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a segunda nota");
double nota2 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite a terceira nota");
double nota3 = double.Parse(Console.ReadLine());
double media = (nota1 + nota2 + nota3) / 3;
Console.WriteLine("A média das notas foi de: " +media);
if (media>=5)
{
    Console.WriteLine("Parabéns, você foi aprovado");
}
else
{
    Console.WriteLine("Infelizmente você foi reprovado");
}