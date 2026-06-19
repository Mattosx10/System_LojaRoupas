using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System_LojaRoupas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            int contProduto = 1;
            int contVenda = 0;
            string[,] cProdutos = new string[contProduto, 4];
            string[,] cVendas = new string[contVenda, 3];
            do
            {
                Console.Clear();
                Menu();
                Console.Write("Selecione uma opção: ");
                opcao = int.Parse(Console.ReadLine());
                Console.Write("------------------------------------\n");

                switch (opcao)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("- Opção 1: Cadastrar Produtos\n\n");
                        CadastroP(ref contProduto, ref cProdutos);
                        contProduto++;
                        break;
                    case 2:
                        Console.Clear();
                        contVenda++;
                        Console.WriteLine("- Opção 2: Realizar Venda\n\n");
                        RealizarVenda(ref cProdutos, ref cVendas, ref contVenda);
                        break;
                    case 3:
                        Console.Clear();
                        Console.WriteLine("- Opção 3: Relatório de Vendas\n\n");
                        RelatorioVendas(ref cVendas, ref contVenda, cProdutos);
                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("- Opção 4: Relatório de Vendas por Funcionário");
                        Console.Write("\n- Informe o código do funcionário para gerar o relatório: ");
                        string codigoFuncionario = Console.ReadLine();
                        RelatorioVendasFuncionarios(cVendas, ref contVenda, cProdutos, ref codigoFuncionario);
                        break;
                    case 0:
                        Console.Clear();
                        Console.WriteLine("- Saindo do sistema...");
                        break;
                    default:
                        Console.WriteLine("- Opção inválida. Tente novamente.");
                        break;
                }
                Console.WriteLine("\nPressione qualquer tecla para confirmar...");
                Console.ReadKey();
            } while (opcao != 0);
        }
        static void Menu()
        {
            Console.Write("----------------------------------\n");
            Console.Write("               ROUPAS+\n");
            Console.Write("----------------------------------\n");
            Console.WriteLine("\n Menu:\n");
            Console.WriteLine(" 1. Cadastrar Produtos  \n 2. Realizar Venda  \n 3. Relatório de Vendas  \n 4. Relatório de Vendas por Funcionário  \n 0. Sair \n");
            Console.Write("------------------------------------\n");
        }
        static void CadastroP(ref int cont, ref string[,] cProdutos)
        {
            string codProduto, decProduto, precoProduto, etqProduto;

            Console.Write("- Informe o Codigo do Produto: ");
            codProduto = Console.ReadLine();
            if (VerificarCodigo(codProduto, cProdutos, cont) == true)
            {
                Console.WriteLine("- Código de produto já existente.");
                Console.WriteLine("\n- Deseja Atualizar a quantidade do produto? (S/N)");
                Console.Write("- Resposta: ");
                string resposta = Console.ReadLine();

                if (resposta.ToUpper() == "S")
                {
                    Console.Write("\n- Informe a Quantidade que deseja adicionar ao estoque do produto: ");
                    string qtdAdicionar = Console.ReadLine();
                    AtualizarQuantidade2(codProduto, cProdutos, qtdAdicionar);
                    Console.Write("\n- Produto atualizado com sucesso!");
                    cont--;
                }
                else
                {
                    Console.WriteLine("- Cadastro do produto cancelado.");
                    cont--;
                }
                return;
            }
            else
            {
                string[,] cProdutosNovo = new string[cont, 4];

                Console.Write("\n- Informe a Descrição do Produto: ");
                decProduto = Console.ReadLine();
                Console.Write("\n- Informe o Preço do Produto: ");
                precoProduto = Console.ReadLine();
                Console.Write("\n- Informe a Quantidade em Estoque do Produto: ");
                etqProduto = Console.ReadLine();

                for (int l = 0; l < cProdutos.GetLength(0); l++)
                {
                    for (int c = 0; c < cProdutos.GetLength(1); c++)
                    {
                        cProdutosNovo[l, c] = cProdutos[l, c];
                    }
                }
                cProdutosNovo[cont - 1, 0] = codProduto;
                cProdutosNovo[cont - 1, 1] = decProduto;
                cProdutosNovo[cont - 1, 2] = precoProduto;
                cProdutosNovo[cont - 1, 3] = etqProduto;
                cProdutos = cProdutosNovo;

                Console.WriteLine();
                for (int l = 0; l < cont; l++)
                {
                    for (int c = 0; c < 4; c++)
                    {
                        Console.Write(cProdutos[l, c] + " \t|");
                    }
                    Console.WriteLine();
                    Console.WriteLine("--------------------------------------");
                }
            }
            Console.WriteLine("\n- Cadastro de produto realizado com sucesso!");
        }
        static void RealizarVenda(ref string[,] cProdutos, ref string[,] cVendas, ref int contVendas)
        {
            string[,] cVendasNovo = new string[contVendas, 3];

            Console.Write("- Informe o codigo do produto a ser vendido: ");
            string codProduto = Console.ReadLine();
            if (VerificarCodigo(codProduto, cProdutos, cProdutos.GetLength(0)) == false)
            {
                Console.WriteLine("- Produto não encontrado. Tente novamente");
                contVendas--;
                return;
            }
            else
            {
                Console.Write("\n- Informe o código do funcionário: ");
                string codFuncionario = Console.ReadLine();

                Console.Write("\n- Informe a quantidade do produto vendido: ");
                string qtdVendas = Console.ReadLine();
                if (VerificandoQtd(qtdVendas, cProdutos, codProduto) == false)
                {
                    Console.WriteLine("- Quantidade em estoque insuficiente para realizar a venda. Tente novamente.");
                    contVendas--;
                    return;
                }
                else
                {
                    AtualizarQuantidade(qtdVendas, cProdutos, codProduto);
                }
                for (int l = 0; l < cVendas.GetLength(0); l++)
                {
                    for (int c = 0; c < cVendas.GetLength(1); c++)
                    {
                        cVendasNovo[l, c] = cVendas[l, c];
                    }
                }
                cVendasNovo[contVendas - 1, 0] = codProduto;
                cVendasNovo[contVendas - 1, 1] = codFuncionario;
                cVendasNovo[contVendas - 1, 2] = qtdVendas;
                cVendas = cVendasNovo;

                for (int l = 0; l < contVendas; l++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        Console.Write(cVendas[l, c] + " \t|");
                    }
                    Console.WriteLine();
                    Console.WriteLine("--------------------------------------");
                }
            }
            Console.WriteLine("\n- Venda realizada com sucesso!");
        }
        static void RelatorioVendas(ref string[,] cVendas, ref int contVendas, string[,] cProdutos)
        {
            double totalVendas = 0;

            Console.WriteLine("\n RELATÓRIO DE VENDAS ");
            Console.WriteLine("--------------------------------------------");

            if (contVendas == 0)
            {
                Console.Write("\n- Nenhuma venda foi realizada!");
                return;
            }
            string[,] RelatorioVendas = new string[contVendas, 3];

            for (int l = 0; l < cVendas.GetLength(0); l++)
            {
                for (int c = 0; c < 3; c++)
                {
                    RelatorioVendas[l, c] = cVendas[l, c];
                }
            }
            for (int l = 0; l < contVendas; l++)
            {
                string codProcurado = RelatorioVendas[l, 0];
                int linhaencontrada = -1;

                for (int linhaProduto = 0; linhaProduto < contVendas; linhaProduto++)
                {
                    if (cProdutos[linhaProduto, 0] == codProcurado)
                    {
                        linhaencontrada = linhaProduto;
                        break;
                    }
                }
                if (linhaencontrada != -1)
                {
                    double resultado = (double.Parse(RelatorioVendas[l, 2]) * double.Parse(cProdutos[linhaencontrada, 2]));
                    totalVendas = totalVendas + resultado;
                    RelatorioVendas[l, 2] = (double.Parse(RelatorioVendas[l, 2]) * double.Parse(cProdutos[linhaencontrada, 2])).ToString();
                }
            }
            Console.WriteLine("\nProduto  | Funcionário |  Vendas \n");
            Console.WriteLine("------------------------------------------------");
            for (int l = 0; l < contVendas; l++)
            {
                Console.WriteLine(RelatorioVendas[l, 0] + "   \t|   " + RelatorioVendas[l, 1] + "   \t|   R$  " + RelatorioVendas[l, 2]);
                Console.WriteLine("------------------------------------------------");
            }
            Console.WriteLine("\n--------------------------------------------");
            Console.Write(" Total de todas as vendas: R$ " + totalVendas);
            Console.WriteLine("\n--------------------------------------------");
        }
        static void RelatorioVendasFuncionarios(string[,] cVendas, ref int contVendas, string[,] cProdutos, ref string codFuncionario)
        {
            if (contVendas == 0 || cVendas.GetLength(0) == 0)
            {
                Console.WriteLine("\n- Nenhuma venda registrada no sistema.");
                return;
            }

            int linhas;
            double totalFuncionario = 0;
            bool encontrou = false;

            if (contVendas < cVendas.GetLength(0))
            {
                linhas = contVendas;
            }
            else
            {
                linhas = cVendas.GetLength(0);
            }

            Console.WriteLine($"\n   Relatório de vendas por Funcionário: {codFuncionario}");
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("   Produto  | Funcionário | Valor da Venda");
            Console.WriteLine("--------------------------------------------");
            for (int l = 0; l < linhas; l++)
            {
                string prodCod = cVendas[l, 0];
                string funcCod = cVendas[l, 1];
                string qtdString = cVendas[l, 2];

                if (funcCod == codFuncionario)
                {

                    encontrou = true;
                    int quantidade = 0;
                    int.TryParse(qtdString, out quantidade);

                    double preco = 0;
                    int linhaProduto = -1;
                    for (int produto = 0; produto < cProdutos.GetLength(0); produto++)
                    {
                        if (cProdutos[produto, 0] == prodCod)
                        {
                            linhaProduto = produto;
                            break;
                        }
                    }
                    if (linhaProduto != -1)
                    {
                        string precoString = cProdutos[linhaProduto, 2];
                        double.TryParse(precoString, out preco);

                    }
                    double valorVenda = preco * quantidade;
                    totalFuncionario += valorVenda;

                    Console.WriteLine($"   {prodCod}   \t|   {funcCod}   \t|   R$ {valorVenda:F2}");
                    Console.WriteLine("------------------------------------");
                }

            }
            if (!encontrou)
            {
                Console.WriteLine("\n Nenhuma venda encontrada para o funcionário informado.");
                return;
            }
            double comissao = totalFuncionario * 0.10;

            Console.WriteLine($"\n Total de vendas do funcionário: R$ {totalFuncionario:F2}");
            Console.WriteLine($" Comissão do funcionário 10%: R$ {comissao:F2}");
        }
        static bool VerificarCodigo(string codProduto, string[,] cProdutos, int cont)
        {
            for (int l = 0; l < cProdutos.GetLength(0); l++)
            {
                if (cProdutos[l, 0] == codProduto)
                {
                    return true;
                }
            }
            return false;
        }
        static bool VerificandoQtd(string quantidadeVendas, string[,] cProdutos, string codProduto)
        {
            string codProcurado = codProduto;
            int linhaencontrada = -1;
            for (int l = 0; l < cProdutos.GetLength(0); l++)
            {
                if (cProdutos[l, 0] == codProcurado)
                {
                    linhaencontrada = l;
                    break;
                }
            }
            if (int.Parse(cProdutos[linhaencontrada, 3]) < int.Parse(quantidadeVendas))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        static string AtualizarQuantidade(string quantidadeVendas, string[,] cProdutos, string codProduto)
        {
            string codProcurado = codProduto;
            int linhaEncontrada = -1;

            for (int l = 0; l < cProdutos.GetLength(0); l++)
            {
                if (cProdutos[l, 0] == codProcurado)
                {
                    linhaEncontrada = l;
                    break;
                }
            }
            return cProdutos[linhaEncontrada, 3] = (int.Parse(cProdutos[linhaEncontrada, 3]) - int.Parse(quantidadeVendas)).ToString();
        }
        static string AtualizarQuantidade2(string codProduto, string[,] cProdutos, string quantidadeAdicionar)
        {
            string codProcurado = codProduto;
            int linhaencontrada = -1;
            for (int l = 0; l < cProdutos.GetLength(0); l++)
            {
                if (cProdutos[l, 0] == codProcurado)
                {
                    linhaencontrada = l;
                    break;
                }
            }
            return cProdutos[linhaencontrada, 3] = (int.Parse(cProdutos[linhaencontrada, 3]) + int.Parse(quantidadeAdicionar)).ToString();
        }



    }
}
