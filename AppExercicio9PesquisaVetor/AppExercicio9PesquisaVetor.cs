int[] numeros = new int[10];
int numeroPesquisa;
int contador = 0;

for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"Insira o {i + 1}º número");
    numeros[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Insira o número para pesquisar: ");
numeroPesquisa = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < 10; i++)
{
    if (numeros[i] == numeroPesquisa)
    {
        contador++;
    }

}

if (contador >= 1)
{
    Console.WriteLine("Número encontrado!");
    Console.WriteLine($"Quantidade de ocorrências: {contador}");
    Console.Write("Ele aparece nas seguintes posições: ");
    for (int i = 0; i < 10; i++)
    {
        if (numeroPesquisa == numeros[i])
        {
            Console.WriteLine($"{i + 1} ");
        }
    }
}
else
{
    Console.WriteLine("Número não encontrado.");
}