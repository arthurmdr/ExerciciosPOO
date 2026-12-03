int[] numeros = new int[10];

for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"Insira o {i + 1}º número inteiro ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("Ordem original dos números inseridos:");
for (int i = 0; i < 10; i++)
{
    Console.Write($"{numeros[i]} ");
}
Console.WriteLine();
Console.WriteLine("Ordem inversa dos números inseridos:");

for (int i = 9; i > -1; i--)
{
    Console.Write($"{numeros[i]} ");
}