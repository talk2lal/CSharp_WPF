using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DevExpress.Xpf.Core;

namespace T723599 {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : ThemedWindow {
        public MainWindow() {
            InitializeComponent();

            GridSection.Columns["Marks"].GroupIndex = 1;
            GridSection.Columns["Subject"].GroupIndex = 0;
            GridSection.ExpandAllGroups();
        }

        private void btnStage_Checked(object sender, RoutedEventArgs e)
        {
            //var selectedItem = GridSection.SelectedItem;
            if (GridSection.IsGroupRowHandle(MyTableView.FocusedRowHandle))
            {
                //Get the number of immediate children 
                int childCount = GridSection.GetChildRowCount(MyTableView.FocusedRowHandle);
                for (int i = 0; i < childCount; i++)
                {
                    //Get the handle of a child row with the required index 
                    int childHandle = GridSection.GetChildRowHandle(MyTableView.FocusedRowHandle, i);

                    object row = GridSection.GetRow(childHandle);

                    (row as Item).Status = true;
                }
            }
        }

        private void btnStage_Unchecked(object sender, RoutedEventArgs e)
        {
            //var selectedItem = GridSection.SelectedItem;
            if (GridSection.IsGroupRowHandle(MyTableView.FocusedRowHandle))
            {
                //Get the number of immediate children 
                int childCount = GridSection.GetChildRowCount(MyTableView.FocusedRowHandle);
                for (int i = 0; i < childCount; i++)
                {
                    //Get the handle of a child row with the required index 
                    int childHandle = GridSection.GetChildRowHandle(MyTableView.FocusedRowHandle, i);

                    object row = GridSection.GetRow(childHandle);

                    (row as Item).Status = false;
                }
            }
        }
    }
}
