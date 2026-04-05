namespace Biblioteca2;

public class Leitor
{
    private string nome;
    public string Nome
    {
        get
        {
            return nome;
        }
        private set
        {
            try
            {
                if (!String.IsNullOrEmpty(nome))
                {
                    nome = value?.Trim();
                }
                else
                {
                    throw new Exception("NOME NÃO PODE SER NULO!");
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e);
                Console.ReadLine();
            }
        }
    }
    public byte Idade { get; private set; }
    public string Cpf { get; private set; }
    public List<Livro> LivrosLeitor = new List<Livro>();

    //construtor
    public Leitor()
    {


    }
    public Leitor(string nome, byte idade)
    {
        Nome = nome;
        Idade = idade;

    }

    //construtor 2 + cpf
    public Leitor(string nome, byte idade, string cpf)
    {
        Nome = nome;
        Idade = idade;
        Cpf = cpf;
    }

    public static void EditarLivroDeLeitor(List<Leitor> leitores)
    {
        Console.Clear();
        ListarLivrosELeitores(leitores);
        Console.Write("Digite o CPF do leitor: ");
        string cpf = Console.ReadLine();

        Leitor leitor = null;

        foreach (Leitor l in leitores)
        {
            if (l.Cpf == cpf)
            {
                leitor = l;
                break;
            }
        }

        Console.WriteLine("\nLivros do leitor:");
        foreach (Livro l in leitor.LivrosLeitor)
        {
            Console.WriteLine($"- {l.Titulo}");
        }

        Console.Write("\nDigite o título do livro que deseja editar: ");
        string titulo = Console.ReadLine();

        Livro livro = null;

        foreach (Livro l in leitor.LivrosLeitor)
        {
            if (l.Titulo == titulo)
            {
                livro = l;
                break;
            }
        }

        Console.Clear();
        Console.WriteLine("EDITANDO LIVRO\n");

        Console.Write("Novo título: ");
        livro.Titulo = Console.ReadLine();

        Console.Write("Novo subtítulo: ");
        livro.SubTitulo = Console.ReadLine();

        Console.Write("Novo escritor: ");
        livro.Escritor = Console.ReadLine();

        Console.Write("Nova editora: ");
        livro.Editora = Console.ReadLine();

        Console.Write("Novo gênero: ");
        livro.Genero = Console.ReadLine();

        Console.Write("Novo ano de publicação: ");
        livro.AnoPublicacao = int.Parse(Console.ReadLine());

        Console.Write("Novo tipo da capa: ");
        livro.TipoDaCapa = Console.ReadLine();

        Console.Write("Novo número de páginas: ");
        livro.NumeroDePaginas = int.Parse(Console.ReadLine());

        Console.WriteLine("\nLivro editado com sucesso!");
    }

    public void AdicionarLivro(Livro livro)
    {
        this.LivrosLeitor.Add(livro);
    }

    public static void IncluirLivroLeitor(List<Leitor> leitores)
    {
        Console.Clear();
        ListarLivrosELeitores(leitores);

        System.Console.Write("Digite o cpf do Leitor para incluir o LIVRO: ");
        string cpf = Console.ReadLine();

        Leitor nomeIncluirLivro = null;

        foreach (Leitor leitor in leitores)
        {
            if (leitor.Cpf == cpf)
            {
                nomeIncluirLivro = leitor;
            }
        }
        System.Console.Write("Digite o TITULO do livro para ADICIONAR: ");
        string tituloLivroAdicionado = Console.ReadLine();

        Livro livroAdiconado = new Livro(tituloLivroAdicionado);

        nomeIncluirLivro.AdicionarLivro(livroAdiconado);

        System.Console.WriteLine($"O leitor {nomeIncluirLivro.Nome} teve o livro: {tituloLivroAdicionado} adiconado!");
        Console.ReadLine();
    }

    public void RemoverLivro(Livro livro)
    {
        this.LivrosLeitor.Remove(livro);
    }
    public static void RemoverLivroLeitor(List<Leitor> leitores)
    {
        Console.Clear();
        ListarLivrosELeitores(leitores);

        System.Console.Write("Digite o cpf do Leitor para remover o LIVRO: ");
        string cpf = Console.ReadLine();

        Leitor nomeRemoverLivro = null; //leitor que vai da
        //leitor que vai receber

        foreach (Leitor leitor in leitores)
        {
            if (leitor.Cpf == cpf)
            {
                nomeRemoverLivro = leitor; //livro
            }
        }
        Livro livroRemover = new Livro();

        System.Console.Write("Digite o TITULO do livro para remover: ");
        string tituloLivroRemovido = Console.ReadLine();

        foreach (Livro livro in nomeRemoverLivro.LivrosLeitor)
        {
            if (livro.Titulo == tituloLivroRemovido)
            {
                livroRemover = livro;
                break;
            }
        }

        nomeRemoverLivro.RemoverLivro(livroRemover);

        System.Console.WriteLine($"O leitor {nomeRemoverLivro.Nome} teve o livro: {tituloLivroRemovido} removido!");
        Console.ReadLine();
    }

    public static void DoarLivro(Livro livroDoado, Leitor leitorDoador, Leitor leitorRecebedor)
    {
        leitorDoador.LivrosLeitor.Remove(livroDoado);
        leitorRecebedor.LivrosLeitor.Add(livroDoado);
    }

    public static void DoarLivroLeitor(List<Leitor> leitores)
    {
        Console.Clear();
        ListarLivrosELeitores(leitores);

        System.Console.Write("Digite o cpf do Leitor que vai DOAR o LIVRO: ");
        string cpfDoador = Console.ReadLine(); // armazena o CPF que vai doar o livro

        Leitor leitorDoador = null; //leitor que vai da (la ele)

        foreach (Leitor leitor in leitores)
        {
            if (leitor.Cpf == cpfDoador)
            {
                leitorDoador = leitor; // armazena que vai doar o livro
            }
        }
        Livro LivroDoado = new Livro();

        System.Console.Write("Digite o titulo do LIVRO a ser DOADO: ");
        string tituloLivroRemovido = Console.ReadLine(); //pega o nome do livro doado

        foreach (Livro livro in leitorDoador.LivrosLeitor)
        {
            if (livro.Titulo == tituloLivroRemovido)
            {
                LivroDoado = livro; // salva o livro a ser doado
                break;
            }
        }
        System.Console.Write("Digite o cpf do leitor que vai receber o LIVRO: ");
        string LeitorRecebedor = Console.ReadLine(); //pega o CPF do recebedor do livro

        Leitor leitorRecebedor = null;

        foreach (Leitor leitor in leitores)
        {
            if (leitor.Cpf == LeitorRecebedor)
            {
                leitorRecebedor = leitor; // armazena que vai receber o livro
            }
        }
        DoarLivro(LivroDoado, leitorDoador, leitorRecebedor);
    }

    public static Leitor CadastroLeitor(List<Leitor> leitores)
    {
        while (true)
        {
            System.Console.Write("Digite o NOME do Leitor: ");
            string nome = Console.ReadLine();

            System.Console.Write("Digite a IDADE do Leitor: ");
            byte idade = Convert.ToByte(Console.ReadLine());

            System.Console.Write("Digite o CPF do Leitor: ");
            string cpf = Console.ReadLine();

            if (leitores.Exists(l => l.Cpf == cpf))
            {
                System.Console.WriteLine("O CPF ja esta cadastrado!");
                continue;
            }
            Leitor leitor = new Leitor(nome, idade, cpf);
            return leitor;
        }
    }

    public static void ListarLeitores(List<Leitor> leitores)

    {
        foreach (Leitor l in leitores)
        {
            Console.WriteLine($"NOME: {l.Nome}, IDADE: {l.Idade}, CPF: {l.Cpf}");
        }
    }

    public static List<Leitor> AlterarLeitorCadastro(List<Leitor> leitores)
    {
        ListarLeitores(leitores);
        System.Console.Write("Digite o CPF que deseja alterar o cadastro: ");
        string cpf = Console.ReadLine();

        int i;

        for (i = 0; i < leitores.Count; i++)
        {
            if (leitores[i].Cpf == cpf)
            {
                break;
            }
        }
        System.Console.WriteLine($"Altera o NOME do leitor: {leitores[i].Nome}");
        System.Console.Write("Novo nome: ");
        string novoNome = Console.ReadLine();

        System.Console.WriteLine($"Altera a IDADE do leitor: {leitores[i].Idade}");
        System.Console.Write("Nova idade: ");
        byte novaIdade = Convert.ToByte(Console.ReadLine());

        Leitor novoLeitor = new Leitor(novoNome, novaIdade, cpf);

        leitores[i] = novoLeitor;

        return leitores;
    }

    public static List<Leitor> RemoverLeitor(List<Leitor> leitores)
    {
        ListarLeitores(leitores);

        System.Console.Write("Digite o CPF que deseja remover o cadastro: ");
        string cpf = Console.ReadLine();

        int i;

        for (i = 0; i < leitores.Count; i++)
        {
            if (leitores[i].Cpf == cpf)
            {
                System.Console.WriteLine($"leitor: {leitores[i].Nome} removido com sucesso!");
                leitores.Remove(leitores[i]);
                Console.ReadLine();
            }
        }
        return leitores;
    }

    public static void ListarLivrosELeitores(List<Leitor> leitores)
    {
        foreach (Leitor l in leitores)
        {
            Console.WriteLine($"NOME: {l.Nome}, IDADE: {l.Idade}, CPF: {l.Cpf}");

            Console.WriteLine("Livros:");

            foreach (Livro livro in l.LivrosLeitor)
            {
                Console.WriteLine($" - {livro.Titulo}");
            }

            Console.WriteLine();
        }
    }
    public static void ListarLeitorELivroEspecifico(List<Leitor> leitores)
    {
        ListarLeitores(leitores);

        bool encontrouOCPF = false;

        while (!encontrouOCPF)
        {
            System.Console.Write("Digite o CPF que deseja LISTAR OS LIVROS o cadastro: ");
            string cpf = Console.ReadLine();

            int i;
            for (i = 0; i < leitores.Count; i++)
            {
                if (leitores[i].Cpf == cpf)
                {
                    encontrouOCPF = true;
                    break;
                }
            }
            if (encontrouOCPF)
            {
                System.Console.WriteLine($"O leitor: {leitores[i].Nome}, tem os seguintes livros: ");
                foreach (Livro l in leitores[i].LivrosLeitor)
                {
                    System.Console.WriteLine(l.Titulo);
                }
            }
            else
            {
                System.Console.WriteLine($"Nao foi encontrado um leitor com o CPF: {cpf}\n");
            }
        }
        Console.ReadLine();
    }
    public static void MostarLivros(List<Leitor> leitores)
    {

        foreach (Leitor l in leitores)
        {
            foreach (Livro livro in l.LivrosLeitor)
            {
                Console.WriteLine($" - {livro.Titulo}");
            }
        }
    }
    public static void PesquisaLivroAchaLeitor(List<Leitor> leitores)
    {
        MostarLivros(leitores);

        System.Console.Write("Digite o TITULO Livro para encontrar o Leitor: ");
        string tituloLivro = Console.ReadLine();


        foreach (Leitor leitor in leitores)
        {
            foreach (Livro livro in leitor.LivrosLeitor)
            {
                if (livro.Titulo == tituloLivro)
                {
                    System.Console.WriteLine($"O livro com o titulo {tituloLivro} pertence ao leitor: {leitor.Nome}");
                    Console.ReadLine();
                }
            }
        }
    }
}