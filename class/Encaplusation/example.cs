namespace Example
{
    public enum Gender
    {
        Male,
        Female
    }
    class Person
    {
        private Int64 _id;
        private string _name;
        private string _email;
        private Gender _gender;
        // no direct access to id without proper validation
        public Int64 Id
        {
            get { return _id; }
            set
            {
                if (value <= 1000)
                    throw new ArgumentException("Id must be above 1000");
                _id = value;
            }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public Gender Gender
        {
            get { return _gender; }
            set { _gender = value; }
        }

        public Person(Int64 id, string name, string email, Gender gender)
        {
            Id = id;
            Name = name;
            Email = email;
        }
        public override string ToString()
        {
            return $"Person(id = {Id}, name = {Name}, Mail = {Email}, Gender = {Gender})";
        }

    }

}