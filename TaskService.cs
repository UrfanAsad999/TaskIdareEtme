using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskIdareEtme
{
    public class TaskService
    {
        static MyTask[] tasks=new MyTask[0];

        public void AddTask(MyTask task)
        {
            foreach (var t in tasks)
            {
                if (t.Description == task.Description)
                {
                    Console.WriteLine("Bu basliq var");
                    return;
                }
                Array.Resize(ref tasks, tasks.Length + 1);
                tasks[tasks.Length - 1] = task;

            }
        }


        public MyTask GetByTitle(string title)
        {
            foreach (var t in tasks)
            {
                if (t.Description == title)
                    return t;
            }

            Console.WriteLine("Tapılmadı!");
            return null;
        }


        public void Deleted(int id)
        {
            foreach (var t in tasks)
            {
                if (t.Id == id)
                    Console.WriteLine(id);
            }
            Console.WriteLine("Tapilmadi!");
        }




    }
}
