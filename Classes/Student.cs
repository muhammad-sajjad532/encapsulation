// ===== EXAMPLE 3: STUDENT WITH VALIDATION =====
    
    class Student
    {
        // Private fields
        private string studentId;
        private string name;
        private int age;
        private double gpa;
        private List<string> courses;
        
        // Public properties with validation
        
        public string StudentId 
        { 
            get { return studentId; }
        }
        
        public string Name 
        { 
            get { return name; }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length >= 2)
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine("✗ Name must be at least 2 characters!");
                }
            }
        }
        
        public int Age 
        { 
            get { return age; }
            set 
            {
                if (value >= 15 && value <= 100)
                {
                    age = value;
                }
                else
                {
                    Console.WriteLine("✗ Age must be between 15 and 100!");
                }
            }
        }
        
        public double GPA 
        { 
            get { return gpa; }
            set 
            {
                if (value >= 0.0 && value <= 4.0)
                {
                    gpa = value;
                    Console.WriteLine($"✓ GPA updated to {gpa:F2}");
                }
                else
                {
                    Console.WriteLine("✗ GPA must be between 0.0 and 4.0!");
                }
            }
        }
        
        // Read-only property
        public int CourseCount 
        { 
            get { return courses.Count; }
        }
        
        // Constructor
        public Student(string studentId, string name, int age)
        {
            this.studentId = studentId;
            this.name = name;
            this.age = age;
            this.gpa = 0.0;
            this.courses = new List<string>();
            
            Console.WriteLine($"✓ Student created: {studentId} - {name}");
        }
        
        // Public methods
        
        public void EnrollCourse(string courseName)
        {
            if (!string.IsNullOrWhiteSpace(courseName))
            {
                if (!courses.Contains(courseName))
                {
                    courses.Add(courseName);
                    Console.WriteLine($"✓ Enrolled in: {courseName}");
                }
                else
                {
                    Console.WriteLine($"✗ Already enrolled in: {courseName}");
                }
            }
        }
        
        public void DropCourse(string courseName)
        {
            if (courses.Remove(courseName))
            {
                Console.WriteLine($"✓ Dropped: {courseName}");
            }
            else
            {
                Console.WriteLine($"✗ Not enrolled in: {courseName}");
            }
        }
        
        public void ShowCourses()
        {
            Console.WriteLine($"\n{name}'s Courses ({courses.Count}):");
            if (courses.Count > 0)
            {
                foreach (string course in courses)
                {
                    Console.WriteLine($"  • {course}");
                }
            }
            else
            {
                Console.WriteLine("  No courses enrolled.");
            }
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine("\n┌─────────────────────────────────┐");
            Console.WriteLine("│     STUDENT INFORMATION         │");
            Console.WriteLine("├─────────────────────────────────┤");
            Console.WriteLine($"│ ID:       {studentId,-20}│");
            Console.WriteLine($"│ Name:     {name,-20}│");
            Console.WriteLine($"│ Age:      {age,-20}│");
            Console.WriteLine($"│ GPA:      {gpa,-20:F2}│");
            Console.WriteLine($"│ Courses:  {courses.Count,-20}│");
            Console.WriteLine("└─────────────────────────────────┘");
        }
    }