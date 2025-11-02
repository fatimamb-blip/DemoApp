
//Task 1
//public class Student
//{
//    private static int CountId = 0;
//    public int Id { get; private set; }

//    public string Name { get; set; }
//    public string Surname { get; set; }
//    public int Age { get; set; }
//    public double Point { get; set; }

//    public Student(string name, string surname, int age, double point)
//    {
//        CountId++;
//        Id = CountId;

//        Name = name;
//        Surname = surname;
//        Age = age;
//        Point = point;
//    }

//    internal class Program
//    {
//        private static void Main()
//        {

//            var s1 = new Student("Alice", "Smith", 20, 85.5);
//            var s2 = new Student("Bob", "Brown", 22, 78.0);
//            var s3 = new Student("Anna", "Field", 19, 92.3);


//            s1.ShowInfo();
//            s2.ShowInfo();
//            s3.ShowInfo();

//            Console.WriteLine();


//            Console.WriteLine(s1 > s2
//                ? $"{s1.Name} has more points than {s2.Name}."
//                : $"{s1.Name} does not have more points than {s2.Name}.");

//            Console.WriteLine(s3 > s1
//                ? $"{s3.Name} has more points than {s1.Name}."
//                : $"{s3.Name} does not have more points than {s1.Name}.");

//            Console.WriteLine();

//        }
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Id: {Id}, Name: {Name} {Surname}, Age: {Age}, Point: {Point:F2}");
//    }


//    public override string ToString()
//    {
//        return $"Id: {Id}, {Name} {Surname} (Age {Age}) - Point: {Point:F2}";
//    }


//    public static bool operator >(Student s1, Student s2)
//    {

//        return s1.Point > s2.Point;
//    }

//    public static bool operator <(Student s1, Student s2)
//    {

//        return s1.Point < s2.Point;
//    }
//}




//Task 2
//public class Student
//{
//    public string FullName { get; set; }
//    public double Point { get; set; }

//    public Student(string fullName, double point)
//    {
//        FullName = fullName;
//        Point = point;
//    }

//    public override string ToString()
//    {
//        return $"{FullName} - {Point}";
//    }



//}

//    public class Group
//    {
//        private static int _groupCounter = 101; 
//        public string GroupNo { get; }

//        private Student[] _students;

//        public Group()
//        {
//            GroupNo = "AP" + _groupCounter;
//            _groupCounter++;
//            _students = new Student[0];
//        }

//        public void AddStudent(Student student)
//        {
//            Array.Resize(ref _students, _students.Length + 1);
//            _students[_students.Length - 1] = student;
//        }

//        public Student[] GetAllStudents()
//        {
//            return _students;
//        }

//        public Student[] Sort()
//        {

//            Student[] sortedStudents = new Student[_students.Length];
//            _students.CopyTo(sortedStudents, 0);


//            Array.Sort(sortedStudents, (x, y) => x.Point.CompareTo(y.Point));

//            return sortedStudents;
//        }
//    }


//    class Program
//    {
//        static void Main()
//        {
//            Group g1 = new Group();
//            Console.WriteLine(g1.GroupNo);

//            g1.AddStudent(new Student("Aysel Azimzade", 88));
//            g1.AddStudent(new Student("Terlan Karimov", 72));
//            g1.AddStudent(new Student("Lale Huseynova", 95));

//            Console.WriteLine("\nButun telebeler:");
//            foreach (var s in g1.GetAllStudents())
//                Console.WriteLine(s);

//            Console.WriteLine("\nTelebeler (artan sira ile):");
//            foreach (var s in g1.Sort())
//                Console.WriteLine(s);

//            Group g2 = new Group();
//            Console.WriteLine("\nİkinci qrup nomresi: " + g2.GroupNo);
//        }



//    }




//Task 3

//public class Student
//    {
//        public string FullName { get; set; }
//        public double Point { get; set; }

//        public Student(string fullName, double point)
//        {
//            FullName = fullName;
//            Point = point;
//        }

//        public override string ToString()
//        {
//            return $"{FullName} - {Point}";
//        }
//    }

//    public class Group
//    {
//        private static int _groupCounter = 101;
//        public string GroupNo { get; private set; }
//        private Student[] _students;

//        public Group()
//        {
//            GroupNo = "AP" + _groupCounter;
//            _groupCounter++;
//            _students = new Student[0];
//        }

//        public void AddStudent(Student student)
//        {
//            Array.Resize(ref _students, _students.Length + 1);
//            _students[_students.Length - 1] = student;
//        }

//        public Student[] GetAllStudents()
//        {
//            Student[] copy = new Student[_students.Length];
//            _students.CopyTo(copy, 0);
//            return copy;
//        }

//        public Student[] Sort()
//        {
//            Student[] sortedStudents = new Student[_students.Length];
//            _students.CopyTo(sortedStudents, 0);
//            Array.Sort(sortedStudents, (x, y) => x.Point.CompareTo(y.Point));
//            return sortedStudents;
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            Student s1 = new Student("Aysel Aliyeva", 88);
//            Student s2 = new Student("Rashad Karimov", 72);
//            Student s3 = new Student("Lale Huseynova", 95);
//            Student s4 = new Student("Kanan Mammadov", 60);

//            Group group1 = new Group();
//            Console.WriteLine(group1.GroupNo);

//            group1.AddStudent(s1);
//            group1.AddStudent(s2);
//            group1.AddStudent(s3);
//            group1.AddStudent(s4);

//            foreach (var student in group1.GetAllStudents())
//                Console.WriteLine(student);

//            foreach (var student in group1.Sort())
//                Console.WriteLine(student);

//            Group group2 = new Group();
//            Console.WriteLine(group2.GroupNo);
//        }
//    }

