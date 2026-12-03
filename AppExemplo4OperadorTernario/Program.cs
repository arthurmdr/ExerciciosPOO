double nota;
string resultado;
Console.WriteLine("Informe a nota do aluno: ");
nota = Convert.ToDouble(Console.ReadLine());
resultado = (nota > 7) ? "Aluno aprovado" : ((nota >= 6 && nota <= 7)) ? "Aluno de recuperação" : "Aluno reprovado";
Console.WriteLine(resultado);