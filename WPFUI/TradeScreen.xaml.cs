using Engine.Models;
using Engine.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPFUI
{
    /// <summary>
    /// Interaction logic for TradeScreen.xaml
    /// </summary>
    public partial class TradeScreen : Window
    {
        public GameSession session => DataContext as GameSession;
        public TradeScreen()
        {
            InitializeComponent();
        }

        private void OnClick_Buy(object sender, RoutedEventArgs e)
        {
            GameItem item = ((FrameworkElement)sender).DataContext as GameItem;

            if (item != null) 
            {
                if (session.currentPlayer.gold >= item.price)
                {
                    session.currentPlayer.gold -= item.price;
                    session.currentTrader.RemoveItemFromInventory(item);
                    session.currentPlayer.AddItemToInventory(item);
                }
                else 
                { 
                    MessageBox.Show("You do not have enough gold to buy this item.");
                }
            }
        }

        private void OnClick_Sell(object sender, RoutedEventArgs e)
        {
            GameItem item = ((FrameworkElement)sender).DataContext as GameItem;

            if (item != null) 
            {
                session.currentPlayer.gold += item.price;
                session.currentTrader.AddItemToInventory(item);
                session.currentPlayer.RemoveItemFromInventory(item);
            }
        }

        private void OnClick_Close(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
