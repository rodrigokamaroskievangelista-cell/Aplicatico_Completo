namespace aula01
{
    internal class Tabelas
    {
        // =================================
        // FUNÇÃO PARA LER NÚMEROS
        // =================================

        #region LerNumero
        private static int LerNumero()
        {
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Digite apenas números: ");
            }

            return numero;
        }
        #endregion

        #region LerDecimal
        private static double LerDecimal()
        {
            double numero;

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Digite apenas números: ");
            }

            return numero;
        }
        #endregion

        // =================================
        // MENU DE TABELAS
        // =================================

        private static ConsoleKeyInfo MenuOpcoesExibir()
        {
            Console.Clear();

            Console.WriteLine("### Menu de Tabelas ###");
            Console.WriteLine();
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Identificação de Gênero");
            Console.WriteLine("2. Investigação Criminal");
            Console.WriteLine("3. Cálculo de Combustível");
            Console.WriteLine("4. Troca de Valores");

            Console.WriteLine();
            Console.Write("Opção: ");

            return Console.ReadKey(intercept: true);
        }

        public static void Iniciar()
        {
            ConsoleKeyInfo tecla;

            do
            {
                tecla = MenuOpcoesExibir();

                switch (tecla.KeyChar)
                {
                    case '0':
                        break;

                    case '1':
                        TabelaGenero.Iniciar();
                        break;

                    case '2':
                        TabelaInvestigacaoCriminal.Iniciar();
                        break;

                    case '3':
                        TabelaCombustivel.Iniciar();
                        break;

                    case '4':
                        TrocaDevalores.Iniciar();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Tente novamente.");
                        Console.ReadKey();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        #region Identificação de Gênero
        internal class TabelaGenero
        {
            public static void Iniciar()
            {
                Console.Clear();

                Console.WriteLine("### Tabela de Identificação de Gênero ###");
                Console.WriteLine();

                Console.WriteLine("1. Masculino");
                Console.WriteLine("2. Feminino");
                Console.WriteLine("3. Outro");

                Console.WriteLine();
                Console.Write("Opção: ");

                ConsoleKeyInfo opcao = Console.ReadKey(intercept: true);

                Console.WriteLine();
                Console.WriteLine();

                switch (opcao.KeyChar)
                {
                    case '1':
                        Console.WriteLine("Masculino");
                        break;

                    case '2':
                        Console.WriteLine("Feminino");
                        break;

                    case '3':
                        Console.WriteLine("Outro");
                        break;

                    default:
                        Console.WriteLine("Opção inválida");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
        #endregion

        #region Investigação Criminal
        internal class TabelaInvestigacaoCriminal
        {
            public static void Iniciar()
            {
                Console.Clear();

                Console.WriteLine("Tabela de Investigação Criminal");
                Console.WriteLine();

                int respostasPositivas = 0;

                Console.WriteLine("Responda às perguntas:");
                Console.WriteLine("1 - Sim");
                Console.WriteLine("2 - Não");
                Console.WriteLine();

                Console.Write("1. Telefonou para a vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("2. Esteve no local do crime? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("3. Mora perto da vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("4. Devia para a vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("5. Já trabalhou com a vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.WriteLine();
                Console.WriteLine("-----------------------------------");
                Console.WriteLine($"Respostas positivas: {respostasPositivas}");
                Console.WriteLine("-----------------------------------");

                string classificacao;

                if (respostasPositivas == 2)
                {
                    classificacao = "Suspeita";
                }
                else if (respostasPositivas >= 3 && respostasPositivas <= 4)
                {
                    classificacao = "Cúmplice";
                }
                else if (respostasPositivas == 5)
                {
                    classificacao = "Assassino(a)";
                }
                else
                {
                    classificacao = "Inocente";
                }

                Console.WriteLine();
                Console.WriteLine($"Classificação: {classificacao}");

                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
        #endregion

        #region Posto de Combustivel
        internal class TabelaCombustivel

        {
            public static void Iniciar()
            {
                Console.Clear();

            Console.WriteLine("### Menu de Tabelas ###");
            Console.WriteLine();
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Identificação de Gênero");
            Console.WriteLine("2. Investigação Criminal");
            Console.WriteLine("3. Cálculo de Combustível");
            Console.WriteLine("4. Troca de Valores");

            Console.WriteLine();
            Console.Write("Opção: ");

            return Console.ReadKey(intercept: true);
        }

        public static void Iniciar()
        {
            ConsoleKeyInfo tecla;

            do
            {
                tecla = MenuOpcoesExibir();

                switch (tecla.KeyChar)
                {
                    case '0':
                        break;

                    case '1':
                        TabelaGenero.Iniciar();
                        break;

                    case '2':
                        TabelaInvestigacaoCriminal.Iniciar();
                        break;

                    case '3':
                        TabelaCombustivel.Iniciar();
                        break;

                    case '4':
                        TrocaDevalores.Iniciar();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Tente novamente.");
                        Console.ReadKey();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        #region Identificação de Gênero
        internal class TabelaGenero
        {
            public static void Iniciar()
            {
                Console.Clear();

                Console.WriteLine("### Tabela de Identificação de Gênero ###");
                Console.WriteLine();

                Console.WriteLine("1. Masculino");
                Console.WriteLine("2. Feminino");
                Console.WriteLine("3. Outro");

                Console.WriteLine();
                Console.Write("Opção: ");

                ConsoleKeyInfo opcao = Console.ReadKey(intercept: true);

                Console.WriteLine();
                Console.WriteLine();

                switch (opcao.KeyChar)
                {
                    case '1':
                        Console.WriteLine("Masculino");
                        break;

                    case '2':
                        Console.WriteLine("Feminino");
                        break;

                    case '3':
                        Console.WriteLine("Outro");
                        break;

                    default:
                        Console.WriteLine("Opção inválida");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
        #endregion

        #region Investigação Criminal
        internal class TabelaInvestigacaoCriminal
        {
            public static void Iniciar()
            {
                Console.Clear();

                Console.WriteLine("Tabela de Investigação Criminal");
                Console.WriteLine();

                int respostasPositivas = 0;

                Console.WriteLine("Responda às perguntas:");
                Console.WriteLine("1 - Sim");
                Console.WriteLine("2 - Não");
                Console.WriteLine();

                Console.Write("1. Telefonou para a vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("2. Esteve no local do crime? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("3. Mora perto da vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("4. Devia para a vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.Write("5. Já trabalhou com a vítima? ");
                if (LerNumero() == 1)
                    respostasPositivas++;

                Console.WriteLine();
                Console.WriteLine("-----------------------------------");
                Console.WriteLine($"Respostas positivas: {respostasPositivas}");
                Console.WriteLine("-----------------------------------");

                string classificacao;

                if (respostasPositivas == 2)
                {
                    classificacao = "Suspeita";
                }
                else if (respostasPositivas >= 3 && respostasPositivas <= 4)
                {
                    classificacao = "Cúmplice";
                }
                else if (respostasPositivas == 5)
                {
                    classificacao = "Assassino(a)";
                }
                else
                {
                    classificacao = "Inocente";
                }

                Console.WriteLine();
                Console.WriteLine($"Classificação: {classificacao}");

                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
        #endregion

        #region Posto de Combustivel
        internal class TabelaCombustivel

        {
            public static void Iniciar()
            {
                Console.Clear();

                Console.WriteLine("## Posto de Combustível do Jorgin ###");
                Console.WriteLine();

                Console.WriteLine("1. Etanol");
                Console.WriteLine("2. Gasolina");
                Console.Write("\nSelecione o tipo de combustível: ");

                int opcao = LerNumero();

                string combustivel = "";
                double descontoPercentual = 0;

                if (opcao == 1 || opcao == 2)
                {
                    if (opcao == 1)
                        combustivel = "Etanol";
                    else
                        combustivel = "Gasolina";

                    Console.WriteLine();
                    Console.WriteLine($"Combustível selecionado: {combustivel}");

                    Console.Write("\nInforme a quantidade de litros vendidos: ");
                    double litros = LerDecimal();

                    Console.Write("Informe o preço unitário do combustível: R$ ");
                    double precoUnitario = LerDecimal();

                    if (opcao == 1)
                    {
                        if (litros <= 20)
                            descontoPercentual = 0.03;
                        else
                            descontoPercentual = 0.05;
                    }
                    else
                    {
                        if (litros <= 20)
                            descontoPercentual = 0.04;
                        else
                            descontoPercentual = 0.06;
                    }

                    double valorTotal = litros * precoUnitario;
                    double valorDesconto = valorTotal * descontoPercentual;
                    double valorPagar = valorTotal - valorDesconto;

                    Console.WriteLine("\n-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
                    Console.WriteLine("             RESUMO DA COMPRA");
                    Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");

                    Console.WriteLine($"Código do combustível: {opcao}");
                    Console.WriteLine($"Nome do combustível: {combustivel}");
                    Console.WriteLine($"Quantidade de litros: {litros:F2} L");
                    Console.WriteLine($"Preço unitário: R$ {precoUnitario:F2}");
                    Console.WriteLine($"Valor total da compra: R$ {valorTotal:F2}");
                    Console.WriteLine($"Percentual de desconto: {descontoPercentual:P0}");
                    Console.WriteLine($"Valor do desconto: R$ {valorDesconto:F2}");
                    Console.WriteLine($"Valor total a pagar: R$ {valorPagar:F2}");
                }
                else
                {
                    Console.WriteLine("\nOpção inválida.");
                }

                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        #endregion

            internal class TrocaDevalores
            {
                public static void Iniciar()
                {
                    Console.Clear();
                    Console.WriteLine("### TROCA DE VALORES INICIADO ###");
                    Console.WriteLine();

                    Console.WriteLine("Informe um Valor A: ");
                    int A = LerNumero();

                    Console.WriteLine("Informe Valor B: ");
                    int B = LerNumero();

                    Console.WriteLine("\n Valores Informados: ");
                    Console.WriteLine($"A = {A}");
                    Console.WriteLine($"B = {B}");

                    int auxiliar = A;
                    A = B;
                    B = auxiliar;

                    Console.WriteLine("\n ### Valores Trocados ###");
                    Console.WriteLine($"A = {A}");
                    Console.WriteLine($"B = {B}");

                    Console.WriteLine();
                    Console.WriteLine("Precione Qualquer tecla para Retornar....");

                    Console.ReadKey();
                }
            }
        }
    }
}
