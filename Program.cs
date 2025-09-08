using System.Security;
using System.Xml.Linq;

namespace ConsoleApp19
{
    public class Account
    {
        public string name { get; set; }
        public double balance { get; set; }

        public Account(string name, double balance)
        {
            this.name = name;
            this.balance = balance;
        }
        public virtual bool deposite(double amount)
        {
            if (amount < 0)
                return false;

            balance += amount;

            return true;

        }
        public virtual bool withdrawl(double amount)
        {
            if (balance - amount < 0) { return false; }
            balance -= amount;
            return true;
        }
        public override string ToString()
        {
            return $"[name:{name},balance:{balance}]";
        }
    }
    public class Savingaccount : Account
    {
        public double instrate;
        public Savingaccount(string name, double balance, double instrate) : base(name, balance)
        {
            this.instrate = instrate;
        }
        public override bool deposite(double amount)
        {
            if (amount <= 0)
                return false;
            balance += amount - (amount * instrate);
            return base.deposite(amount);

        }

        public override string ToString()
        {
            return $"[SavingsAccount: {name}, Balance: {balance}, Rate: {instrate}]";
        }
    }


    public class CheckingAccount : Account
    {
        private const double Fee = 1.50;

        public CheckingAccount(string name, double balance)
            : base(name, balance) { }
        public override bool withdrawl(double amount)
        {
            if (balance <= 0) ;
            return false;

            return base.withdrawl(amount + Fee);
        }

        public override string ToString()
        {
            return $"[CheckingAccount: {name}, Balance: {balance}, Fee: {Fee}]";
        }
    }
    public class Trustaccount : Savingaccount
    {
        private int withdrawals = 0;
        private const int MaxWithdrawals = 3;
        private const double Bonuss = 5000.0;
        private const double BonusAmount = 50.0;
        private const double maxPercent = 0.2;

        public Trustaccount(string name, double balance, double instrate) : base(name, balance, instrate) { }

        public override bool deposite(double amount)
        {
            if (amount > Bonuss)
                balance += BonusAmount;

            return base.deposite(amount);
        }

        public override bool withdrawl(double amount)
        {
            if (withdrawals > MaxWithdrawals || amount > balance * maxPercent)
                return false;
            withdrawals++;
            return base.withdrawl(amount);


        }
        public override string ToString()
        {
            return $"[TrustAccount: {name}, Balance: {balance}, Rate: {instrate}, Withdrawals: {withdrawals}]";




        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Account a1 = new Account("mahmoud", 600);
            Console.WriteLine(a1.ToString());



            Savingaccount s1 = new Savingaccount("ahmed", 800, 0.5);
            Console.WriteLine(s1.ToString());

            Console.WriteLine(s1.deposite(400));
            CheckingAccount c1 = new CheckingAccount("mohamed", 900);
            Console.WriteLine(c1.ToString());
            Console.WriteLine(c1.withdrawl(300));
            Trustaccount t1 = new Trustaccount("omar", 900, 0.5);
            Console.WriteLine(t1.ToString());
            Console.WriteLine(t1.deposite(600));
            Console.WriteLine(t1.withdrawl(500));









        }
    }
}
    

