using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class Student
    {
        private string name;
        private string surname;
        private string patronymic;

        private string recordBookNumber;
        private string group;

        public Student(string name, string surname, string patronymic, string recordBookNumber, string group)
        {
            this.name = name;
            this.surname = surname;
            this.patronymic = patronymic;
            this.recordBookNumber = recordBookNumber;
            this.group = group;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        public string Patronymic
        {
            get { return patronymic; }
            set { patronymic = value; }
        }

        public string RecordBookNumber
        {
            get { return recordBookNumber; }
            set { recordBookNumber = value; }
        }

        public string Group
        {
            get { return group; }
            set { group = value; }
        }
    }
}
