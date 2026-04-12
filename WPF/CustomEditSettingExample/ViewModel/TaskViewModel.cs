using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CustomEditSettingExample
{
    class TaskViewModel
    {
        private ObservableCollection<Task> _List;
        public ObservableCollection<Task> List {
            get {
                if (_List == null) {
                    _List = new ObservableCollection<Task>();
                    Random rand = new Random();
                    for (int i = 0; i < 10; i++) {
                        _List.Add(new Task() { Name = "Task" + i, Date = DateTime.Now.AddDays(new Random(i).Next(1, 31)), Science = (rand.Next(50, 100)), Maths = rand.Next(50, 100), Social =rand.Next(50, 100) });
                    }
                }
                return _List;
            }
        }

        public class Task
        {
            public string Name { get; set; }
            public DateTime Date { get; set; }
            public long Science { get; set; }
            public long Maths { get; set; }
            public long Social { get; set; }
        }
    }
}
