int idade;
string senha, resultadoPermissao = "", acessoPermitido;

Console.WriteLine("Insira sua idade para prosseguir com o acesso");
idade = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Insira a senha para prosseguir com o acesso");
senha = Console.ReadLine();
Console.WriteLine("Informe SIM ou NÃO se o usuário possui acesso ao sistema");
acessoPermitido = Console.ReadLine();
resultadoPermissao = (idade >= 18) && (acessoPermitido == "SIM") && (senha == "senha") ? "Acesso Permitido" : "Acesso Negado";
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"Senha: {senha}");
Console.WriteLine($"A conta está ativa? {acessoPermitido}");
Console.WriteLine($"{resultadoPermissao}");