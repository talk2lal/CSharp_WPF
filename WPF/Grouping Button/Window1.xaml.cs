using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace T723599
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            this.DataContext = this;
            IsDocumentProcessed = true;
        }

        public bool IsDocumentProcessed { get; set; }


        private void PART_Editor_PreviewKeyUp(object sender, MouseButtonEventArgs e)
        {
            if (IsDocumentProcessed)
                IsDocumentProcessed = false;
            else
                IsDocumentProcessed = true;
            MessageBox.Show(IsDocumentProcessed.ToString());
        }

    }
}
