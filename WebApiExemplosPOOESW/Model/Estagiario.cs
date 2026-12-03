namespace WebApiExemplosPOOESW.Model
{
    public class Estagiario:Funcionario
    {
        public override double CalcularSalario(int horasTrabalhadas)
        {
            Salario = horasTrabalhadas * 50;
            return Salario;
        }
    }
}