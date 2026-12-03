double raio, areaCircunferencia, pi;
Console.WriteLine("Informe um raio");
raio = Convert.ToDouble(Console.ReadLine());
//pi = 3.1415;
//areaCircunferencia = Math.PI * raio * raio;
areaCircunferencia = Math.Round(Math.PI * Math.Pow(raio, 2),2);
Console.WriteLine("A área da circunferência é " + areaCircunferencia);
Console.ReadKey();