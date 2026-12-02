
namespace aula01
{
    internal class MenuCalculadora
    {
        // =================================
        // MENU CALCULADORA SIMPLES
        // =================================

        private static ConsoleKeyInfo MenuOpcoesExibir()
        {
            Console.Clear();

            Console.WriteLine("### Calculadora Simples ###");
            Console.WriteLine();
            Console.WriteLine("0. Retornar");
            Console.WriteLine("1. Soma");
            Console.WriteLine("2. Subtração");
            Console.WriteLine("3. Multiplicação");
            Console.WriteLine("4. Divisão");
            Console.WriteLine("5. Exponenciação");
            Console.WriteLine("6. Par ou Ímpar");
            Console.WriteLine("7. Números Múltiplos");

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
                        Soma();
                        Console.ReadKey();
                        break;

                    case '2':
                        Subtracao();
                        Console.ReadKey();
                        break;

                    case '3':
                        Multiplicacao();
                        Console.ReadKey();
                        break;

                    case '4':
                        Divisao();
                        Console.ReadKey();
                        break;

                    case '5':
                        Exponenciacao();
                        Console.ReadKey();
                        break;

                    case '6':
                        ParImpar();
                        Console.ReadKey();
                        break;

                    case '7':
                        Multiplos();
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Tente novamente.");
                        Console.ReadKey();
                        break;
                }

            } while (tecla.KeyChar != '0');
        }

        // =================================
        // LEITURA DE NÚMEROS
        // =================================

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

        // =================================
        // FUNÇÕES DE CÁLCULO
        // =================================

        private static void Soma()
        {
            Console.Clear();
            Console.WriteLine("### Soma ###");

            double num1 = LerNumero("Digite o primeiro número: ");
            double num2 = LerNumero("Digite o segundo número: ");

            double resultado = num1 + num2;

            Console.WriteLine($"O resultado da soma é: {resultado}");
        }

        private static void Subtracao()
        {
            Console.Clear();
            Console.WriteLine("### Subtração ###");

            double num1 = LerNumero("Digite o primeiro número: ");
            double num2 = LerNumero("Digite o segundo número: ");

            double resultado = num1 - num2;

            Console.WriteLine($"O resultado da subtração é: {resultado}");
        }

        private static void Multiplicacao()
        {
            Console.Clear();
            Console.WriteLine("### Multiplicação ###");

            double num1 = LerNumero("Digite o primeiro número: ");
            double num2 = LerNumero("Digite o segundo número: ");

            double resultado = num1 * num2;

            Console.WriteLine($"O resultado da multiplicação é: {resultado}");
        }

        private static void Divisao()
        {
            Console.Clear();
            Console.WriteLine("### Divisão ###");

            double num1 = LerNumero("Digite o primeiro número: ");
            double num2 = LerNumero("Digite o segundo número: ");

            if (num2 == 0)
            {
                Console.WriteLine("Erro: Divisão por zero não é permitida.");
            }
            else
            {
                double resultado = num1 / num2;

                Console.WriteLine($"O resultado da divisão é: {resultado}");
            }
        }

        private static void Exponenciacao()
        {
            Console.Clear();
            Console.WriteLine("### Exponenciação ###");

            double baseNum = LerNumero("Digite a base: ");
            double expoente = LerNumero("Digite o expoente: ");

            double resultado = Math.Pow(baseNum, expoente);

            Console.WriteLine($"O resultado da exponenciação é: {resultado}");
        }

        // =================================
        // FUNÇÕES DE VERIFICAÇÃO
        // =================================

        private static void ParImpar()
        {
            Console.Clear();
            Console.WriteLine("### Par ou Ímpar ###");

            double num = LerNumero("Digite um número inteiro: ");

            if (num % 1 != 0)
            {
                Console.WriteLine("Digite um número inteiro para verificar.");
            }
            else if (num % 2 == 0)
            {
                Console.WriteLine($"O número {num} é Par.");
            }
            else
            {
                Console.WriteLine($"O número {num} é Ímpar.");
            }
        }

        private static void Multiplos()
        {
            Console.Clear();
            Console.WriteLine("### Verificar Múltiplos ###");

            double num1 = LerNumero("Digite número A: ");
            double num2 = LerNumero("Digite número B: ");

            if (num2 == 0)
            {
                Console.WriteLine("Não é possível verificar múltiplos utilizando zero como divisor.");
            }
            else if (num1 % num2 == 0)
            {
                Console.WriteLine($"{num1} é múltiplo de {num2}.");
            }
            else
            {
                Console.WriteLine($"{num1} não é múltiplo de {num2}.");
            }
        }
    }
}
