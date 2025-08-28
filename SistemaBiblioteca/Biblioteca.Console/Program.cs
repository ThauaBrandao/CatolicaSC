Console.Clear();
Console.WriteLine("---=== Sistema de Biblioteca ===----");

//Cria o objeto 'livro1'
Livro livro1 = new Livro(); //Tipo construído
//Define os valores das propriedades para 'livro1'
livro1.codigo = 67;
livro1.titulo = "O senhor dos Anéis";
livro1.autor = "JRR Tolkien";
livro1.paginas = 1270;
livro1.preco = 120.80;



//Cria o objeto 'livro1'
Livro livro2 = new Livro(); //Tipo construído
//Define os valores das propriedades para 'livro1'
livro2.codigo = 11;
livro2.titulo = "Harry Potter";
livro2.autor = "JK Rolling";
livro2.paginas = 230;
livro2.preco = 65.70;



//Imprime os livros
Console.WriteLine(livro1);
Console.WriteLine(livro2);