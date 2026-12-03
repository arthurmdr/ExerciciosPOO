namespace WebApiExemplosPOOESW.Model
{
    public class Carro:Veiculo
    {
        public int NumeroPortas {  get; set; }

        public string RetornarDadosCarro()
        {
            return "Dados do Veículo:\r\n" +
                  $"Marca do Veículo: {Marca}\r\n" +
                  $"Modelo do Veículo: {Modelo}\r\n" +
                  $"Ano do Veículo: {Ano}\r\n" +
                  $"Cor do Veículo: {Cor}\r\n" +
                  $"Numero de Portas: {NumeroPortas}";
        }
    }
}