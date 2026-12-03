double valorCompra, valorDesconto, percentualDesconto;
string situacaoCadastro = "";

Console.WriteLine("Informe o valor da compra: ");
valorCompra = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Informe SIM ou NÃO se o cliente está cadastrado na loja");
situacaoCadastro = Console.ReadLine();
percentualDesconto = (valorCompra < 500) ? 5 : (valorCompra >= 500 && valorCompra <= 1000) ? 10 : 15;
percentualDesconto = (situacaoCadastro == "SIM") ? percentualDesconto + 5 : percentualDesconto;
valorDesconto = percentualDesconto/100 * valorCompra;
valorCompra = valorCompra - valorDesconto;
Console.WriteLine($"Percentual de desconto: {percentualDesconto}%");
Console.WriteLine($"Valor do desconto: {valorDesconto}");
Console.WriteLine($"Valor final: R${valorCompra}");