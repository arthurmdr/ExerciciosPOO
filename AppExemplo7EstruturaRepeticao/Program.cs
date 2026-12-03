double valor, valorTotal = 0;
do
{
    Console.WriteLine("Informe um valor para acumular ou 0 para sair");
    valor = Convert.ToDouble(Console.ReadLine());
    valorTotal += valor;
} while(valor != 0);
Console.WriteLine($"O valor total informado é {valorTotal}");