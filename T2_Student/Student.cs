using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T2_Student
{
    internal class Student
    {
        public string name;
        public int age;

        public Student() : this("Иван", 18)
        {
        }

        public Student(string name) : this(name, 18)
        {
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void PrintInfo(ListBox listBox)
        {
            listBox.Items.Add($"Имя: {name}, Возраст: {age}");
        }
    }
}
