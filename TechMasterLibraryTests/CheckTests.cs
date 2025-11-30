using Microsoft.VisualStudio.TestTools.UnitTesting;
using TechMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster.Tests
{
    [TestClass()]
    public class CheckTests
    {
        [TestMethod()]
        public void CheckDateTime_CorrectData_NoMessage() //верные данные
        {
            //arrange
            TimeSpan startTime = new TimeSpan(10, 10, 0); //время начала выполнения
            TimeSpan endTime = new TimeSpan(12, 0, 0); //время окончания выполнения 
            DateTime dateFulfillment = new DateTime(2025, 06, 30); //дата выполнения 
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0); //начало рабочего дня
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0); //окончание рабочего дня

            StringBuilder expectedErrors = new StringBuilder(); //ожидаемые ошибки
            
            //act
            StringBuilder actualErrors = Check.CheckDateTime(startTime, //фактические ошибки
                endTime, dateFulfillment, startWorkingDay, endWorkingDay);
            
            //assert
            Assert.AreEqual(expectedErrors.ToString(),actualErrors.ToString());
        }

        [TestMethod()]
        public void CheckDateTime_DateFulfillmentEarlierActualDate_Message()
        {
            //arrange
            TimeSpan startTime = new TimeSpan(10, 10, 0); //время начала выполнения
            TimeSpan endTime = new TimeSpan(12, 0, 0); //время окончания выполнения
            DateTime dateFulfillment = new DateTime(2025, 05, 30); //дата выполнения раньше текущей даты
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0); //начало рабочего дня
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0); //окончание рабочего дня

            StringBuilder expectedErrors = new StringBuilder(); //ожидаемые ошибки
            expectedErrors.AppendLine("Дата начала выполнения не может быть раньше текущей даты");

            //act
            StringBuilder actualErrors = Check.CheckDateTime(startTime, //фактические ошибки 
                endTime, dateFulfillment, startWorkingDay, endWorkingDay);

            //assert
            Assert.AreEqual(expectedErrors.ToString(), actualErrors.ToString());
        }

        [TestMethod()]
        public void CheckDateTime_EndTimeErlierStartTime_Message()
        {
            //arrange
            TimeSpan startTime = new TimeSpan(13, 10, 0); //время начала выполнения
            TimeSpan endTime = new TimeSpan(12, 0, 0); //время окончания выполнения
            DateTime dateFulfillment = new DateTime(2025, 06, 30); //дата выполнения
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0); //начало рабочего дня
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0); //окончание рабочего дня

            StringBuilder expectedErrors = new StringBuilder(); //ожидаемые ошибки
            expectedErrors.AppendLine("Время начала не может быть позже или равно времени окончания выполнения");

            //act
            StringBuilder actualErrors = Check.CheckDateTime(startTime,  //фактические ошибки
                endTime, dateFulfillment, startWorkingDay, endWorkingDay);

            //assert
            Assert.AreEqual(expectedErrors.ToString(), actualErrors.ToString());
        }

        [TestMethod()]
        public void CheckDateTime_StartTimeErlierStartWorkingDay_Message()
        {
            //arrange
            TimeSpan startTime = new TimeSpan(9, 10, 0); //время начала выполнения
            TimeSpan endTime = new TimeSpan(12, 0, 0); //время окончания выполнения
            DateTime dateFulfillment = new DateTime(2025, 06, 30); //дата выполнения 
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0); //начало рабочего дня
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0); //окончание рабочего дня

            StringBuilder expectedErrors = new StringBuilder(); //ожидаемые ошибки
            expectedErrors.AppendLine($"Время начала выполнения не может быть раньше или равно началу рабочего дня. " +
                $"Начало рабочего дня - {startWorkingDay}");

            //act
            StringBuilder actualErrors = Check.CheckDateTime(startTime,  //фактические ошибки
                endTime, dateFulfillment, startWorkingDay, endWorkingDay);

            //assert
            Assert.AreEqual(expectedErrors.ToString(), actualErrors.ToString());
        }

        [TestMethod()]
        public void CheckDateTime_EndTimeLaterEndWorkingDay_Message()
        {
            //arrange
            TimeSpan startTime = new TimeSpan(21, 10, 0); //время начала выполнения
            TimeSpan endTime = new TimeSpan(23, 0, 0); //время окончания выполнения
            DateTime dateFulfillment = new DateTime(2025, 06, 30); //дата выполнения 
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0); //наачло рабочего дня 
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0); //окончание рабочего дня

            StringBuilder expectedErrors = new StringBuilder(); //ожидаемые ошибки
            expectedErrors.AppendLine($"Время окончания выполнения не может быть позже окончания рабочего дня. " +
                $"Конец рабочего дня - {endWorkingDay}");

            //act
            StringBuilder actualErrors = Check.CheckDateTime(startTime, //фактические ошибки
                endTime, dateFulfillment, startWorkingDay, endWorkingDay);

            //assert
            Assert.AreEqual(expectedErrors.ToString(), actualErrors.ToString());
        }

    }
}