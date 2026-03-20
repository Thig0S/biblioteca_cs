namespace Biblioteca2;
internal class Program
{   
    //Thiago Kovalski e Samuel Braz
    List<Livro> livrosLista = new List<Livro>();
    List<Leitor> Leitores = new List<Leitor>();
    Program()
    {
        // cria leitores
        Leitor leitor1 = new Leitor("Luciano Coelho", 17, "1234567");
        Leitor leitor2 = new Leitor("Abc Bolinhas", 12, "11111");

        // cria livros
        Livro l1 = new Livro("O contador de Histórias", "Memórias de vida e música", "Dave Grohl", "Editora1", "Biografia", 2021, "Dura", 300);

        Livro l2 = new Livro("O guia do Mochileiro das Galáxias", "Não entre em pânico", "Douglas Adams", "Editora2", "Ficção Científica", 1979, "Dura", 200);

        Livro l3 = new Livro("Memórias de um legionário", anoPublicacao:2021);
        l3.Escritor = "Dado Villa-Lobos";

        Livro l4 = new Livro();
        l4.Titulo = "O Senhor dos Anéis";
        l4.Escritor = "J.R.R. Tolkien";
        l4.AnoPublicacao = 1954;

        //add os livros a uma lista
        livrosLista.Add(l1);
        livrosLista.Add(l2);
        livrosLista.Add(l3);
        livrosLista.Add(l4);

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


        bool usuarioDesejaSair = false;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine("                   MENU DA BIBLIOTECA                    ");
            Console.WriteLine("=========================================================");
            Console.WriteLine(" 1 - Cadastrar novo Leitor (CRUD)"); //feito 
            Console.WriteLine(" 2 - Listar todos os Leitores (CRUD)"); //feito 
            Console.WriteLine(" 3 - Editar dados de um Leitor (CRUD)"); //feito 
            Console.WriteLine(" 4 - Excluir um Leitor (CRUD)"); //feito 
            Console.WriteLine(" 5 - Incluir um livro para um Leitor"); //feito
            Console.WriteLine(" 6 - Editar um livro específico do Leitor");
            Console.WriteLine(" 7 - Remover um livro de um Leitor (ex: perdido)"); //feito
            Console.WriteLine(" 8 - Doar um livro para outro Leitor"); //feito
            Console.WriteLine(" 9 - Listar TODOS os Leitores e seus respectivos livros"); //feito 
            Console.WriteLine("10 - Listar um Leitor ESPECÍFICO e seus livros"); //feito 
            Console.WriteLine("11 - Pesquisar por um livro específico e mostrar o Leitor");//feito
            Console.WriteLine("12 - Adicionar Livro NOVO");//feito
            Console.WriteLine("14 - Listar todos os livros");//feito
            Console.WriteLine(" 0 - Sair do Sistema"); //feito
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
                case "5":
                    Leitor.IncluirLivroLeitor(Leitores);
                    break;
                case "6":
                    Leitor.EditarLivroDeLeitor(Leitores);
                    break;
                case "7":
                    Leitor.RemoverLivroLeitor(Leitores);
                    break;       
                case "8":
                    Leitor.DoarLivroLeitor(Leitores);    
                    break; 
                case "9":
                    Leitor.ListarLivrosELeitores(Leitores);
                    Console.ReadLine();
                    break;
                case "10":
                    Leitor.ListarLeitorELivroEspecifico(Leitores);
                    break;
                case "11":
                    Leitor.PesquisaLivroAchaLeitor(Leitores);
                    break;
                case "12":
                   livrosLista.Add(CriarNovoLivro());
                   break;
                case "14":
                    ListarLivros(livrosLista);
                    break;
                case "0":
                    Console.WriteLine("Saindo do sistema");
                    usuarioDesejaSair = true;
                    break;
                default:
                    System.Console.WriteLine("Digite uma opcao VALIDA!");
                    break;
            }
            if (usuarioDesejaSair)
            break;
        }
    }
    private static void Main(string[] args)
    {
        _ = new Program();
    }

    public Livro CriarNovoLivro()
    {
        System.Console.WriteLine("Digite o titulo do Livro: ");
        string tituloL = Console.ReadLine();
        
        System.Console.WriteLine("Digite o subTitulo do Livro: ");
        string subTituloL = Console.ReadLine();

        System.Console.WriteLine("Digite o escritor do Livro: ");
        string escritorL = Console.ReadLine();

        System.Console.WriteLine("Digite o editora do Livro: ");
        string editoraL = Console.ReadLine();

        System.Console.WriteLine("Digite o genero do Livro: ");
        string generoL = Console.ReadLine();

        System.Console.WriteLine("Digite o ano de Publicacao do Livro: ");
        int anoPublicacaoL = Convert.ToInt32(Console.ReadLine());

        System.Console.WriteLine("Digite o tipo de capa do Livro: ");
        string tipoDaCapaL = Console.ReadLine();

        System.Console.WriteLine("Digite o ano de Publicacao do Livro: ");
        int numeroDePaginasL = Convert.ToInt32(Console.ReadLine());

        return new Livro(tituloL, subTituloL, escritorL, editoraL, generoL, anoPublicacaoL, tipoDaCapaL, numeroDePaginasL);
    }
    public void ListarLivros(List<Livro> livros)
    {
        foreach(Livro componenteLivro in livros)
        {
            System.Console.WriteLine($"Titulo: {componenteLivro.Titulo}, subtitulo: {componenteLivro.SubTitulo}, \nescritor: {componenteLivro.Escritor}, genero: {componenteLivro.Genero}, ano publicado: {componenteLivro.AnoPublicacao}, numero de paginas: {componenteLivro.NumeroDePaginas}\n");
        }
        Console.ReadLine();
    }
}