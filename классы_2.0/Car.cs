using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace классы_2._0
{
    public class Car
    {
        //
        private double mileage;  // Пробег
        private double consumption;  // Расход на км
        private string name;  // Наименование авто
        private int number;  // Число сидений
        public double Mileage
        {
            get { return mileage; }
            set { mileage = value; }
        }

        public double Consumption
        {
            get { return consumption; }
            set { consumption = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Number
        {
            get { return number; }
            set { number = value; }
        }

        public Car(double _mileage, double _consumption, string _name, int _number)  // Конструктор объекта
        {
            Mileage = _mileage;
            Consumption = _consumption;
            Name = _name;
            Number = _number;
        }

        virtual public double Q()  // Нахождение Q
        {
            return Mileage / Consumption;
        }

        virtual public string info()  // Вывод информации об объекте
        {
            return $"{Name}: {number} сидений, " +
                $"\n{Mileage} км - пробег; " +
                $"\n{Consumption} л - расход бензина на километр" +
                $"\nQ: {this.Q()}";
        }
    }
}
