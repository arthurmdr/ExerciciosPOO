using AppExercicio1POO.Model;
//Criação do objeto cliente instanciando a classe Cliente
Cliente cliente = new Cliente();

Console.WriteLine("Informe o CPF do Cliente");
cliente.cpf = Console.ReadLine();
Console.WriteLine("Informe o nome do Cliente");
cliente.nome = Console.ReadLine();
Console.WriteLine("Informe a CNH do Cliente");
cliente.cnh = Console.ReadLine();

Console.WriteLine($"Dados do Cliente\r\n" +
    $"Nome: {cliente.nome}\r\n" +
    $"CPF: {cliente.cpf}\r\n" +
    $"CNH: {cliente.cnh}");

Carro carro = new Carro();

Console.WriteLine("Informe o ID do carro");
carro.idCarro = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Informe a placa do carro");
carro.placa = Console.ReadLine();
Console.WriteLine("Informe a fabricante do carro");
carro.fabricante = Console.ReadLine();
Console.WriteLine("Informe o modelo do carro");
carro.modelo = Console.ReadLine();
Console.WriteLine("Informe o ano do carro");
carro.ano = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Informe a cor do carro");
carro.cor = Console.ReadLine();
Console.WriteLine("Informe o valor da díaria do carro");
carro.valorDiaria = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Dados do Carro\r\n" +
    $"Id: {carro.idCarro}\r\n" +
    $"Placa: {carro.placa}\r\n" +
    $"Fabricante: {carro.fabricante}\r\n" +
    $"Modelo: {carro.modelo}\r\n" +
    $"Ano: {carro.ano}\r\n" +
    $"Cor: {carro.cor}\r\n" +
    $"Valor da diária: R${carro.valorDiaria}");