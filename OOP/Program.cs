namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Persona oPersona1 = new Persona("Bob", 30, "Ally", null, new DateTime(2003, 12, 18));
            Persona oPersona2 = new Persona("Bob", 34, "Ally", null, new DateTime(2003, 12, 18));
            Persona oPersona3 = new Persona("Bob", 35, "Ally", null, new DateTime(2003, 12, 18));

            oPersona1.Introduce();
            oPersona2.Introduce();
            oPersona3.Introduce();
            */

            Employee oEmployee1 = new Employee("Alice", 28, "Ace", null, new DateTime(1995, 5, 10), "Developer", 600000);
            oEmployee1.Introduce();
        }
    }

    public class Persona
    {
        public string Name { get; set; } = string.Empty;


        private int _age;
        public int Age
        {
            get { return _age; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("La edad no puede ser negativa");
                }
                _age = value;
            }
        }

        public string Nickname { get; set; } = "No nickname";

        public int? Couple { get; set; } = null;


        public readonly DateTime BirthDate = DateTime.Now;


        public static int Population { get; private set; } = 0;

        public Persona()
        {

            if (this.Name.Length == 0)
                this.Name = "No name";
            Population++;
        }

        public virtual void Introduce()
        {
            Console.WriteLine($"Hola, mi nombre es {Name} y tengo {_age} años.");
        }

        public Persona(string name, int age, string nickname, int? couple, DateTime birthDate) : this()
        {
            Name = name;
            Age = age;
            Nickname = nickname;
            Couple = couple;
            BirthDate = birthDate;
        }
    }

    public class Employee : Persona
    {
        public Employee()
        {
        }



        public string Position { get; set; } = "Unemployeed";

        private decimal _salary;
        public decimal Salary
        {
            get { return _salary; }
            set
            {

                if (value < 207.44M * 30 * 12)
                {
                    throw new ArgumentException($"El salario no puede ser menor al salario mínimo en México. Mínimo requerido: {207.44M * 30 * 12:C}");
                }
                _salary = value;
            }
        }

        public Employee(string name, int age, string nickname, int? couple, DateTime birthDate, string position, decimal salary)
            : base(name, age, nickname, couple, birthDate)
        {
            Position = position;
            Salary = salary;
        }

        public override void Introduce()
        {
            base.Introduce();
            Console.WriteLine($"Soy {Position} y gano ${Salary} al año.");
        }
    }
}
