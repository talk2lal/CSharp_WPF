using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;

namespace DXGrid_GridLayout {
    public partial class Window1 : Window {
        MemoryStream layoutStream;
        public Window1() {
            InitializeComponent();
            grid.ItemsSource = IssueList.GetData();
        }

        void OnSaveLayout(object sender, RoutedEventArgs e) {
            layoutStream = new MemoryStream();
            grid.SaveLayoutToStream(layoutStream);
        }
        void OnRestoreLayout(object sender, RoutedEventArgs e) {
            layoutStream.Position = 0;
            grid.RestoreLayoutFromStream(layoutStream);
        }
        void OnAddNewColumn(object sender, RoutedEventArgs e) {
            grid.Columns.Add(new DevExpress.Xpf.Grid.GridColumn() { FieldName = "IsPrivate" });
        }
    }

    public class IssueList {
        static public ObservableCollection<IssueDataObject> GetData() {
            var StatusListCollection1 = new List<Status>();
            StatusListCollection1.Add(new Status { Id = 1, StatusName = "Major" }); StatusListCollection1.Add(new Status { Id = 2, StatusName = "Minor" });
            var StatusListCollection2 = new List<Status>();
            StatusListCollection2.Add(new Status { Id = 1, StatusName = "Approve" }); StatusListCollection2.Add(new Status { Id = 2, StatusName = "Reject" });
            var StatusListString1 = new List<string>();
            StatusListString1.Add("Major"); StatusListString1.Add("Minor");
            var StatusListString2 = new List<string>();
            StatusListString2.Add("Approve"); StatusListString2.Add("Reject");

            ObservableCollection<IssueDataObject> data = new ObservableCollection<IssueDataObject>();
            data.Add(new IssueDataObject() { IssueName = "Transaction History", IssueType = "Bug", IsPrivate = true, StatusId = 1, StatusName = "Major", StatusList = StatusListCollection1, StatusListString = StatusListString1 });
            data.Add(new IssueDataObject() { IssueName = "Ledger: Inconsistency", IssueType = "Bug", IsPrivate = false, StatusId = 2, StatusName = "Minor", StatusList = StatusListCollection1, StatusListString = StatusListString1 });
            data.Add(new IssueDataObject() { IssueName = "Data Import", IssueType = "Request", IsPrivate = false, StatusId = 1, StatusName = "Approve", StatusList = StatusListCollection2, StatusListString = StatusListString2 });
            data.Add(new IssueDataObject() { IssueName = "Data Archiving", IssueType = "Request", IsPrivate = true, StatusId = 2, StatusName = "Reject", StatusList = StatusListCollection2, StatusListString = StatusListString2 });
            return data;
        }
    }
    public class IssueDataObject {
        public string IssueName { get; set; }
        public string IssueType { get; set; }
        public bool IsPrivate { get; set; }
        public long StatusId { get; set; }
        public string StatusName { get; set; }
        public List<Status> StatusList { get; set; }
        public List<string> StatusListString { get; set; }
    }
    public class Status
    {
        public long Id { get; set; }
        public string StatusName { get; set; }
    }
}
