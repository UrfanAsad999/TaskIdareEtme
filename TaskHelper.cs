using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskIdareEtme
{
    public class TaskHelper
    {
        public static TimeSpan LastMoments(MyTask task)
        {
            return task.DeadLine - DateTime.Now;
        }

        public TimeSpan resTime(MyTask tak)
        { 
        return DateTime.Now - tak.DeadLine;
        }

    }
}
