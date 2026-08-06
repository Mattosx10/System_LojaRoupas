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
                Console.Write("═══════════════════════════════════════\n");

                switch (opcao)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("╔══════════════════════════════════════════╗");
                        Console.WriteLine("║     Opção 1: Cadastrar Produtos          ║");
                        Console.WriteLine("╚══════════════════════════════════════════╝\n\n");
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
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║                 ROUPAS+                  ║");
            Console.WriteLine("╠══════════════════════════════════════════╣");
            Console.WriteLine("║                                          ║");
            Console.WriteLine("║  Menu:                                   ║");
            Console.WriteLine("║                                          ║");
            Console.WriteLine("║  1. Cadastrar Produtos                   ║");
            Console.WriteLine("║  2. Realizar Venda                       ║");
            Console.WriteLine("║  3. Relatório de Vendas                  ║");
            Console.WriteLine("║  4. Relatório de Vendas por Funcionário  ║");
            Console.WriteLine("║  0. Sair                                 ║");
            Console.WriteLine("║                                          ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");

        } static void CadastroP(ref int cont, ref string[,] cProdutos)
        {
            string codProduto, decProduto, precoProduto, etqProduto;

            Console.Write("- Informe o Codigo do Produto: ");
            codProduto = Console.ReadLine();
            if (VerificarCodigo(codProduto, cProdutos, cont) == true)
            {
                Console.WriteLine("   ╔═══════════════════════════════════════════╗");
                Console.WriteLine("   ║     Código de produto já existente!       ║");
                Console.WriteLine("   ╚═══════════════════════════════════════════╝");
                Console.WriteLine("╔═══════════════════════════════════════════════════╗");
                Console.WriteLine("║  Deseja Atualizar a quantidade do produto? (S/N)  ║ ");
                Console.WriteLine("╚═══════════════════════════════════════════════════╝");
                Console.Write(" \n- Resposta: ");
                string resposta = Console.ReadLine();

                if (resposta.ToUpper() == "S")
                {
                    Console.Write("\n- Informe a Quantidade que deseja adicionar ao estoque do produto: ");
                    string qtdAdicionar = Console.ReadLine();
                    AtualizarQuantidade2(codProduto, cProdutos, qtdAdicionar);
                    Console.Clear();
                    Console.WriteLine("╔═══════════════════════════════════════════╗");
                    Console.WriteLine("║      Produto atualizado com sucesso!      ║");
                    Console.WriteLine("╚═══════════════════════════════════════════╝");
                    cont--;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("╔═══════════════════════════════════════════╗");
                    Console.WriteLine("║            Cadastro cancelado!            ║");
                    Console.WriteLine("╚═══════════════════════════════════════════╝");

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
                
            }
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════╗");
            Console.WriteLine("║ Cadastro de produto realizado com sucesso!║");
            Console.WriteLine("╚═══════════════════════════════════════════╝");
            
        }
        static void RealizarVenda(ref string[,] cProdutos, ref string[,] cVendas, ref int contVendas)
        {
            string[,] cVendasNovo = new string[contVendas, 3];

            Console.Write("- Informe o codigo do produto a ser vendido: ");
            string codProduto = Console.ReadLine();
            if (VerificarCodigo(codProduto, cProdutos, cProdutos.GetLength(0)) == false)
            {
                Console.Clear();
                Console.WriteLine("╔═══════════════════════════════════════════╗");
                Console.WriteLine("║  Produto não encontrado. Tente novamente  ║");
                Console.WriteLine("╚═══════════════════════════════════════════╝");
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
                    Console.Clear();
                    Console.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║   Quantidade em estoque insuficiente para realizar a venda. Tente novamente.  ║");
                    Console.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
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

                
            }
            Console.WriteLine("╔═══════════════════════════════════════════╗");
            Console.WriteLine("║       Venda realizada com sucesso!        ║");
            Console.WriteLine("╚═══════════════════════════════════════════╝");
        }
        static void RelatorioVendas(ref string[,] cVendas, ref int contVendas, string[,] cProdutos)
        {
            double totalVendas = 0;
            Console.WriteLine(" ╔═══════════════════════════════════════╗");
            Console.WriteLine(" ║        RELATÓRIO DE VENDAS            ║");
            Console.WriteLine(" ╚═══════════════════════════════════════╝\n");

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

                for (int linhaProduto = 0; linhaProduto < cProdutos.GetLength(0); linhaProduto++)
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
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("║       Produto  ║ Funcionário ║  Vendas          ║");
            Console.WriteLine("╚═════════════════════════════════════════════════╝\n");
            Console.WriteLine("╔═══════════════════════════════════════════╗");
            for (int l = 0; l < contVendas; l++)
            {
                Console.WriteLine(  RelatorioVendas[l, 0] + "   \t|   " + RelatorioVendas[l, 1] + "   \t|   R$  " + RelatorioVendas[l, 2]);
                Console.WriteLine("╚═════════════════════════════════════════════════╝");
            }
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("   Total de todas as vendas: R$ " + totalVendas );
            Console.WriteLine("╚═════════════════════════════════════════════════╝");
        }
        static void RelatorioVendasFuncionarios(string[,] cVendas, ref int contVendas, string[,] cProdutos, ref string codFuncionario)
        {
            if (contVendas == 0 || cVendas.GetLength(0) == 0)
            {
                Console.WriteLine("\n╔═════════════════════════════════════════════════╗");
                Console.WriteLine("║   - Nenhuma venda registrada no sistema.        ║");
                Console.WriteLine("╚═════════════════════════════════════════════════╝");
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
            Console.WriteLine("╔═════════════════════════════════════════════════╗");
            Console.WriteLine("║     Produto  ║ Funcionário ║ Valor da Venda     ║");
            Console.WriteLine("╚═════════════════════════════════════════════════╝\n\n");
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

                    Console.WriteLine($"    {prodCod}   \t|   {funcCod}   \t|   R$ {valorVenda:F2}");
                    Console.WriteLine("══════════════════════════════════════════════════════════");
                }

            }
            if (!encontrou)
            {
                Console.WriteLine("╔═════════════════════════════════════════════════════════╗");
                Console.WriteLine("║  Nenhuma venda encontrada para o funcionário informado. ║");
                Console.WriteLine("╚═════════════════════════════════════════════════════════╝");
                return;
            }
            double comissao = totalFuncionario * 0.10;
            
            Console.WriteLine($"║  Total de vendas do funcionário: R$ {totalFuncionario:F2} \n");
            Console.WriteLine($"║  Comissão do funcionário 10%: R$ {comissao:F2}            ");
            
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
