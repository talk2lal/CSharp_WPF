using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T723599 {
    public class MainWindowViewModel {
        protected MainWindowViewModel() {
            Items = new ObservableCollection<Item>();
            Sections = new ObservableCollection<Section>(); //   
            Sections.Add(new Section() { ID = 1, Name = "alpha" });
            Sections.Add(new Section() { ID = 2, Name = "beta" });
            Sections.Add(new Section() { ID = 3, Name = "gamma" });
            Sections.Add(new Section() { ID = 4, Name = "delta" });

            Items.Add(new Item() { ID = 1, Name = "Item ", SectionID = 1, Marks = 95, Subject = "Science", Status = false });
            Items.Add(new Item() { ID = 2, Name = "Item ", SectionID = 2, Marks = 65, Subject = "Maths", Status = true });
            Items.Add(new Item() { ID = 3, Name = "Item ", SectionID = 3, Marks = 75, Subject = "English", Status = false });
            Items.Add(new Item() { ID = 4, Name = "Item ", SectionID = 4, Marks = 85, Subject = "Science", Status = false });
            Items.Add(new Item() { ID = 5, Name = "Item ", SectionID = 2, Marks = 45, Subject = "Maths", Status = true });
            Items.Add(new Item() { ID = 6, Name = "Item ", SectionID = 3, Marks = 55, Subject = "English", Status = false });
        }
        public virtual ObservableCollection<Section> Sections { get; set; }
        public virtual ObservableCollection<Item> Items { get; set; }
    }
    public class Item : BindableBase {
        public int ID { get; set; }
        public string Name { get; set; }
        public int SectionID { get; set; }
        public string Subject { get; set; }
        public int Marks { get; set; }
        public bool Status
        {
            get { return GetProperty(() => Status); }
            set { SetProperty(() => Status, value); }
        }
    }

    public class Section
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
}
