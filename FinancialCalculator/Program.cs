namespace FinancialCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ФИНАНСОВЫЙ КАЛЬКУЛЯТОР");
                Console.WriteLine("1. Расчет кредита");
                Console.WriteLine("2. Конвертер валют");
                Console.WriteLine("3. Калькулятор вкладов");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreditCalculator();
                        break;
                    case "2":
                        CurrencyConverter();
                        break;
                    case "3":
                        DepositCalculator();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CreditCalculator()
        {
            Console.Clear();
            Console.WriteLine("=== КРЕДИТНЫЙ КАЛЬКУЛЯТОР ===");

            try
            {
                Console.Write("Сумма кредита (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.Write("Срок кредита (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Процентная ставка (% годовых): ");
                decimal annualRate = decimal.Parse(Console.ReadLine());

                if (amount <= 0 || months <= 0 || annualRate <= 0)
                {
                    Console.WriteLine("Ошибка: Все значения должны быть положительными!");
                    Console.ReadKey();
                    return;
                }

                decimal monthlyRate = annualRate / 100 / 12;
                decimal monthlyPayment = amount * monthlyRate * (decimal)Math.Pow(1 + (double)monthlyRate, months)
                                       / (decimal)(Math.Pow(1 + (double)monthlyRate, months) - 1);
                decimal totalPayment = monthlyPayment * months;
                decimal overpayment = totalPayment - amount;

                Console.WriteLine("\nРезультаты расчета:");
                Console.WriteLine($"Ежемесячный платеж: {monthlyPayment:F2} руб");
                Console.WriteLine($"Общая сумма выплат: {totalPayment:F2} руб");
                Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void CurrencyConverter()
        {
            Console.Clear();
            Console.WriteLine("=== КОНВЕРТЕР ВАЛЮТ ===");

            // Фиксированные курсы
            decimal usdToRub = 90.0m;
            decimal eurToRub = 98.5m;
            decimal eurToUsd = 1.09m;

            try
            {
                Console.WriteLine("Доступные валюты: RUB, USD, EUR");
                Console.Write("Исходная валюта: ");
                string fromCurrency = Console.ReadLine().ToUpper();

                Console.Write("Целевая валюта: ");
                string toCurrency = Console.ReadLine().ToUpper();

                Console.Write("Сумма для конвертации: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                if (amount <= 0)
                {
                    Console.WriteLine("Ошибка: Сумма должна быть положительной!");
                    Console.ReadKey();
                    return;
                }

                decimal result = ConvertCurrency(amount, fromCurrency, toCurrency, usdToRub, eurToRub, eurToUsd);

                if (result == -1)
                {
                    Console.WriteLine("Ошибка: Неподдерживаемая конвертация валют!");
                }
                else
                {
                    Console.WriteLine($"Результат: {amount} {fromCurrency} = {result:F2} {toCurrency}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static decimal ConvertCurrency(decimal amount, string from, string to,
                                     decimal usdToRub, decimal eurToRub, decimal eurToUsd)
        {
            if (from == to) return amount;

            // Конвертация через RUB как базовую валюту
            decimal amountInRub = 0;

            // Конвертируем в RUB
            switch (from)
            {
                case "RUB": amountInRub = amount; break;
                case "USD": amountInRub = amount * usdToRub; break;
                case "EUR": amountInRub = amount * eurToRub; break;
                default: return -1;
            }

            // Конвертируем из RUB в целевую валюту
            switch (to)
            {
                case "RUB": return amountInRub;
                case "USD": return amountInRub / usdToRub;
                case "EUR": return amountInRub / eurToRub;
                default: return -1;
            }
        }

        static void DepositCalculator()
        {
            Console.Clear();
            Console.WriteLine("=== КАЛЬКУЛЯТОР ВКЛАДОВ ===");

            try
            {
                Console.Write("Сумма вклада (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.Write("Срок вклада (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Процентная ставка (% годовых): ");
                decimal annualRate = decimal.Parse(Console.ReadLine());

                Console.Write("Тип вклада (1 - без капитализации, 2 - с капитализацией): ");
                string depositType = Console.ReadLine();

                if (amount <= 0 || months <= 0 || annualRate <= 0)
                {
                    Console.WriteLine("Ошибка: Все значения должны быть положительными!");
                    Console.ReadKey();
                    return;
                }

                decimal income = 0;
                decimal totalAmount = 0;

                if (depositType == "1") // Без капитализации
                {
                    income = amount * annualRate * months / 12 / 100;
                    totalAmount = amount + income;
                }
                else if (depositType == "2") // С капитализацией
                {
                    decimal monthlyRate = annualRate / 100 / 12;
                    totalAmount = amount * (decimal)Math.Pow(1 + (double)monthlyRate, months);
                    income = totalAmount - amount;
                }
                else
                {
                    Console.WriteLine("Ошибка: Неверный тип вклада!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("\nРезультаты расчета:");
                Console.WriteLine($"Доход по вкладу: {income:F2} руб");
                Console.WriteLine($"Итоговая сумма: {totalAmount:F2} руб");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
    
