using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.IO;
using DevExpress.Xpf.Core.Serialization;
using DevExpress.Xpf.Grid;

namespace DXGrid_GridLayout {
    public partial class MainPage : UserControl {
        public static readonly DependencyProperty IsLayoutSavedProperty =
            DependencyProperty.Register("IsLayoutSaved", typeof(bool), typeof(MainPage), null);
        public bool IsLayoutSaved {
            get { return (bool)GetValue(IsLayoutSavedProperty); }
            set { SetValue(IsLayoutSavedProperty, value); }
        }
        MemoryStream layoutStream;
        public MainPage() {
            DataContext = this;
            InitializeComponent();
            IsLayoutSaved = true;// false;
            grid.ItemsSource = IssueList.GetData();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e) {
            layoutStream = new MemoryStream();
            grid.SaveLayoutToStream(layoutStream);
            IsLayoutSaved = true;
            grid.SaveLayoutToXml("c:\\temp\\layout.xml");
        }
        private void LoadButton_Click(object sender, RoutedEventArgs e) {
            layoutStream.Position = 0;
            //grid.RestoreLayoutFromStream(layoutStream);
            if (System.IO.File.Exists("c:\\temp\\layout.xml"))
                grid.RestoreLayoutFromXml("c:\\temp\\layout.xml");
        }

        private void Button_Click(object sender, RoutedEventArgs e) {
            grid.Columns.Add(new DevExpress.Xpf.Grid.GridColumn() { FieldName = "IsPrivate" });
        }

        void column_AllowProperty(object sender, AllowPropertyEventArgs e)
        {
            e.Allow = e.DependencyProperty == GridColumn.ActualWidthProperty ||
                      e.DependencyProperty == GridColumn.FieldNameProperty ||
                      e.DependencyProperty == GridColumn.VisibleProperty;
        }

        private void SupplementLegalFeeView_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            try
            {
                if (e.Value != null)
                {
                    string feeAsString = e.Value.ToString();
                    var selectedRow = (IssueDataObject)grid.SelectedItem;
                    selectedRow.Total = selectedRow.Price * selectedRow.ItemCount;
                }
            }
            catch { }
        }

        void OnInitNewRow(object sender, InitNewRowEventArgs e)
        {
            grid.SetCellValue(e.RowHandle, "ItemCount", 10);
            grid.SetCellValue(e.RowHandle, "Price", 50);
        }


    }

    public class IssueList {
        static public List<IssueDataObject> GetData() {
            List<IssueDataObject> data = new List<IssueDataObject>();
            data.Add(new IssueDataObject() {
                IssueName = "Transaction History",
                IssueType = "Bug", IsPrivate = true,
                Price = 10,
                ItemCount = 1,
                Total = 10
            });
            data.Add(new IssueDataObject() {
                IssueName = "Ledger: Inconsistency",
                IssueType = "Bug", IsPrivate = false,
                Price = 10,
                ItemCount = 1,
                Total = 10
            });
            data.Add(new IssueDataObject() {
                IssueName = "Data Import",
                IssueType = "Request", IsPrivate = false,
                Price = 10,
                ItemCount = 1,
                Total = 10
            });
            data.Add(new IssueDataObject() {
                IssueName = "Data Archiving",
                IssueType = "Request", IsPrivate = true,
                Price = 10,
                ItemCount = 1,
                Total = 10
            });
            return data;
        }
    }

    public class IssueDataObject {
        public string IssueName { get; set; }
        public string IssueType { get; set; }
        public bool IsPrivate { get; set; }
        public long Price { get; set; }
        public long ItemCount { get; set; }
        public long Total { get; set; }
    }
}
