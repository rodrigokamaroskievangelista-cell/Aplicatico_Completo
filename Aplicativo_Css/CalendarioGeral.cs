using System.Globalization;
namespace aula01
{
    internal class Menu_Calculo_Idade
    {
        // =================================
        // MENU CALCULAR IDADE
        // =================================

        private static ConsoleKeyInfo MenuOpcoesExibir()
        {
            Console.Clear();

            Console.WriteLine("### Calendário - Idade ###");
            Console.WriteLine();
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Calcular Idade");
            Console.WriteLine("2. Verificar Maioridade");
            Console.WriteLine("3. Verificar Ano Bissexto");
            Console.WriteLine("4. Verificar Maior/Menor");
            Console.WriteLine("5. Dia da Semana");
            Console.WriteLine("6. Verificar Maior Número");
            Console.WriteLine();
            Console.Write("Opção: ");

            return Console.ReadKey(intercept: true);
        }

        // =================================
        // CONTROLE DO MENU
        // =================================

        public static void Iniciar()
        {
            ConsoleKeyInfo tecla;

            do
            {
                tecla = MenuOpcoesExibir();

                switch (tecla.KeyChar)
                {
                    case '0':
                        return;

                    case '1':
                        CalcularIdade();
                        Console.ReadKey();
                        break;

                    case '2':
                        VerificarMaioridade();
                        Console.ReadKey();
                        break;

                    case '3':
                        VerificarAnoBissexto();
                        Console.ReadKey();
                        break;

                    case '4':
                        VerificarMaiorMenor();
                        Console.ReadKey();
                        break;

                    case '5':
                        VerficarDiaSemana();
                        Console.ReadKey();
                        break;

                    case '6':
                        VerificarMaiorNumero();
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        #region Calcular Idade

        private static void CalcularIdade()
        {
            Console.Clear();

            Console.WriteLine("### Calcular Idade ###");
            Console.Write("Digite sua data de nascimento (DD/MM/AAAA): ");

            string? entrada = Console.ReadLine();

            if (DateTime.TryParseExact(
                entrada,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime nascimento))
            {
                DateTime hoje = DateTime.Today;

                if (nascimento.Date > hoje)
                {
                    Console.WriteLine("Data de nascimento inválida.");
                    return;
                }

                int idade = hoje.Year - nascimento.Year;

                if (nascimento.Date > hoje.AddYears(-idade))
                {
                    idade--;
                }

                int mesesTotais =
                    (hoje.Year - nascimento.Year) * 12
                    + hoje.Month - nascimento.Month;

                if (nascimento.Day > hoje.Day)
                {
                    mesesTotais--;
                }

                TimeSpan idadeEmDias = hoje - nascimento;

                Console.WriteLine($"Você nasceu em: {nascimento:dd/MM/yyyy}");
                Console.WriteLine($"Hoje é: {hoje:dd/MM/yyyy}");
                Console.WriteLine($"Sua idade é: {idade} anos.");
                Console.WriteLine($"Você tem {mesesTotais} meses de vida.");
                Console.WriteLine($"Você tem {idadeEmDias.Days} dias de vida.");
            }
            else
            {
                Console.WriteLine("Data inválida! Utilize DD/MM/AAAA.");
            }
        }

        #endregion

        #region Verificar Maioridade

        private static void VerificarMaioridade()
        {
            Console.Clear();

            Console.WriteLine("### Maior / Menor idade ###");
            Console.Write("Digite sua idade: ");

            if (int.TryParse(Console.ReadLine(), out int idade) && idade >= 0)
            {
                if (idade > 140)
                {
                    Console.WriteLine("Uma pessoa não pode viver mais de 140 anos.");
                }
                else if (idade == 67)
                {
                    Console.WriteLine(
                        "         .  *  .   \\  |  /   .  *  .\n" +
                        "      *    .   /\\_____/\\   .    *\n" +
                        "         .    (  -_ -   )  --- AURA MAXIMA ---\n" +
                        "      *    .  /         \\  .    *\n" +
                        "         .   /  (     )  \\  .\n" +
                        "            (___)-----(___)\n" +
                        "  ===============================================\n" +
                        "  || VOCÊ É DE MAIOR E ESTA FARMANDO AURA MAXIMA! ||\n" +
                        "  ==============================================="
                    );
                }
                else if (idade >= 18)
                {
                    Console.WriteLine("Você é maior de idade.");
                }
                else
                {
                    Console.WriteLine("Você é menor de idade.");
                }
            }
            else
            {
                Console.WriteLine("ERRO: Digite apenas números inteiros.");
            }
        }

        #endregion

        #region Verificar Ano Bissexto

        private static void VerificarAnoBissexto()
        {
            Console.Clear();

            Console.WriteLine("### Verificar Ano Bissexto ###");
            Console.Write("Digite o ano: ");

            if (int.TryParse(Console.ReadLine(), out int ano) && ano > 0)
            {
                bool ehBissexto =
                    (ano % 4 == 0 && ano % 100 != 0)
                    || (ano % 400 == 0);

                if (ehBissexto)
                {
                    Console.WriteLine($"O ano {ano} é bissexto.");
                }
                else
                {
                    Console.WriteLine($"O ano {ano} não é bissexto.");
                }
            }
            else
            {
                Console.WriteLine("Ano inválido.");
            }
        }

        #endregion

        #region Ler Número

        private static double LerNumero(string mensagem)
        {
            double numero;

            while (true)
            {
                Console.Write(mensagem);

                if (double.TryParse(Console.ReadLine(), out numero))
                {
                    return numero;
                }

                Console.WriteLine("Valor inválido! Digite um número.");
            }
        }

        #endregion

        #region Verificar Maior e Menor

        private static void VerificarMaiorMenor()
        {
            Console.Clear();

            Console.WriteLine("### Verificar Número Maior e Menor ###");

            double num1 = LerNumero("Digite número A: ");
            double num2 = LerNumero("Digite número B: ");

            double maior = Math.Max(num1, num2);
            double menor = Math.Min(num1, num2);

            Console.WriteLine($"\nOs números digitados foram: A = {num1}, B = {num2}");
            Console.WriteLine($"O maior número é: {maior}");
            Console.WriteLine($"O menor número é: {menor}");
            Console.WriteLine($"Ordem do maior para o menor: {maior} , {menor}");
        }

        #endregion

        #region Verificar Dia da Semana

        private static void VerficarDiaSemana()
        {
            Console.Clear();

            Console.WriteLine("### Verificar Dia da Semana ###");
            Console.Write("Digite o dia da semana (1-7): ");

            if (int.TryParse(Console.ReadLine(), out int dia) &&
                dia >= 1 && dia <= 7)
            {
                string diaSemana = dia switch
                {
                    1 => "Segunda-feira",
                    2 => "Terça-feira",
                    3 => "Quarta-feira",
                    4 => "Quinta-feira",
                    5 => "Sexta-feira",
                    6 => "Sábado",
                    7 => "Domingo",
                    _ => "Dia inválido"
                };

                Console.WriteLine($"O dia da semana é: {diaSemana}");
            }
            else
            {
                Console.WriteLine("ERRO: Dia inválido. Digite de 1 a 7.");
            }
        }

        #endregion

        #region Verificar Maior Número

        private static void VerificarMaiorNumero()
        {
            Console.Clear();

            Console.WriteLine("### Verificar Maior Número ###");
            Console.WriteLine();

            double num1 = LerNumero("Digite o número A: ");
            double num2 = LerNumero("Digite o número B: ");

            if (num1 > num2)
            {
                Console.WriteLine($"\nO maior número é: {num1}");
            }
            else
            {
                Console.WriteLine($"\nO maior número é: {num2}");
            }
        }

        #endregion

    }
}
