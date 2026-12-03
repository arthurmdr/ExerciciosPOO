using Microsoft.AspNetCore.Mvc;
using WebApiExemplosPOOESW.Model;

namespace WebApiExemplosPOOESW.Controllers
{
    public class CarroController : Controller
    {
        [HttpGet("RetornarDadosCarro")]
            public string RetornarDadosCarro(string marcaCarro,
                                             string modeloCarro,
                                             string placaCarro,
                                             string corCarro,
                                             int numeroMarchasCarro,
                                             int anoFabricacaoCarro,
                                             int anoModeloCarro,
                                             double velocidadeCarro,
                                             bool estaLigado,
                                             bool estaDesligado)
        {
            Carro1 carro = new Carro1();
            carro.marca = marcaCarro;
            carro.modelo = modeloCarro;
            carro.placa = placaCarro;
            carro.cor = corCarro;
            carro.numeroMarchas = numeroMarchasCarro;
            carro.anoFabricacao = anoFabricacaoCarro;
            carro.anoModelo = anoModeloCarro;
            carro.velocidade = velocidadeCarro;
            carro.ligado = estaLigado;
            carro.desligado = estaDesligado;

            return $"Dados do veículo\r\n" +
                $"Placa do Carro: {placaCarro}\r\n" +
                $"Marca do Carro: {marcaCarro}\r\n" +
                $"Modelo do Carro: {modeloCarro}\r\n" +
                $"Cor do Carro: {corCarro}\r\n" +
                $"Número de marchas do Carro: {numeroMarchasCarro}\r\n" +
                $"Ano de fabricação do Carro: {anoFabricacaoCarro}\r\n" +
                $"Ano do modelo do Carro: {anoModeloCarro}\r\n" +
                $"Velocidade do Carro: {velocidadeCarro}";
        }

    }
}