// See https://aka.ms/new-console-template for more information
// ===== MAIN PROGRAM =====
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("      OOP PART 2: ENCAPSULATION");
            Console.WriteLine("═══════════════════════════════════════════════\n");
            
            // ===== BAD PRACTICE EXAMPLE =====
            Console.WriteLine("===== WITHOUT ENCAPSULATION (Bad) =====\n");
            
            BadBankAccount badAccount = new BadBankAccount("BAD001", 5000);
            Console.WriteLine($"Initial balance: Rs.{badAccount.balance}");
            
            // Anyone can directly modify balance - DANGEROUS!
            badAccount.balance = 1000000; // Fraud!
            Console.WriteLine($"Balance after fraud: Rs.{badAccount.balance}");
            
            badAccount.balance = -5000; // Negative balance - Invalid!
            Console.WriteLine($"Invalid negative balance: Rs.{badAccount.balance}");
            
            Console.WriteLine("\n⚠️  This is why encapsulation is important!\n");
            
            // ===== GOOD PRACTICE EXAMPLE =====
            Console.WriteLine("\n===== WITH ENCAPSULATION (Good) =====\n");
            
            GoodBankAccount account = new GoodBankAccount("ACC001", "Ali Ahmed", "1234", 10000);
            
            Console.WriteLine("\n--- Valid Operations ---");
            account.Deposit(5000);
            account.Withdraw(3000, "1234"); // Correct PIN
            
            Console.WriteLine("\n--- Invalid Operations (Protected) ---");
            account.Withdraw(2000, "9999"); // Wrong PIN
            account.Deposit(-1000); // Negative amount
            
            // Cannot directly access or modify balance
            // account.balance = 1000000; // This would give compile error!
            // Can only access through public methods
            
            Console.WriteLine("\n--- PIN Management ---");
            account.ChangePin("1234", "5678");
            account.Withdraw(1000, "5678"); // New PIN works
            
            Console.WriteLine("\n--- Account Locking ---");
            account.LockAccount();
            account.Deposit(1000); // Should fail
            account.Withdraw(500, "5678"); // Should fail
            account.UnlockAccount("5678");
            account.Deposit(1000); // Should work now
            
            Console.WriteLine("\n--- Display Info ---");
            account.DisplayInfo("5678"); // Correct PIN
            account.DisplayInfo("0000"); // Wrong PIN
            
            // ===== STUDENT EXAMPLE =====
            Console.WriteLine("\n\n═══════════════════════════════════════════════");
            Console.WriteLine("===== STUDENT WITH VALIDATION =====\n");
            
            Student student = new Student("S001", "Hassan Ali", 20);
            
            Console.WriteLine("\n--- Valid Operations ---");
            student.GPA = 3.8; // Valid
            student.Age = 21; // Valid
            student.EnrollCourse("Data Structures");
            student.EnrollCourse("Algorithms");
            student.EnrollCourse("Database Systems");
            
            Console.WriteLine("\n--- Invalid Operations (Validated) ---");
            student.GPA = 5.0; // Invalid - out of range
            student.Age = 10; // Invalid - too young
            student.Name = "A"; // Invalid - too short
            student.EnrollCourse("Data Structures"); // Already enrolled
            
            student.DisplayInfo();
            student.ShowCourses();
            
            Console.WriteLine("\n--- Course Management ---");
            student.DropCourse("Algorithms");
            student.ShowCourses();
            
            // ===== BENEFITS OF ENCAPSULATION =====
            Console.WriteLine("\n\n═══════════════════════════════════════════════");
            Console.WriteLine("     BENEFITS OF ENCAPSULATION");
            Console.WriteLine("═══════════════════════════════════════════════\n");
            
            Console.WriteLine("1. DATA PROTECTION:");
            Console.WriteLine("   ✓ Private fields prevent unauthorized access");
            Console.WriteLine("   ✓ Cannot directly modify sensitive data\n");
            
            Console.WriteLine("2. VALIDATION:");
            Console.WriteLine("   ✓ Properties can validate data before setting");
            Console.WriteLine("   ✓ Prevents invalid states (negative balance, etc.)\n");
            
            Console.WriteLine("3. CONTROL:");
            Console.WriteLine("   ✓ Control how data is accessed and modified");
            Console.WriteLine("   ✓ Can add logging, authentication, etc.\n");
            
            Console.WriteLine("4. FLEXIBILITY:");
            Console.WriteLine("   ✓ Can change internal implementation");
            Console.WriteLine("   ✓ Public interface remains the same\n");
            
            Console.WriteLine("5. SECURITY:");
            Console.WriteLine("   ✓ Hide sensitive information (like PIN)");
            Console.WriteLine("   ✓ Provide controlled access through methods\n");
            
            Console.WriteLine("\n═══════════════════════════════════════════════");
            Console.WriteLine("        KEY POINTS TO REMEMBER");
            Console.WriteLine("═══════════════════════════════════════════════\n");
            
            Console.WriteLine("• Keep fields PRIVATE");
            Console.WriteLine("• Use PUBLIC properties for controlled access");
            Console.WriteLine("• Validate data in property setters");
            Console.WriteLine("• Use methods for complex operations");
            Console.WriteLine("• Hide implementation details");
            Console.WriteLine("• Expose only what's necessary");
            
            Console.WriteLine("\n\nPress any key to continue...");
            Console.ReadKey();
        }
    }

