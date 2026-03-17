namespace Biblioteca2;
internal class Program
{
    List<Leitor> Leitores = new List<Leitor>();
    Program()
    {
        // cria leitores
        Leitor leitor1 = new Leitor("Luciano Coelho", 17);
        Leitor leitor2 = new Leitor("Abc Bolinhas", 12);

        // cria livros
        Livro l1 = new Livro("O contador de Histórias", "Memórias de vida e música", "Dave Grohl", "Editora1", "Biografia", 2021, "Dura", 300);

        Livro l2 = new Livro("O guia do Mochileiro das Galáxias", "Não entre em pânico", "Douglas Adams", "Editora2", "Ficção Científica", 1979, "Dura", 200);

        Livro l3 = new Livro("Memórias de um legionário", anoPublicacao:2021);
        l3.Escritor = "Dado Villa-Lobos";

        Livro l4 = new Livro();
        l4.Titulo = "O Senhor dos Anéis";
        l4.Escritor = "J.R.R. Tolkien";
        l4.AnoPublicacao = 1954;

        // adiciona livros aos leitores
        leitor1.AdicionarLivro(l1);
        leitor1.AdicionarLivro(l2);
        leitor1.AdicionarLivro(l3);
        leitor2.AdicionarLivro(l4);

        // não temos a necessidade da variável de instancia para poder criar e adicionar um livro, objeto
        leitor2.AdicionarLivro( new Livro("Cdf", anoPublicacao:2024) );

        // adiciona leitores a lista de leitores
        Leitores.Add(leitor1);
        Leitores.Add(leitor2);
        Leitores.Add(new Leitor("Joãozinho", 10));
        Leitores.Add(new Leitor("samuelzinho", 10, "123456"));
        Leitores.Add(new Leitor("Thiago", 20, "01390011909"));

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine("                   MENU DA BIBLIOTECA                    ");
            Console.WriteLine("=========================================================");
            Console.WriteLine(" 1 - Cadastrar novo Leitor (CRUD)");
            Console.WriteLine(" 2 - Listar todos os Leitores (CRUD)");
            Console.WriteLine(" 3 - Editar dados de um Leitor (CRUD)");
            Console.WriteLine(" 4 - Excluir um Leitor (CRUD)");
            Console.WriteLine(" 5 - Incluir um livro para um Leitor");
            Console.WriteLine(" 6 - Editar um livro específico do Leitor");
            Console.WriteLine(" 7 - Remover um livro de um Leitor (ex: perdido)");
            Console.WriteLine(" 8 - Doar um livro para outro Leitor");
            Console.WriteLine(" 9 - Listar TODOS os Leitores e seus respectivos livros");
            Console.WriteLine("10 - Listar um Leitor ESPECÍFICO e seus livros");
            Console.WriteLine("11 - Pesquisar por um livro específico e mostrar o Leitor");
            Console.WriteLine(" 0 - Sair do Sistema");
            Console.WriteLine("=========================================================");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();
            Console.WriteLine(); 

            switch (opcao)
            {
                case "1":
                    Leitor novoLeitor = Leitor.CadastroLeitor(Leitores);
                    Leitores.Add(novoLeitor);
                    break;
                    
                case "2":
                    Leitor.ListarLeitores(Leitores);
                    Console.ReadLine();
                    break;
                    
                case "3":
                    List<Leitor> novosLeitores = Leitor.AlterarLeitorCadastro(Leitores);
                    Leitores = novosLeitores;
                    break;
                    
                case "4":
                    List<Leitor> removidoLeitor = Leitor.RemoverLeitor(Leitores);
                    Leitores = removidoLeitor;
                    break;

                case "0":
                    Console.WriteLine("Saindo do sistema");
                    break;
            }
        }
    }
    private static void Main(string[] args)
    {
        _ = new Program();
    }
}