Console.WriteLine("Digite o primeiro numero");
double num1 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo número");
double num2 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite 1 para realizar a adição dos números");
Console.WriteLine("Digite 2 para realizar a subtração dos números");
Console.WriteLine("Digite 3 para realizar a multiplicação dos números");
Console.WriteLine("Digite 4 para realizar a divisão dos números");
double op = double.Parse(Console.ReadLine());
switch (op)
{
    case 1:
        double soma = num1 + num2;
        Console.WriteLine("A soma dos dois números é de: " +soma);
    break;

    case 2:
        double sub = num1 - num2;
        Console.WriteLine("A subtração dos dois números é de: " +sub);
    break;

    case 3:
        double mult = num1 * num2;
        Console.WriteLine("A multiplicação dos dois números é de: "+mult);
    break;

    case 4:
        double div = num1 / num2;
        Console.WriteLine("A divisão dos dois números é de: "+div);
    break;

    default:
        Console.WriteLine("Você escolheu uma opção inválida");
    break;
}