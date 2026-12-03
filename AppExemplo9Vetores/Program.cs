double[] numeros = new double[5];
double valorTotal = 0;
for (int i = 0; i <= numeros.Length; i++)
{
    Console.WriteLine($"Informe o {i + 1}º valor a ser armazenado no vetor de 5 posições: ");
    numeros[i] = Convert.ToDouble(Console.ReadLine());
    valorTotal += numeros[i];
}
Console.WriteLine("Os valores digitados pelo usuário são:");
for (int i = 0; i <= numeros.Length; i++)
{
    Console.WriteLine($"O {i + 1}º valor digitado foi {numeros[i]}");
}
Console.Write($"A soma dos valores digitados é {valorTotal}");