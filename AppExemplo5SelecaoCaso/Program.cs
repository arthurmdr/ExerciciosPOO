int numero;
string diaSemana="";
Console.WriteLine("Informe um número entre 1 e 7 para saber o dia da semana");
numero = Convert.ToInt32(Console.ReadLine());
switch (numero)
{
    case 1:
        diaSemana = "O número 1 corresponde ao domingo";
        break;
    case 2:
        diaSemana = "O número 2 corresponde a segunda-feira";
        break;
    case 3:
        diaSemana = "O número 3 corresponde a terça-feira";
        break;
    case 4:
        diaSemana = "O número 4 corresponde a quarta-feira";
        break;
    case 5:
        diaSemana = "O número 5 corresponde a quinta-feira";
        break;
    case 6:
        diaSemana = "O número 6 corresponde a sexta-feira";
        break;
    case 7:
        diaSemana = "O número 7 corresponde ao sábado";
        break;
    default:
        Console.WriteLine("Informe um número entre 1 e 7");
        break;
}
Console.WriteLine(diaSemana);