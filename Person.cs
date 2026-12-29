using System;

namespace Assignment_4._2
{
    public class Person
    {
        public Guid Id { get; set; }
        public string Fname { get; set; }
        public string LName { get; set; }
        public string MobilePhone { get; set; }
        public string WorkPhone { get; set; }
        public string Address { get; set; }

        public Person()
        {
            Id = Guid.NewGuid();
        }
    }
}
