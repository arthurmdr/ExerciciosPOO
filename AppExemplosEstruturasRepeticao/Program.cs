double valor, valorTotal=0;
Console.WriteLine("Informe um valor para acumular ou 0 para sair");
valor = Convert.ToDouble(Console.ReadLine());
while (valor != 0)
{
    valorTotal += valor;
    Console.WriteLine("Informe um valor para acumular ou 0 para sair");
    valor = Convert.ToDouble(Console.ReadLine());
}
Console.WriteLine($"O valor total informado é {valorTotal}");