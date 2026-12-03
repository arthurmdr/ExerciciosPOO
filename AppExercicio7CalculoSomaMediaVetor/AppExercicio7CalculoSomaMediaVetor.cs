double[] numeros = new double[10];
double soma = 0;
double menor = double.MaxValue;
double maior = double.MinValue;
double media;


for(int i = 0; i < 10; i++)
{
    Console.WriteLine($"Informe o {i + 1}º número:");
    numeros[i] = Convert.ToDouble(Console.ReadLine());
    maior = Math.Max(maior, numeros[i]);
    menor = Math.Min(menor, numeros[i]);
    soma += numeros[i];
}
media = soma / 10;

Console.WriteLine($"Soma dos números: {soma}");
Console.WriteLine($"Média dos números: {media} ");
Console.WriteLine($"Maior número: {maior}");
Console.WriteLine($"Menor número: {menor}");