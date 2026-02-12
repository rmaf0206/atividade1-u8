Console.WriteLine("Digite um valor em reais");
double reais = double.Parse(Console.ReadLine());
Console.WriteLine("Digite 1 para converter em dólar");
Console.WriteLine("Digite 2 para converter em euro");
Console.WriteLine("Digite 3 para converter em peso argentino");
Console.WriteLine("Digite 4 para converter em iene japonês");
double op = double.Parse(Console.ReadLine());
switch (op)
{
    case 1:
    double dol = reais * 0.19 ;
    Console.WriteLine($"A conversão é igual a: {dol}USD");
    break;
    
    case 2:
    double eur = reais * 0.16;
    Console.WriteLine($"A conversão é igual a: {eur}€");
    break;

    case 3:
    double peso_arg = reais * 270.07;
    Console.WriteLine($"A conversão é igual a: {peso_arg}ARS");
    break;

    case 4:
    double iene_jap = reais * 29.49;
    Console.WriteLine($"A conversão é igual a: {iene_jap}¥");
    break;
    
    default:
    Console.WriteLine("Digite uma opção válida");
    break;
}