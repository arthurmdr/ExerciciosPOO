int[] numeros = new int[10];
int[] contador = new int[3];
int somaPositivos = 0;
int somaNegativos = 0;

for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Informe os 10 números inteiros: ");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
    if (numeros[i] > 0)
    {
        contador[0]++;
        somaPositivos += numeros[i];
    }
    else if (numeros[i] < 0)
    {
        contador[1]++;
        somaNegativos += numeros[i];
    }
    else
    {
        contador[2]++;
    }
}
Console.WriteLine($"Quantidade de números positivos: {contador[0]}");
Console.WriteLine($"Quantidade de números negativos: {contador[1]}");
Console.WriteLine($"Quantidade de zeros: {contador[2]}");
Console.WriteLine($"Soma dos positivos: {somaPositivos}");
Console.WriteLine($"Soma dos negativos: {somaNegativos}");