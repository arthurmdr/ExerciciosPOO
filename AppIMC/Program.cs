double peso, altura, imc;
string classificacaoImc;

Console.WriteLine("Informe o peso da pessoa");
peso=Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Informe a altura da pessoa");
altura = Convert.ToDouble(Console.ReadLine());

imc = peso / Math.Pow(altura, 2);

if (imc <= 18.5)
{
    classificacaoImc = "Pessoa abaixo do peso";
}else if (imc >18.5 && imc <= 24.9 )
{
    classificacaoImc = "Pessoa com peso normal";
}else if (imc > 24.9 && imc <= 29.9)
{
    classificacaoImc = "Pessoa com sobrepeso";
}else
{
    classificacaoImc = "Pessoa obesa";
}

Console.WriteLine("CLASSIFICAÇÃO DO IMC");
Console.WriteLine($"O IMC desta pessoa é {imc}");
Console.WriteLine($"Elá é classificada como {classificacaoImc}");
Console.ReadKey();