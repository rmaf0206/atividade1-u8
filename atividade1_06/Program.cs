Console.WriteLine("Digite uma temperatura em Celsius");
double celsius = double.Parse(Console.ReadLine());
Console.WriteLine("Digite 1 para Fahrenheit");
Console.WriteLine("Digite 2 para Kelvin");
double op = double.Parse(Console.ReadLine());
switch (op)
{
    case 1:
    double fah = (celsius * 9/5) +32;
    Console.WriteLine($"A conversão de {celsius}°C para Fahrenheit é de {fah}°F");
    break;

    case 2:
    double k = celsius + 273.15;
    Console.WriteLine($"A conversão de {celsius}°C para Kelvin é de {k}°K");
    break;

    default:
    Console.WriteLine("Digite uma opção válida por favor");
    break;
}