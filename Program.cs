using System;
using System.Collections.Generic;
using System.Linq;

namespace Estacionamento
{
    class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public DateTime HoraEntrada { get; set; }
    }

    class Program
    {
        static List<Veiculo> veiculos = new List<Veiculo>();
        static int totalVagas = 10;

        static void Main(string[] args)
        {
            int opcao;
            
            do
            {
                Console.Clear();
                Console.WriteLine("=== ESTACIONAMENTO ===");
                Console.WriteLine("1 - Entrada");
                Console.WriteLine("2 - Saída");
                Console.WriteLine("3 - Listar");
                Console.WriteLine("4 - Vagas");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");
                opcao = int.Parse(Console.ReadLine());
                
                switch (opcao)
                {
                    case 1: Entrada(); break;
                    case 2: Saida(); break;
                    case 3: Listar(); break;
                    case 4: Vagas(); break;
                }
                
                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione Enter...");
                    Console.ReadLine();
                }
                
            } while (opcao != 0);
        }
        
        static void Entrada()
        {
            if (veiculos.Count >= totalVagas)
            {
                Console.WriteLine("Estacionamento lotado!");
                return;
            }
            
            Console.Write("Placa: ");
            string placa = Console.ReadLine().ToUpper();
            
            if (veiculos.Any(v => v.Placa == placa))
            {
                Console.WriteLine("Placa já cadastrada!");
                return;
            }
            
            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();
            
            Console.Write("Hora entrada (HH:MM): ");
            DateTime hora = DateTime.Parse(Console.ReadLine());
            
            veiculos.Add(new Veiculo { Placa = placa, Modelo = modelo, HoraEntrada = hora });
            Console.WriteLine("Veículo cadastrado!");
        }
        
        static void Saida()
        {
            Console.Write("Placa: ");
            string placa = Console.ReadLine().ToUpper();
            
            Veiculo veiculo = veiculos.FirstOrDefault(v => v.Placa == placa);
            
            if (veiculo == null)
            {
                Console.WriteLine("Veículo não encontrado!");
                return;
            }
            
            Console.Write("Hora saída (HH:MM): ");
            DateTime horaSaida = DateTime.Parse(Console.ReadLine());
            
            TimeSpan tempo = horaSaida - veiculo.HoraEntrada;
            int horas = (int)Math.Ceiling(tempo.TotalHours);
            if (horas == 0) horas = 1;
            
            double valor;
            if (horas <= 1) valor = 10;
            else if (horas <= 3) valor = 20;
            else valor = 35;
            
            Console.WriteLine($"\nTempo: {tempo.Hours}h{tempo.Minutes}m");
            Console.WriteLine($"Valor: R$ {valor}");
            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Modelo: {veiculo.Modelo}");
            
            veiculos.Remove(veiculo);
            Console.WriteLine("\nSaída registrada!");
        }
        
        static void Listar()
        {
            if (veiculos.Count == 0)
            {
                Console.WriteLine("Nenhum veículo estacionado.");
                return;
            }
            
            Console.WriteLine("\nVeículos estacionados:");
            foreach (var v in veiculos)
            {
                Console.WriteLine($"{v.Placa} - {v.Modelo} - Entrada: {v.HoraEntrada:HH:mm}");
            }
        }
        
        static void Vagas()
        {
            int ocupadas = veiculos.Count;
            int livres = totalVagas - ocupadas;
            
            Console.WriteLine($"\nTotal de vagas: {totalVagas}");
            Console.WriteLine($"Vagas ocupadas: {ocupadas}");
            Console.WriteLine($"Vagas livres: {livres}");
        }
    }
}