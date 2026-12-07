namespace aula01
{
    internal class MenuPrincipal
    {
        // =================================
        // MENU PRINCIPAL
        // =================================

        private static ConsoleKeyInfo MenuOpcoesExibir()
        {
            Console.Clear();

            Console.WriteLine("### Menu de Opções ###");
            Console.WriteLine();
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Calculadora Científica");
            Console.WriteLine("2. Cálculos de Dias - Idade");
            Console.WriteLine("3. Conversor de Temperatura");
            Console.WriteLine("4. Cronograma de Horas - Manhã - Tarde - Noite - Madrugada");

            Console.WriteLine("5. Tabelas");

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
                        Console.WriteLine("\nSaindo do programa...");
                        break;

                    case '1':
                        MenuCalculadora.Iniciar();
                        break;

                    case '2':
                        Menu_Calculo_Idade.Iniciar();
                        break;

                    case '3':
                        InverTemperatura.Iniciar();
                        break;

                    case '4':
                        CronogramaHoras.Iniciar();
                        break;
                    
                    case '5':
                        Tabelas.Iniciar():
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida. Tente novamente.");
                        Console.ReadKey();
                        break;
                }
            } while (tecla.KeyChar != '0');
        }
    }
}
