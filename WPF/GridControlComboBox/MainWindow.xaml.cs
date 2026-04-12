using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using System.ComponentModel;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Editors;
using System.Collections;

namespace DXGridSample {
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }

        private void PART_Editor_ProcessNewValue(DependencyObject sender, ProcessNewValueEventArgs e) {
            var source = ((ComboBoxEdit)sender).ItemsSource;
            if (source is IList)
                ((IList)source).Add(e.DisplayText);
        }

        private void PART_Editor_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {

        }
    }
    [POCOViewModel]
    public class MainViewModel {
        public virtual ObservableCollection<Item> Items { get; set; }
        public MainViewModel() {
            Items = new ObservableCollection<Item>();
            for (int i = 0; i < 100; i++)
                Items.Add(new Item());
        }
    }
    public class Item {
        public string Filter { get; set; }
        public ObservableCollection<string> Filters { get; set; }
        public Item() {
            Filters = new ObservableCollection<string>();
        }
    }
}