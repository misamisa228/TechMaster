using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterPlanLibrary
{
    public class Validation
    {
        public static List<int> DateTimeValidation(
            StringBuilder errors,
            object orderDateObj,
            object dateFulfillmentObj,
            object startTimeObj,
            object endTimeObj,
            object startWorkingDayObj,
            object endWorkingDayObj)
        {
            List<int> errorsCode = new List<int>();
            DateTime dateFulfillment = DateTime.MinValue;
            TimeSpan startTime = TimeSpan.Zero;
            TimeSpan endTime = TimeSpan.Zero;
            TimeSpan startWorkingDay = TimeSpan.Zero;
            TimeSpan endWorkingDay = TimeSpan.Zero;
            DateTime orderDate = DateTime.MinValue;

            if (!DateTime.TryParse(dateFulfillmentObj.ToString(), out dateFulfillment))
            {
                errors.AppendLine("Неверный формат ввода даты выполнения. Формат: ДД.ММ.ГГГГ");
                errorsCode.Add(0);
            }
            if (!TimeSpan.TryParse(startTimeObj.ToString(), out startTime))
            {
                errors.AppendLine("Неверный формат ввода времени начала. Формат: ЧЧ.ММ");
                errorsCode.Add(1);
            }
            if (!TimeSpan.TryParse(endTimeObj.ToString(), out endTime))
            {
                errors.AppendLine("Неверный формат ввода времени начала. Формат: ЧЧ.ММ");
                errorsCode.Add(2);
            }
            if (!TimeSpan.TryParse(startWorkingDayObj.ToString(), out startWorkingDay))
            {
                errors.AppendLine("Неверный формат ввода времени начала рабочего дня. Формат: ЧЧ.ММ");
                errorsCode.Add(3);
            }
            if (!TimeSpan.TryParse(endWorkingDayObj.ToString(), out endWorkingDay))
            {
                errors.AppendLine("Неверный формат ввода времени окончания рабочего дня. Формат: ЧЧ.ММ");
                errorsCode.Add(4);
            }
            if (!DateTime.TryParse(orderDateObj.ToString(), out orderDate))
            {
                errors.AppendLine("Неверный формат ввода даты заказа. Формат: ДД.ММ.ГГГГ");
                errorsCode.Add(5);
            }
            if (errorsCode.Count > 0)
                return errorsCode;

            if (orderDate > DateTime.Now)
            {
                errors.AppendLine("Дата регистрации заказа не может быть больше текущей даты");
                errorsCode.Add(6);
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала больше или равно времени окончания выполнения");
                errorsCode.Add(7);
            }
            if (dateFulfillment < orderDate)
            {
                errors.AppendLine("Дата начала выполнения меньше даты регистрации заказа");
                errorsCode.Add(8);
            }
            if ((dateFulfillment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения меньше текущей даты");
                errorsCode.Add(9);
            }
            if (endWorkingDay < startWorkingDay)
            {
                errors.AppendLine("Начало рабочего не может быть позже окончания");
                errorsCode.Add(10);
            }
            if (startTime < startWorkingDay)
            {
                errors.AppendLine($"Начало рабочего дня - {startWorkingDay}");
                errorsCode.Add(11);
            }
            if (endTime > endWorkingDay)
            {
                errors.AppendLine($"Конец рабочего дня - {endWorkingDay}");
                errorsCode.Add(12);
            }
            return errorsCode;
        }

    }
}
