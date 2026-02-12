Console.WriteLine("Digite um valor em Celsius para converter em Fahrenheit");
double celsius = double.Parse(Console.ReadLine());
double conv = (celsius * 9/5) + 32;
Console.WriteLine($"{celsius}°C são {conv}°F");