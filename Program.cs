using ATIVIDADE_EAD__04_12_;
Console.Clear();

Produto produto = new Produto();

bool ativo = true;
bool produtoCadastrado = false;

while (ativo)
{
    Console.WriteLine("1 - Cadastrar produto\n2 - Exibir produto\n3 - Exibir valor total em estoque\n4 - Sair");
    Thread.Sleep(500);
    Console.WriteLine("");
    Console.Write("Selecione uma opção: ");
    int opcao = int.Parse(Console.ReadLine());
    Thread.Sleep(500);

    switch (opcao)
    {
        case 1:
            Console.Write("Digite o nome do produto: ");
            produto.Nome = Console.ReadLine();

            Console.Write("Digite o preço do produto: R$");
            produto.Preco = double.Parse(Console.ReadLine());

            Console.Write("Digite a quantidade de produtos: ");
            produto.Quantidade = int.Parse(Console.ReadLine());

            Thread.Sleep(800);

            Console.WriteLine("Produto cadastrado.");
            produtoCadastrado = true;
            Console.WriteLine("");
            break;

        case 2:
            if (produtoCadastrado == false)
            {
                Console.WriteLine("Não há nenhum produto cadastrado.");
                Console.WriteLine("");
                Thread.Sleep(500);
            }
            else
            {
                Console.WriteLine("Dados do produto: ");
                Console.WriteLine($"Nome: {produto.Nome}\nPreço: {produto.Preco}\nQuantidade: {produto.Quantidade}");
                Console.WriteLine("");
                Thread.Sleep(500);
            }
            break;

        case 3:
            if (produtoCadastrado == false)
            {
                Console.WriteLine("Não há nenhum produto cadastrado.");
                Console.WriteLine("");
                Thread.Sleep(500);
            }
            else
            {
                Console.WriteLine($"Valor total em estoque: R${produto.ValorTotal()}");
                Console.WriteLine("");
                Thread.Sleep(500);
            }

            break;

        case 4:
            Console.WriteLine("Programa encerrado.");
            Console.WriteLine("");
            Thread.Sleep(500);
            ativo = false;
            break;
    }
}