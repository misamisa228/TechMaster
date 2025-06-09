using Microsoft.VisualStudio.TestTools.UnitTesting;
using MasterPlanLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlanLibrary.Tests
{
    [TestClass()]
    public class ValidationTests
    {
        [TestMethod()]
        public void DateTimeValidationTest_CorrectDatа_ZeroErrors()
        {
            //arrange
            List<int> codes = new List<int>();
            
            object orderDate = new DateTime(2025,06,09);
            object startWorkingDay = new TimeSpan(10, 0, 0);
            object endWorkingDay = new TimeSpan(22, 0, 0);
            
            object dateFulfillment = new DateTime (2025, 06, 30);
            object startTime = new TimeSpan(10,10,0);
            object endTime = new TimeSpan(12, 0, 0);
            
            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }

        [TestMethod()]
        public void DateTimeValidationTest_IncorrectDate_Errors05()
        {
            //arrange
            List<int> codes = new List<int>(){0,5};
            object orderDate = 1234;
            object dateFulfillment = "qwerty";
            object startTime = new TimeSpan(10, 10, 0);
            object endTime = new TimeSpan(12, 0, 0);
            object startWorkingDay = new TimeSpan(10, 0, 0);
            object endWorkingDay = new TimeSpan(22, 0, 0);

            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }

        [TestMethod()]
        public void DateTimeValidationTest_IncorrectTime_Errors1234()
        {
            //arrange
            List<int> codes = new List<int>(){1, 2, 3, 4};
            object orderDate = new DateTime(2025, 06, 09);
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = "десять часов";
            object endTime = 12.12;
            object startWorkingDay = "10,120";
            object endWorkingDay = "10.10.2025";

            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }

        [TestMethod()]
        public void DateTimeValidationTest_OrderDateLaterDateNow_6Error()
        {
            //arrange
            List<int> codes = new List<int>(){6};
            object orderDate = new DateTime(2025, 06, 29);
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = new TimeSpan(10, 10, 0);
            object endTime = new TimeSpan(12, 0, 0);
            object startWorkingDay = new TimeSpan(10, 0, 0);
            object endWorkingDay = new TimeSpan(22, 0, 0);

            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }
        [TestMethod()]
        public void DateTimeValidationTest_StartTimeLaterEndTime_7Error()
        {
            //arrange
            List<int> codes = new List<int>() { 7 };
            object orderDate = new DateTime(2025,06, 09);
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = new TimeSpan(15, 10, 0);
            object endTime = new TimeSpan(12, 0, 0);
            object startWorkingDay = new TimeSpan(10, 0, 0);
            object endWorkingDay = new TimeSpan(22, 0, 0);

            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }
        [TestMethod()]
        public void DateTimeValidationTest_OrderDateLaterDateFulfillment_89Error()
        {
            //arrange
            List<int> codes = new List<int>() { 8, 9 };
            object orderDate = new DateTime(2025,06, 09);
            object dateFulfillment = new DateTime(2025, 06, 08);
            object startTime = new TimeSpan(10, 10, 0);
            object endTime = new TimeSpan(12, 0, 0);
            object startWorkingDay = new TimeSpan(10, 0, 0);
            object endWorkingDay = new TimeSpan(22, 0, 0);

            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }
        [TestMethod()]
        public void DateTimeValidationTest_StartWorkingDayLaterEndWorkingDay_101112Error()
        {
            //arrange
            List<int> codes = new List<int>() { 10,11,12 };
            object orderDate = new DateTime(2025,06, 09);
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = new TimeSpan(10, 10, 0);
            object endTime = new TimeSpan(12, 0, 0);
            object startWorkingDay = new TimeSpan(13, 0, 0);
            object endWorkingDay = new TimeSpan(9, 0, 0);

            //act
            StringBuilder errors = new StringBuilder();
            List<int> errorsCode = Validation.DateTimeValidation(
                errors,
                orderDate,
                dateFulfillment,
                startTime,
                endTime,
                startWorkingDay,
                endWorkingDay
                );

            //assert
            Assert.IsTrue(errorsCode.SequenceEqual(codes));
        }

    }

}