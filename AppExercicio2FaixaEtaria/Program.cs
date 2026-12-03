int idade;
string classificacaoFaixaEtaria = "", situacaoVoto = "";

Console.WriteLine("Informe a idade da pessoa: ");
idade = Convert.ToInt32(Console.ReadLine());
classificacaoFaixaEtaria = ((idade >= 0 && idade <= 12)) ? "Criança" : ((idade >= 13 && idade <= 17)) ? "Adolescente" : ((idade >= 18) && (idade <= 59)) ? "Adulto" : ((idade >= 60 && idade <= 120)) ? "Idoso" : "Idade inválida";
situacaoVoto = (idade >= 0 && idade < 16) ? "Não pode votar" : ((idade >= 16) && (idade < 18)) || ((idade >= 70 && idade <= 120)) ? "Voto opcional" : ((idade >= 18 && idade <= 69)) ? "Voto obrigatório" : "Idade inválida";
Console.WriteLine($"A idade dessa pessoa é: {idade}");
Console.WriteLine($"A classificação da faixa etária dessa pessoa é: {classificacaoFaixaEtaria}");
Console.WriteLine($"A situação do voto dessa pessoa é: {situacaoVoto}");