double valor, valorTotal = 0;
for (int i = 0; i <= 5; i++)
{
    Console.WriteLine($"Informe o {i+1}º valor");
    valor = Convert.ToDouble(Console.ReadLine());
    valorTotal += valor;
}
Console.WriteLine($"O valor total calculado é {valorTotal}");