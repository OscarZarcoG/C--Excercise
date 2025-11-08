namespace CustomException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                BankAccount account = new BankAccount("123456", 1000);
                Console.WriteLine($"I´m going to buy flowers: {account.Withdraw(500)}");
                // Console.WriteLine($"I´m going to take her to the Cinepolis vip: {account.Withdraw(800)}");
                Console.WriteLine($"I´m going to take her to the Cinepolis normal: {account.Withdraw(450)}");
            }
            catch (InsuficientBalanceException ex)
            {
                Console.WriteLine($"Custom exception caught: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Argument exception caught: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General exception caught: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Thank you for using our banking services.");
            }
        }

        public class InsuficientBalanceException : Exception
        {
            public InsuficientBalanceException() : base("Insufficient balance to perform the operation.")
            {
            }

            public InsuficientBalanceException(string message) : base(message)
            {
            }

            public InsuficientBalanceException(string message, Exception innerException) : base(message, innerException)
            {
            }
        }

        public class BankAccount
        {
            public string AccountNumber { get; set; }
            public decimal Balance { get; private set; }
            public BankAccount(string accountNumber, decimal initialBalance)
            {
                AccountNumber = accountNumber;
                Balance = initialBalance;
            }

            public void Deposit(decimal amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentException("Deposit amount must be positive.");
                }
                Balance += amount;
            }

            public string Withdraw(decimal amount)
            {
                var originalBalance = Balance;

                if (amount <= 0)
                {
                    throw new ArgumentException("Withdrawal amount must be positive.");
                }
                if (amount > Balance)
                {
                    throw new InsuficientBalanceException($"Cannot withdraw {amount} from account {AccountNumber}. Available balance is {Balance}.");
                }
                Balance -= amount;

                return $"Withdrew {amount} from account {AccountNumber}. Original balance was {originalBalance}, new balance is {Balance}.";
            }


        }
    }
}