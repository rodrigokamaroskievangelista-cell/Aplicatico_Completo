namespace aula01
{
    internal class InverTemperatura
    {
        private static ConsoleKeyInfo MenuOpcoesExibir()
        {
            Console.Clear();
            Console.WriteLine("### Conversor de Temperatura ###");
            Console.WriteLine("1. Transformar Temperatura em Graus Celsius");
            Console.WriteLine("2. Transformar Temperatura em Graus Fahrenheit");
            Console.WriteLine("0. Sair");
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
                        return;

                    case '1':
                        Celsius();
                        Console.ReadKey();
                        break;

                    case '2':
                        Fahrenheit();
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Tente novamente.");
                        Console.ReadKey();
                        break;
                }
            } while (tecla.KeyChar != '0');
        }
        #region Função Ler Número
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

        #region Funções de Cálculo forma de temperatura
        private static void Celsius()
        {
            Console.Clear();
            Console.WriteLine("### Calcula Temperatura em Celsius ###");
            double fahrenheit = LerNumero("Digite a temperatura em Fahrenheit: ");
            double celsius = (fahrenheit - 32) * 5/9;
            Console.WriteLine($"A temperatura em Celsius é: {celsius:F2}°C");
        }

        private static void Fahrenheit()
        {
            Console.Clear();
            Console.WriteLine("### Calcula Temperatura em Fahrenheit ###");
            double celsius = LerNumero("Digite a temperatura em Celsius: ");
            double fahrenheit = (celsius * 9/5) + 32;
            Console.WriteLine($"A temperatura em Fahrenheit é: {fahrenheit:F2}°F");
        }
        #endregion
    }
}