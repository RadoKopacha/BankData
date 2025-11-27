using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankData
    {
        private string bankName;
        private string address;
        private int accountNumber;
        private decimal balance;

        public string BankName
        {
            get { return bankName; }
            set { bankName = value; }
        }
        public string Address
        {
            get { return address; }
            set 
            {
                if(value.Length < 3)
                {
                    throw new ArgumentException("Address is too short.");
                }
                address = value;
            }
        }
        public int AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }
        
        public decimal Balance
        {
            get { return balance; }
            set 
            {
                if (value < 0)
                {
                    throw new ArgumentException("Balance cannot be negative.");
                }
                balance = value;
            }
        }

        public BankData() { }
        public BankData(string bankName, string address, int accountNumber, decimal balance)
        {
            this.bankName = bankName;
            this.address = address;
            this.accountNumber = accountNumber;
            this.balance = balance;
        }

        public BankData(string bankName,string address)
        { 
            this.bankName = bankName;
            this.address = address;
        }

        public  string ToString()
        {
            return $"Bank Name: {BankName}, Address: {Address}, Owner: {AccountNumber}, Balance: {Balance:C}";
        }
        public string DSKData()
        {
            return $"Bank DSK Address: {Address}" +
                   $"Bank DSK Owner: {AccountNumber} " +
                   $"Bank DSK Balance: {Balance:C}";
        }

    }
}
