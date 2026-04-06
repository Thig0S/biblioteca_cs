namespace Biblioteca2;

public class Livro
{
    private string _titulo;
    public string Titulo
    {
        get { return _titulo; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Título não pode ser vazio!");

            _titulo = value.Trim();
        }
    }

    private string _subtitulo;
    public string SubTitulo
    {
        get { return _subtitulo; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Subtítulo não pode ser vazio!");

            _subtitulo = value.Trim();
        }
    }

    private string _escrito;
    public string Escritor
    {
        get { return _escrito; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Escritor não pode ser vazio!");

            _escrito = value.Trim();
        }
    }

    private int _isbn;
    public int Isbn
    {
        get { return _isbn; }
        private init
        {
            if (value < 0)
                throw new Exception("ISBN não pode ser negativo!");

            _isbn = value;
        }
    }

    private string _editora;
    public string Editora
    {
        get { return _editora; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Editora não pode ser vazio!");

            _editora = value.Trim();
        }
    }

    private string _genero;
    public string Genero
    {
        get { return _genero; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Gênero não pode ser vazio!");

            _genero = value.Trim();
        }
    }

    private int _anoPublicacao;
    public int AnoPublicacao
    {
        get { return _anoPublicacao; }
        private set
        {
            if (value < 0)
                throw new Exception("Ano de publicação não pode ser negativo!");

            _anoPublicacao = value;
        }
    }

    private string _tipoDaCapa;
    public string TipoDaCapa
    {
        get { return _tipoDaCapa; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Tipo da capa não pode ser vazio!");

            _tipoDaCapa = value.Trim();
        }
    }

    private int _numeroDePaginas;
    public int NumeroDePaginas
    {
        get => _numeroDePaginas;
        private set
        {
            if (value < 0)
                throw new Exception("Número de páginas não pode ser negativo!");

            _numeroDePaginas = value;
        }
    }
    //construtor
    public Livro()
    {

    }
    public Livro(string titulo)
    {
        this.Titulo = titulo;
    }
    public Livro(string titulo = "", string subTitulo = "", string escritor = "",
             string editora = "", string genero = "", int anoPublicacao = 0,
             string tipoDaCapa = "", int numeroDePaginas = 0)
    {
        Titulo = titulo;
        SubTitulo = subTitulo;
        Escritor = escritor;
        Editora = editora;
        Genero = genero;
        AnoPublicacao = anoPublicacao;
        TipoDaCapa = tipoDaCapa;
        NumeroDePaginas = numeroDePaginas;
    }
    public static void ModificarLivro(Livro l, string titulo = "", string subTitulo = "", string escritor = "",
             string editora = "", string genero = "", int anoPublicacao = 0,
             string tipoDaCapa = "", int numeroDePaginas = 0)
    {
        l.Titulo = titulo;
        l.SubTitulo = subTitulo;
        l.Escritor = escritor;
        l.Editora = editora;
        l.Genero = genero;
        l.AnoPublicacao = anoPublicacao;
        l.TipoDaCapa = tipoDaCapa;
        l.NumeroDePaginas = numeroDePaginas;
    }
}