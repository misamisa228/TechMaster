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
            DateTime orderDate = new DateTime(2025,06,09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);
            
            List<int> codes = new List<int>();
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
        public void DateTimeValidationTest_DateFulfillmentEarlierOrderDate_Error2()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>(){2};
            object dateFulfillment = new DateTime(2025, 06, 08);
            object startTime = new TimeSpan(10, 10, 0);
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
        public void DateTimeValidationTest_StartTimeLaterEndTime_Error3()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>(){3};
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = new TimeSpan(15, 10, 0);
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
        public void DateTimeValidationTest_IncorrectFormatDateFulfillment_Error0()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>(){0};
            object dateFulfillment = "тридцатое июня 2025";
            object startTime = new TimeSpan(10, 10, 0);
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
        public void DateTimeValidationTest_IncorrectFormatTime_Error1()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>(){1};
            object dateFulfillment = new DateTime(2025,06,30);
            object startTime = "10.10";
            object endTime = "12.00";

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
        public void DateTimeValidationTest_IncorrectDateFulfillmentData_Error0()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>() { 0 };
            object dateFulfillment = "1234qwerty";
            object startTime = new TimeSpan(10, 10, 0);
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
        public void DateTimeValidationTest_IncorrectTimeData_Error1()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>() { 1 };
            object dateFulfillment = new DateTime(2025,06,30);
            object startTime = "qwerty";
            object endTime = "ytrewq";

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
        public void DateTimeValidationTest_StartTimeEarlierStartWorkingDay_Error4()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>() {4};
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = new TimeSpan(9, 0, 0);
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
        public void DateTimeValidationTest_EndTimeLaterEndWorkingDay_Error5()
        {
            //arrange
            DateTime orderDate = new DateTime(2025, 06, 09);
            TimeSpan startWorkingDay = new TimeSpan(10, 0, 0);
            TimeSpan endWorkingDay = new TimeSpan(22, 0, 0);

            List<int> codes = new List<int>() { 5 };
            object dateFulfillment = new DateTime(2025, 06, 30);
            object startTime = new TimeSpan(10, 10, 0);
            object endTime = new TimeSpan(23, 0, 0);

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