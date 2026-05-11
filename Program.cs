Console.Write("Введите число 1: ");
int? num1 = int.Parse(Console.ReadLine());

Console.Write("Введите число 2: ");
int? num2 = int.Parse(Console.ReadLine());



Console.Write("Введите оператор: ");
string? numop = Console.ReadLine();
if (numop.Contains('+'))
     Console.WriteLine($"{num1 + num2}: результат");
if (numop.Contains('-'))
    Console.WriteLine($"{num1 - num2}: результат");
if (numop.Contains('*'))
    Console.WriteLine($"{num1 * num2}: результат");
if (numop.Contains('/'))
        Console.WriteLine($"{num1 / num2}: результат");