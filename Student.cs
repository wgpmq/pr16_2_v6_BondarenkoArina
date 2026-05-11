using System;

namespace pr16_v6_Arina
{
    public class Student
    {
        public string FullName { get; set; }
        public string Group { get; set; }
        public string Specialty { get; set; }
        public string Subject { get; set; }
        public int Grade { get; set; }

        public Student()
        {
            FullName = string.Empty;
            Group = string.Empty;
            Specialty = string.Empty;
            Subject = string.Empty;
            Grade = 2;
        }

        public override string ToString()
        {
            return FullName + " (" + Group + ")";
        }
    }
}
