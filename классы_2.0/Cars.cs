using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace классы_2._0
{
    public class Cars : Car
    {
        //
        int date;  // Год выпуска
        public static List<Cars> cars = new List<Cars>();  // Лист автомобилей 

        public Cars(int _date, double _mileage, double _consumption, string _name, int _number) 
            : base(_mileage, _consumption, _name, _number)
        {
            date = _date;
        }

        public int Date
        {
            get { return date; }
            set { date = value; }
        }

        public override double Q()
        {
            return base.Q() * 1.15 * date;
        }

        public static void Add_car(Cars car)  // Добавление объекта в лист
        {
            cars.Add(car);
        }

        public static void Add_car(int _date, double _mileage, double _consumption, string _name, int _number)  // Перегрузка добавления объекта в лист
        {
            var count = from _car in cars where _car.Name.ToLower() == _name.ToLower() select _car;
            if (count.Count() == 0)  // Проверка на совпадение по названию
            {
                Cars car = new Cars(_date, _mileage, _consumption, _name, _number);
                Add_car(car);
            }
        }

        public static void Delete_car(int n)  // Удаление объекта из листа (по индексу)
        {
            cars.RemoveAt(n);
        }

        public static void Delete_car(Cars car)  // Перегрузка удаления объекта из листа (по объекту)
        {
            cars.Remove(car);
        }

        public override string info()
        {
            string text = base.info();
            text += $"\n{date} - год выпуска." +
                $"\nQp - {this.Q()}";
            return text;
        }
    }
}
