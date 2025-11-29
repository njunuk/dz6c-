public class BankruptException : ApplicationException
{
    public BankruptException(string message) : base(message) { }
    public BankruptException() : base("Bankrupt") { }
}

class Money
{
    private float amount;
    public Money(float amount)
    {
        if (amount < 0) throw new BankruptException();
        else { this.amount = amount; }
    }

    public static Money operator +(Money a, Money b)
    {
        return new Money(a.amount + b.amount);
    }
    public static Money operator -(Money a, Money b)
    {
        if (a.amount - b.amount < 0) throw new BankruptException();
        else { return new Money(a.amount - b.amount);}
    }
    public static bool operator ==(Money a, Money b)
    {
        return a.amount == b.amount;
    }
    public static bool operator !=(Money a, Money b)
    {
        return !(a.amount == b.amount);
    }
    public static bool operator >(Money a, Money b)
    {
        return a.amount > b.amount;
    }
    public static bool operator <(Money a, Money b)
    {
        return a.amount < b.amount;
    }
    public static Money operator *(Money a, int b)
    {
        if (a.amount*b < 0) throw new BankruptException();
        else {return new Money(a.amount * b);}
    }
    public static Money operator /(Money a, int b)
    {
        if (a.amount / b < 0) throw new BankruptException();
        else
        {
            return new Money(a.amount / b);
        }
    }
    public static Money operator ++(Money a)
    {
        a.amount += 0.01f;
        return a;
    }
    public static Money operator --(Money a)
    {
        if (a.amount-0.01 < 0) throw new BankruptException();
        else
        {
            a.amount -= 0.01f;
            return a;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Виберіть 1 число: ");
        float x1 = float.Parse(Console.ReadLine());
        Console.Write("Виберіть 2 число: ");
        float x2 = float.Parse(Console.ReadLine());
        Money a = new Money(x1);
        Money b = new Money(x2);

        while (true)
        {
            Console.WriteLine("1. Показати суми");
            Console.WriteLine("2. Додавання (a + b)");
            Console.WriteLine("3. Віднімання (a - b)");
            Console.WriteLine("4. Множення a * число");
            Console.WriteLine("5. Ділення a / число");
            Console.WriteLine("6. ++a");
            Console.WriteLine("7. --a");
            Console.WriteLine("8. Порівняння (>, <, ==)");
            Console.WriteLine("0. Вихід");
            Console.Write("Виберіть: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("a = " + a);
                        Console.WriteLine("b = " + b);
                        break;

                    case "2":
                        Console.WriteLine("a + b = " + (a + b));
                        break;

                    case "3":
                        Console.WriteLine("a - b = " + (a - b));
                        break;

                    case "4":
                        Console.Write("Введіть ціле число: ");
                        int mul = int.Parse(Console.ReadLine());
                        Console.WriteLine("a * " + mul + " = " + (a * mul));
                        break;

                    case "5":
                        Console.Write("Введіть дільник: ");
                        int div = int.Parse(Console.ReadLine());
                        Console.WriteLine("a / " + div + " = " + (a / div));
                        break;

                    case "6":
                        Console.WriteLine("++a = " + (++a));
                        break;

                    case "7":
                        Console.WriteLine("--a = " + (--a));
                        break;

                    case "8":
                        Console.WriteLine($"a > b: {a > b}");
                        Console.WriteLine($"a < b: {a < b}");
                        Console.WriteLine($"a == b: {a == b}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
            catch (BankruptException ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Інша помилка: " + ex.Message);
            }
        }
    }
}