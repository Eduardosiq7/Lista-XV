/******************************************************************************

Welcome to GDB Online.
GDB online is an online compiler and debugger tool for C, C++, Python, Java, PHP, Ruby, Perl,
C#, OCaml, VB, Swift, Pascal, Fortran, Haskell, Objective-C, Assembly, HTML, CSS, JS, SQLite, Prolog.
Code, Compile, Run and Debug online from anywhere in world.

*******************************************************************************/
using System;
using System.Collections.Generic;

namespace SistemaGerenciamentoMidia
{


 
    public interface IAvaliavel
    {
        void ReceberAvaliacao(int nota);
    }

    public abstract class ItemMidia
    {
        private string titulo;
        private int anoLancamento;
        private double duracao; 

        public ItemMidia(string titulo, int anoLancamento, double duracao)
        {
            this.titulo = titulo;
            this.anoLancamento = anoLancamento;
            this.Duracao = duracao; 
        }


        public string Titulo
        {
            get { return titulo; }
        }

        public int AnoLancamento
        {
            get { return anoLancamento; }
        }

        public double Duracao
        {
            get { return duracao; }
            set
            {
                if (value > 0)
                {
                    duracao = value;
                }
                else
                {
                    Console.WriteLine($"Erro ao definir duração para '{this.titulo}': A duração deve ser positiva.");
                }
            }
        }

        public abstract void Reproduzir();
    }


    public class Filme : ItemMidia, IAvaliavel
    {
        private string diretor;

        public Filme(string titulo, int anoLancamento, double duracao, string diretor) 
            : base(titulo, anoLancamento, duracao)
        {
            this.diretor = diretor;
        }

        public override void Reproduzir()
        {
            Console.WriteLine($"Iniciando o filme: {Titulo} de {diretor}. Duração: {Duracao} minutos.");
        }

        public void ReceberAvaliacao(int nota)
        {
            Console.WriteLine($"O filme {Titulo} recebeu a nota {nota}.");
        }
    }

    public class Musica : ItemMidia, IAvaliavel
    {
        private string artista;

        public Musica(string titulo, int anoLancamento, double duracao, string artista) 
            : base(titulo, anoLancamento, duracao)
        {
            this.artista = artista;
        }


        public override void Reproduzir()
        {
            Console.WriteLine($"Tocando a música: {Titulo} do {artista}. Tempo: {Duracao} minutos.");
        }

        public void ReceberAvaliacao(int nota)
        {
            Console.WriteLine($"A música {Titulo} recebeu {nota} estrelas.");
        }
    }


    public class TestePOOCompleto
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("--- Criando Instâncias ---");
            Filme filme1 = new Filme("Oppenheimer", 2023, 180.0, "Christopher Nolan");
            Musica musica1 = new Musica("Bohemian Rhapsody", 1975, 5.55, "Queen");

            Console.WriteLine("\n--- Teste 1: Polimorfismo com Classe Abstrata (Lista) ---");
            List<ItemMidia> playlist = new List<ItemMidia>();
            playlist.Add(filme1);
            playlist.Add(musica1);

            foreach (ItemMidia item in playlist)
            {
                item.Reproduzir();
            }

            Console.WriteLine("\n--- Teste 2: Polimorfismo com Interface ---");

            IAvaliavel itemAvaliavel;

            itemAvaliavel = filme1;
            itemAvaliavel.ReceberAvaliacao(9);

            itemAvaliavel = musica1;
            itemAvaliavel.ReceberAvaliacao(5);

            Console.WriteLine("\n--- Teste 3: Encapsulamento e Validação ---");

            Console.WriteLine($"Duração atual do filme: {filme1.Duracao}");
            
            Console.WriteLine("Tentando alterar para -10...");
            filme1.Duracao = -10; 

            Console.WriteLine($"Duração final do filme: {filme1.Duracao}"); 
        }
    }
}