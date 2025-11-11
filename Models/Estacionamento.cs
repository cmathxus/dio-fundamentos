namespace Fundamentos.Models
{
  public class Estacionamento
  {
    private decimal precoInicial = 0;
    private decimal precoPorHora = 0;
    private List<string> veiculos = new List<string>();

    public Estacionamento(decimal precoInicial, decimal precoPorHora)
    {
      this.precoInicial = precoInicial;
      this.precoPorHora = precoPorHora;
    }

    public void AdicionarVeiculo()
    {
      Console.WriteLine("Digite a placa do veículo para estacionar:");
      string placa = Console.ReadLine();

      if (!veiculos.Any(x => x.ToUpperInvariant() == placa.ToUpperInvariant()))
      {
        veiculos.Add(placa);
        Console.WriteLine("Veículo estacionado com sucesso");
      }
      else
      {
        Console.WriteLine("Veículo já está estacionado.");
      }
    }

    public void RemoverVeiculo()
    {
      Console.WriteLine("Digite a placa do veículo para remover:");
      string placa = Console.ReadLine();

      if (!veiculos.Any(x => x.ToUpperInvariant() == placa.ToUpperInvariant()))
      {
        Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente");
      }
      else
      {
        Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");

        decimal qtdHoras = decimal.Parse(Console.ReadLine());

        decimal valorTotal = precoInicial + (precoPorHora * qtdHoras);

        veiculos.Remove(placa);

        Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
      }
    }

    public void ListarVeiculos()
    {
      if (!veiculos.Any())
      {
        Console.WriteLine("Não há veículos estacionados.");
      }
      else
      {
        Console.WriteLine("Os veículos estacionados são:");

        foreach (var item in veiculos)
        {
          System.Console.WriteLine("Placa: " + item);
        }
      }
    }
  }
}