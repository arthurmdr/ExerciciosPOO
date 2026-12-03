double nota1, nota2, mediaNota;
string situacaoAluno = "";
int falta;
Console.WriteLine("Informe a nota 1 do aluno");
nota1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Informe a nota 2 do aluno");
nota2 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Informe o número de faltas do aluno");
falta = Convert.ToInt32(Console.ReadLine());
mediaNota = (nota1 + nota2) / 2;
if ((mediaNota >= 7) && (falta <= 10))
{
    situacaoAluno = "Aluno aprovado";  
}else if ((mediaNota < 7) && (falta <= 10))
{
    situacaoAluno = "Aluno reprovado";
}else if (falta > 10)
{
    situacaoAluno = "Aluno reprovado por faltas";
}
Console.WriteLine($"Média das notas do aluno: {mediaNota}");
Console.WriteLine($"Situação: {situacaoAluno} ");