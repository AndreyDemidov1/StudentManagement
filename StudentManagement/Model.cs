using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement
{
    public class Model
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public string Specialization { get; set; }

        public double AverageScore { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} Имя: {Name}, Возраст: {Age} лет, Специальность: {Specialization}, Средний балл: {AverageScore:F1}";
        }
    }
}
