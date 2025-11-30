using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster
{
    public class Check
    {
        public static StringBuilder CheckDateTime
            (
            TimeSpan startTime,
            TimeSpan endTime,
            DateTime dateFulfillment,
            TimeSpan startWorkingDay,
            TimeSpan endWorkingDay
            )
        {
            StringBuilder errors = new StringBuilder();

            if ((dateFulfillment + startTime) < DateTime.Now)
            {
                errors.AppendLine("Дата начала выполнения не может быть раньше текущей даты");
            }
            if (endTime <= startTime)
            {
                errors.AppendLine("Время начала не может быть позже или равно времени окончания выполнения");
            }
            if (startTime < startWorkingDay)
            {
                errors.AppendLine($"Время начала выполнения не может быть раньше или равно началу рабочего дня. " +
                    $"Начало рабочего дня - {startWorkingDay}");
            }
            if (endTime > endWorkingDay)
            {
                errors.AppendLine($"Время окончания выполнения не может быть позже окончания рабочего дня. " +
                    $"Конец рабочего дня - {endWorkingDay}");
            }
            return errors;
        }

    }
}
