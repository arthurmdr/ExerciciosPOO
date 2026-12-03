long telefone;
string endereco, nome;

Console.WriteLine("Insira seu nome: ");
nome = Convert.ToString(Console.ReadLine());
Console.WriteLine("Insira seu numero de telefone: ");
telefone = Convert.ToInt64(Console.ReadLine());
Console.WriteLine("Insira seu endereço: ");
endereco = Convert.ToString(Console.ReadLine());

Console.Write($"Seu nome é {nome}, seu telefone é {telefone} e seu endereço é {endereco}");
Console.ReadKey();