double nota;
string resultado;
Console.WriteLine("Informe a nota do aluno: ");
nota = Convert.ToDouble(Console.ReadLine());
//if (nota > 7)
//{
//    resultado = "Aluno aprovado";
//}
//else
//{
//    resultado = "Aluno reprovado";
//}
//Operador Ternário
resultado = (nota > 7) ? "Aluno aprovado": "Aluno reprovado";
Console.WriteLine(resultado);