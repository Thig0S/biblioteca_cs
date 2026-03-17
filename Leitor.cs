namespace Biblioteca2;

public class Leitor
{
    public string Nome = "";
    public byte Idade;
    public string Cpf;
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

    public void AdicionarLivro(Livro livro)
    {
        this.LivrosLeitor.Add(livro);
    }
    public void RemoverLivro(Livro livro)
    {
        this.LivrosLeitor.Remove(livro);
    }
    public void DoarLivro(Livro livroDoado, Leitor leitorDestino)
    {
        leitorDestino.LivrosLeitor.Add(livroDoado);
        this.LivrosLeitor.Remove(livroDoado);
    }
}