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

            Console.WriteLine("### Calendário Geral - Idade ###");
            Console.WriteLine();
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. MM/DD/AAAA - Calcular Idade");
            Console.WriteLine("2. Maior / Menor idade");
            Console.WriteLine("3. Verfificar ano Bissexto");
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

                    default:
                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        // =================================
        // CALCULAR IDADE
        // =================================

        private static void CalcularIdade()
        {
            Console.Clear();

            Console.WriteLine("### Calcular Idade ###");
            Console.Write("Digite sua data de nascimento (MM/DD/AAAA): ");

            string? entrada = Console.ReadLine();

            if (DateTime.TryParseExact(
                entrada,
                "MM/dd/yyyy",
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

                int mesesTotais = (hoje.Year - nascimento.Year) * 12 + hoje.Month - nascimento.Month;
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
                Console.WriteLine("Data inválida! Utilize MM/DD/AAAA.");
            }
        }
        // =================================
        // MAIOR / MENOR DE IDADE
        // =================================

        private static void VerificarMaioridade()
        {
            Console.Clear();

            Console.WriteLine("### Maior / Menor idade ###");
            Console.Write("Digite sua idade: ");

            if (int.TryParse(Console.ReadLine(), out int idade) && idade >= 0)
            {
                if (idade >= 18)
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
                Console.WriteLine("Idade inválida.");
            }
        }
        // =================================
        // VERIFICAR ANO BISSEXTO
        // =================================

        private static void VerificarAnoBissexto()
        {
            Console.Clear();
            Console.WriteLine("### Verificar Ano Bissexto ###");
            Console.Write("Digite o ano: ");

            if (int.TryParse(Console.ReadLine(), out int ano) && ano > 0)
            {
                bool ehBissexto = (ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0);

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
    }
}


