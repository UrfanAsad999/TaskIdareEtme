using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskIdareEtme
{
    public class MyTask
    {
        static int count = 1;

        public int Id { get; set; }

        public string Description { get; set; }

        public DateTime Created { get; set; }

        public DateTime DeadLine { get; set; }

        public string TaskStatus { get; set; }

        public MyTask(string description,DateTime deadLine,string taskStatus)
        {
            Id = count++;
            Description = description;
            DeadLine = deadLine;
            TaskStatus = taskStatus;
            Created= DateTime.Now;
        }

    }
}
