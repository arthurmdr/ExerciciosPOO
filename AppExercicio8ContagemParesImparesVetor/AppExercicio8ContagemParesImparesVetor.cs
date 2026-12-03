int[] numeros = new int[10];
int contador = 0;
int somaPares = 0;
int somaImpares = 0;

for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"Insira o {i + 1}º número");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
    contador = (numeros[i] % 2 == 0) ? contador + 1 : contador;
    somaPares = (numeros[i] % 2 == 0) ? somaPares += numeros[i] : somaPares;
    somaImpares = (numeros[i] % 2 != 0) ? somaImpares += numeros[i] : somaImpares; 
}

Console.WriteLine($"Quantidade de números pares: {contador}");
Console.WriteLine($"Quantidade de números ímpares: {10 - contador}");
Console.WriteLine($"Soma dos números pares: {somaPares}");
Console.WriteLine($"Soma dos números ímpares: {somaImpares}");