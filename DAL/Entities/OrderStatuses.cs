using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreelancePlatform.DAL.Entities
{
    // Можно создать статический класс для удобства
    public static class OrderStatuses
    {
        public const int Open = 0;
        public const int InProgress = 1;
        public const int Completed = 2;
        public const int Cancelled = 3;
    }
}
