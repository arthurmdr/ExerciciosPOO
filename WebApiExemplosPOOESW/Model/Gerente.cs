namespace WebApiExemplosPOOESW.Model
{
    public class Gerente:Funcionario
    {
        public override double CalcularBonificacao()
        {
            double bonificacao = Salario * 0.15;
            return bonificacao;
        }
    }
}