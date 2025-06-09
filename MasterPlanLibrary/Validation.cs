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
            DateTime orderDate,
            object dateFulfillmentObj,
            object startTimeObj,
            object endTimeObj,
            TimeSpan startWorkingDay,
            TimeSpan endWorkingDay)
        {
            List<int> errorsCode = new List<int>();
            DateTime dateFulfillment = DateTime.MinValue;
            TimeSpan startTime = TimeSpan.Zero;
            TimeSpan endTime = TimeSpan.Zero;

            if (!DateTime.TryParse(dateFulfillmentObj.ToString(), out dateFulfillment))
            {
                errors.AppendLine("Неверный формат ввода даты. Формат: ДД.ММ.ГГГГ");
                errorsCode.Add(0);
            }
            if (!(TimeSpan.TryParse(startTimeObj.ToString(), out startTime) && TimeSpan.TryParse(endTimeObj.ToString(), out endTime)))
            {
                errors.AppendLine("Неверный формат ввода времени. Формат: ЧЧ.ММ");
                errorsCode.Add(1);
            }
            if (errorsCode.Count > 0)
                return errorsCode;
           
            if ((dateFulfillment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения не может быть раньше текущей даты");
                errorsCode.Add(2);
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала не может быть позже или равно времени окончания выполнения");
                errorsCode.Add(3);
            }
            if (startTime < startWorkingDay)
            {
                errors.AppendLine($"Время начала выполнения не может быть раньше или равно началу рабочего дня. Начало рабочего дня - {startWorkingDay}");
                errorsCode.Add(4);
            }
            if (endTime > endWorkingDay)
            {
                errors.AppendLine($"Время окончания выполнения не может быть позже окончания рабочего дня. Конец рабочего дня - {endWorkingDay}");
                errorsCode.Add(5);
            }
            return errorsCode;
        }

    }
}
