using System.Security.Principal;

namespace Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Console.Write("Enter how many account you have: ");
                int n = int.Parse(Console.ReadLine());
                List<BankData> accounts = new List<BankData>();

                for (int i = 0; i < n; i++)
                {
                    BankData account = new BankData();
                    Console.WriteLine("Enter the name of the bank:");
                    account.BankName = Console.ReadLine();
                    Console.WriteLine("Enter the address of the bank:");
                    account.Address = Console.ReadLine();
                    Console.WriteLine("Enter the acounts numbres");
                    account.AccountNumber = int.Parse( Console.ReadLine());
                    Console.WriteLine("Enter the balance:");
                    account.Balance = decimal.Parse(Console.ReadLine());
                    accounts.Add(account);
                    Console.WriteLine("===============================================================");
                }

                accounts.ForEach(account => Console.WriteLine(account.ToString()));
                Console.WriteLine("===============================================================");
                Console.WriteLine($"The biggest balance:{accounts.Max(account => account.Balance)}");
                Console.WriteLine("===============================================================");
                accounts.OrderBy(accounts => accounts.AccountNumber).ToList().ForEach(account => Console.WriteLine(account.ToString()));
                Console.WriteLine("===============================================================");

                accounts.Where(accounts => accounts.BankName.ToLower() =="bank dsk").ToList().ForEach(account => Console.WriteLine(account.DSKData()));
            }

            catch (FormatException)
            {
                Console.WriteLine("Invalid entry");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
