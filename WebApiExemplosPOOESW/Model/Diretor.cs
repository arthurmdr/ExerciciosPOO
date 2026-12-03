namespace WebApiExemplosPOOESW.Model
{
    public class Diretor:Funcionario
    {
        public override double CalcularSalario(int horasTrabalhadas)
        {
            Salario = horasTrabalhadas * 200;
            return Salario;
        }
    }
}