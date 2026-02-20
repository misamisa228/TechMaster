using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace TechMaster.Infrastructure.Services
{
    public static class PasswordBoxHelper
        {
            public static readonly DependencyProperty BoundPasswordProperty =
                DependencyProperty.RegisterAttached("BoundPassword",
                    typeof(string), typeof(PasswordBoxHelper),
                    new FrameworkPropertyMetadata(string.Empty, OnBoundPasswordChanged));

            public static string GetBoundPassword(DependencyObject d)
            {
                return (string)d.GetValue(BoundPasswordProperty);
            }

            public static void SetBoundPassword(DependencyObject d, string value)
            {
                d.SetValue(BoundPasswordProperty, value);
            }

            private static void OnBoundPasswordChanged(DependencyObject d,
                DependencyPropertyChangedEventArgs e)
            {
                if (d is PasswordBox passwordBox)
                {
                    passwordBox.PasswordChanged -= HandlePasswordChanged;

                    if (!string.Equals((string)e.NewValue, passwordBox.Password))
                    {
                        passwordBox.Password = (string)e.NewValue;
                    }

                    passwordBox.PasswordChanged += HandlePasswordChanged;
                }
            }

            private static void HandlePasswordChanged(object sender, RoutedEventArgs e)
            {
                if (sender is PasswordBox passwordBox)
                {
                    SetBoundPassword(passwordBox, passwordBox.Password);
                }
            }
        }
}
