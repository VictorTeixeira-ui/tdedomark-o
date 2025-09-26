using System;
using System.Collections.Generic;
using TDEMarkao;

class Program
{

    const int Registrar = 1;
    const int Listar = 2;
    const int Sair = 3;

    static void Main()
    {
        Biblioteca biblioteca = new Biblioteca();
        int opc = 0;

        do
        {
            opc = menuLib();

            switch (opc)
            {
                case Registrar:
                    biblioteca.RegistrarLivro();
                    Pausar();
                    break;

                case Listar:
                    biblioteca.ListaLivros();
                    Pausar();
                    break;

                case Sair:
                    Console.WriteLine("Saindo do sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida, tente novamente.");
                    Pausar();
                    break;
            }

        } while (opc != Sair);
    }

    static int menuLib()
    {
        Console.Clear();
        ExibirCabecalho("Sistema de Cadastro de Livros");
        Console.WriteLine("Selecione uma opção:\n");
        Console.WriteLine("1 - Registrar Livro");
        Console.WriteLine("2 - Exibir Livros");
        Console.WriteLine("3 - Sair");
        Console.WriteLine("===========================================");
        Console.Write("Digite sua opção: ");


        return int.TryParse(Console.ReadLine(), out int opcao) ? opcao : -1;
    }

    static void Pausar()
    {
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();
    }

    static void ExibirCabecalho(string titulo)
    {
        Console.WriteLine("===========================================");
        Console.WriteLine($" {titulo}");
        Console.WriteLine("===========================================");
    }
}

class Livro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Ano { get; set; }

    public Livro(string titulo, string autor, int ano)
    {
        Titulo = titulo;
        Autor = autor;
        Ano = ano;
    }

    public override string ToString()
    {
        return $"{Titulo} - {Autor} ({Ano})";
    }
}


class Biblioteca
{
    private List<Livro> livros = new List<Livro>();

    public void RegistrarLivro()
    {
        Console.Clear();
        Console.WriteLine("=== Registrar Novo Livro ===");

        Console.Write("Título: ");
        string titulo = Console.ReadLine();

        Console.Write("Autor: ");
        string autor = Console.ReadLine();

        Console.Write("Ano de publicação: ");
        int.TryParse(Console.ReadLine(), out int ano);

        Livro novo = new Livro(titulo, autor, ano);
        livros.Add(novo);

        Console.WriteLine("\nLivro cadastrado com sucesso!");
    }

    public void ListaLivros()
    {
        Console.Clear();
        Console.WriteLine("=== Lista de Livros Cadastrados ===\n");

        if (livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro cadastrado.");
            return;
        }

        foreach (var livro in livros)
        {
            Console.WriteLine(livro);
        }
    }
}