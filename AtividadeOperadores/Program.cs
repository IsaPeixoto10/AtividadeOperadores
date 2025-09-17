// Ex 1
Console.WriteLine("Digite a primeira nota:");
double n1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a segunda nota:");
double n2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a terceira nota:");
double n3 = Convert.ToDouble(Console.ReadLine());

double media = (n1 + n2 + n3) / 3;

Console.WriteLine($"A média das notas é: {media}");

// Ex 2
Console.WriteLine("Digite a temperatura em Celsius:");
double celsius = Convert.ToDouble(Console.ReadLine());

double fahrenheit = (celsius * 9 / 5) + 32;

Console.WriteLine($"{celsius}°C equivalem a {fahrenheit}°F");

// Ex 3
Console.WriteLine("Digite o lado do quadrado:");
double lado = Convert.ToDouble(Console.ReadLine());

double area = lado * lado;

Console.WriteLine($"A área do quadrado é: {area}");

//Ex 4
Console.WriteLine("Digite a base do triângulo:");
double baset = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a altura do triângulo:");
double altura = Convert.ToDouble(Console.ReadLine());

double areaTriangulo = (baset * altura) / 2;

Console.WriteLine($"A área do triângulo é: {areaTriangulo}");

// Ex 5
const double pi = 3.14159;

Console.WriteLine("Digite o raio do círculo:");
double raio = Convert.ToDouble(Console.ReadLine());

double areaCirculo = pi * raio * raio;

Console.WriteLine($"A área do círculo é: {areaCirculo}");

// Ex 6
Console.WriteLine("Digite a largura do retângulo:");
double largura = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a altura do retângulo:");
double alturaRet = Convert.ToDouble(Console.ReadLine());

double perimetro = 2 * (largura + alturaRet);

Console.WriteLine($"O perímetro do retângulo é: {perimetro}");