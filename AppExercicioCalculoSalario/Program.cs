int anos;
double salario, percentualBonificacao, valorBonificacao;

Console.WriteLine("Informe o salário do funcionário: ");
salario = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Informe os anos de empresa do funcionário: ");
anos = Convert.ToInt32(Console.ReadLine());
percentualBonificacao = (salario < 2000) ? 20 : (salario >= 2000 && salario <= 5000) ? 10 : 5;
percentualBonificacao = (anos > 10) ? percentualBonificacao + 5 : percentualBonificacao;
valorBonificacao = (percentualBonificacao / 100) * salario;
salario += valorBonificacao;
Console.WriteLine($"Percentual de bonificação do funcionário: {percentualBonificacao}%");
Console.WriteLine($"Valor da bonificação do funcionário:R${valorBonificacao}");
Console.WriteLine($"Salário final: R${salario}");