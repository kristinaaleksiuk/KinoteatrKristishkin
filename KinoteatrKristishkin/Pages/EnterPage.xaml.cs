using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using System.Windows.Shapes;
using KinoteatrKristishkin;

namespace KinoteatrKristishkin.Pages
{
      public partial class EnterPage : Page
{
    public EnterPage()
    {
        InitializeComponent();
    }

    private void TextBlock_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        NavigationService.Navigate(new RegestrationPage());
    }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }
        private void Back(object sender, RoutedEventArgs e)
    {
        NavigationService.GoBack();
    }
}
}
//{
//    public partial class EnterPage : Page
//    {
//        public EnterPage()
//        {
//            InitializeComponent();
//        }

//        private void TextBlock_PreviewMouseDown(object sender, MouseButtonEventArgs e)
//        {
//            NavigationService.Navigate(new RegestrationPage());
//        }

//        private void Button_Click(object sender, RoutedEventArgs e)
//        {
//            NavigationService.Navigate(new Uri("/FilmPage.xaml", UriKind.Relative));
//        }

//        private void Back(object sender, RoutedEventArgs e)
//        {
//            NavigationService.GoBack();
//        }
//    }
//}
