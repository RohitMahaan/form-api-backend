using System;
using System.Collections.Generic;

namespace FormAPI.Models
{
    public partial class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FatherName { get; set; }
        public string? City { get; set; }
        public string? Course { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
