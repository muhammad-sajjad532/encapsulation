// ===== EXAMPLE 2: WITH ENCAPSULATION (Good Practice) =====
    
    class GoodBankAccount
    {
        // Private fields - hidden from outside
        private string accountNumber;
        private string accountHolder;
        private double balance;
        private string pin;
        private bool isLocked;
        
        // Public properties with validation
        public string AccountNumber 
        { 
            get { return accountNumber; }
            // No setter - account number can't be changed after creation
        }
        
        public string AccountHolder 
        { 
            get { return accountHolder; }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3)
                {
                    accountHolder = value;
                }
                else
                {
                    Console.WriteLine("✗ Invalid account holder name!");
                }
            }
        }
        
        // Read-only property
        public double Balance 
        { 
            get { return balance; }
            // No public setter - can only be changed through Deposit/Withdraw methods
        }
        
        public bool IsLocked 
        { 
            get { return isLocked; }
        }
        
        // Constructor
        public GoodBankAccount(string accountNumber, string accountHolder, string pin, double initialBalance)
        {
            this.accountNumber = accountNumber;
            this.accountHolder = accountHolder;
            this.pin = pin;
            this.balance = initialBalance >= 0 ? initialBalance : 0;
            this.isLocked = false;
            
            Console.WriteLine($"✓ Account created: {accountNumber} for {accountHolder}");
        }
        
        // Public methods that provide controlled access to private data
        
        public bool Deposit(double amount)
        {
            if (isLocked)
            {
                Console.WriteLine("✗ Account is locked! Contact bank.");
                return false;
            }
            
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"✓ Deposited Rs.{amount:N2}. New balance: Rs.{balance:N2}");
                return true;
            }
            else
            {
                Console.WriteLine("✗ Deposit amount must be positive!");
                return false;
            }
        }
        
        public bool Withdraw(double amount, string enteredPin)
        {
            if (isLocked)
            {
                Console.WriteLine("✗ Account is locked!");
                return false;
            }
            
            // Private method to verify PIN
            if (!VerifyPin(enteredPin))
            {
                Console.WriteLine("✗ Invalid PIN!");
                return false;
            }
            
            if (amount <= 0)
            {
                Console.WriteLine("✗ Invalid withdrawal amount!");
                return false;
            }
            
            if (amount > balance)
            {
                Console.WriteLine($"✗ Insufficient funds! Balance: Rs.{balance:N2}");
                return false;
            }
            
            balance -= amount;
            Console.WriteLine($"✓ Withdrew Rs.{amount:N2}. New balance: Rs.{balance:N2}");
            return true;
        }
        
        public bool ChangePin(string oldPin, string newPin)
        {
            if (!VerifyPin(oldPin))
            {
                Console.WriteLine("✗ Invalid current PIN!");
                return false;
            }
            
            if (newPin.Length == 4 && newPin != oldPin)
            {
                pin = newPin;
                Console.WriteLine("✓ PIN changed successfully!");
                return true;
            }
            else
            {
                Console.WriteLine("✗ New PIN must be 4 digits and different from old PIN!");
                return false;
            }
        }
        
        // Private helper method - can only be called within this class
        private bool VerifyPin(string enteredPin)
        {
            return pin == enteredPin;
        }
        
        public void LockAccount()
        {
            isLocked = true;
            Console.WriteLine("🔒 Account locked!");
        }
        
        public void UnlockAccount(string enteredPin)
        {
            if (VerifyPin(enteredPin))
            {
                isLocked = false;
                Console.WriteLine("🔓 Account unlocked!");
            }
            else
            {
                Console.WriteLine("✗ Invalid PIN! Cannot unlock.");
            }
        }
        
        public void DisplayInfo(string enteredPin)
        {
            if (VerifyPin(enteredPin))
            {
                Console.WriteLine("\n┌─────────────────────────────────┐");
                Console.WriteLine("│     ACCOUNT INFORMATION         │");
                Console.WriteLine("├─────────────────────────────────┤");
                Console.WriteLine($"│ Account:  {accountNumber,-20}│");
                Console.WriteLine($"│ Holder:   {accountHolder,-20}│");
                Console.WriteLine($"│ Balance:  Rs.{balance,-17:N2}│");
                Console.WriteLine($"│ Status:   {(isLocked ? "LOCKED" : "ACTIVE"),-20}│");
                Console.WriteLine("└─────────────────────────────────┘\n");
            }
            else
            {
                Console.WriteLine("✗ Invalid PIN! Cannot display information.");
            }
        }
    }