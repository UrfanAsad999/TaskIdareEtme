using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskIdareEtme
{
    public interface ITaskService
    {
        public void AddTask(MyTask task);
        public MyTask GetMessage(string title);
        MyTask[] GetByStatus(string status);
        void DeleteById(int id);
    }
}
