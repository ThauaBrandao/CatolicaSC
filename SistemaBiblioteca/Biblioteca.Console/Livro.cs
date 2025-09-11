public class Livro // livro é a classe
{
    // Propriedades
    public int codigo; // Atributos do livro
    public string titulo;
    public string autor;
    public int paginas;
    public double preco;

    // Metodos

    public Livro(int codigo, string titulo, string autor, int paginas, double preco)
    {
        this.codigo = codigo;
        this.titulo = titulo;
        this.autor = autor;
        this.codigo = codigo;
        this.paginas = paginas;
    }

    public void ImprimirLivro()
    {
        Console.WriteLine($"---Dados do Livro {this.codigo}---");
        Console.WriteLine($"Código        : {this.codigo}"); // this não é obrigatório, mas é uma boa prática
        Console.WriteLine($"Título        : {this.titulo}");
        Console.WriteLine($"Autor         : {this.autor}");
        Console.WriteLine($"N° de Páginas : {this.paginas}");
        Console.WriteLine("-------------------------");
    }
}