// Seção do programa principal

int op;

while (true)
{
    Console.Clear();                            // system("cls");
    Console.WriteLine("---=== Menu ===---");    // printf("..\n");
    Console.WriteLine("1 - Cadastrar Livro");
    Console.WriteLine("2 - Consultar Livro");
    Console.WriteLine("3 - Excluir Livro");
    Console.WriteLine("1 - Relatório de Livros");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção desejada : ");         // Não pula linha

    op = int.Parse(Console.ReadLine());                    //scanf()

    if (op == 0) break;

    if (op == 1) cadastrarLivro();
}




/**************************************
***        Seção das funções        ***
**************************************/