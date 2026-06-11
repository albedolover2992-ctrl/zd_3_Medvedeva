using Microsoft.VisualStudio.TestTools.UnitTesting;
using классы_2._0;

namespace тесты_2._0
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()  // Тест на правильность метода Q базового класса
        {
            double mileage = 100;  // Пробег
            double consumption = 20;  // Расход на км
            string name = "Toyota";  // Наименование авто
            int number = 4;  // Число сидений
            Car car = new Car(mileage, consumption, name, number);  // Создание объекта

            double actialResult = car.Q();  // Получение данных из программы
            double expectedresult = 5;  // Ожидаемый результат
            Assert.AreEqual(expectedresult, actialResult);  // Проверка на соответсвие
        }

        [TestMethod]
        public void TestMethod2()  // Тест на правильность вывода информации об объекте базового класса
        {
            double mileage = 100;  // Пробег
            double consumption = 20;  // Расход на км
            string name = "Toyota";  // Наименование авто
            int number = 4;  // Число сидений
            Car car = new Car(mileage, consumption, name, number);  // Создание объекта

            string actialResult = car.info();  // Получение данных из программы
            string expectedresult = $"Toyota: 4 сидений, " +
                $"\n100 км - пробег; " +
                $"\n20 л - расход бензина на километр" +
                $"\nQ: 5"; ;  // Ожидаемый результат
            Assert.AreEqual(expectedresult, actialResult);  // Проверка на соответсвие
        }

        [TestMethod]
        public void TestMethod3()  // Тест на правильность метода Q класса наследника
        {
            double mileage = 100;  // Пробег
            double consumption = 20;  // Расход на км
            string name = "Toyota";  // Наименование авто
            int number = 4;  // Число сидений
            int date = 1999;  // Год выпуска 
            Cars car = new Cars(date, mileage, consumption, name, number);  // Создание объекта

            double actialResult = car.Q();  // Получение данных из программы
            double expectedresult = 11494.25;  // Ожидаемый результат
            Assert.AreEqual(expectedresult, actialResult);  // Проверка на соответсвие
        }

        [TestMethod]
        public void TestMethod4()  // Тест на правильность вывода информации об объекте класса наследника
        {
            double mileage = 100;  // Пробег
            double consumption = 20;  // Расход на км
            string name = "Toyota";  // Наименование авто
            int number = 4;  // Число сидений
            int date = 1999;  // Год выпуска
            Cars car = new Cars(date, mileage, consumption, name, number);  // Создание объекта

            string actialResult = car.info();  // Получение данных из программы
            string expectedresult = $"Toyota: 4 сидений, " +
                $"\n100 км - пробег; " +
                $"\n20 л - расход бензина на километр" +
                $"\nQ: 11494,25" +
                $"\n1999 - год выпуска." +
                $"\nQp - 11494,25"; // Ожидаемый результат 
            Assert.AreEqual(expectedresult, actialResult);  // Проверка на соответсвие
        }

    }

}
