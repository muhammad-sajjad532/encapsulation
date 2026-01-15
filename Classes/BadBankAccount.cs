// ===== EXAMPLE 1: WITHOUT ENCAPSULATION (Bad Practice) =====
    
    class BadBankAccount
    {
        // Everything is public - anyone can modify anything!
        public string accountNumber;
        public double balance;
        
        public BadBankAccount(string accountNumber, double balance)
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
        }
    }