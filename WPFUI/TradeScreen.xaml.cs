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
            GroupedInventoryItem groupedInventory = ((FrameworkElement)sender).DataContext as GroupedInventoryItem;

            if (groupedInventory != null) 
            {
                if (session.currentPlayer.gold >= groupedInventory.item.price)
                {
                    session.currentPlayer.SpendGold(groupedInventory.item.price);
                    session.currentTrader.RemoveItemFromInventory(groupedInventory.item);
                    session.currentPlayer.AddItemToInventory(groupedInventory.item);
                }
                else 
                { 
                    MessageBox.Show("You do not have enough gold to buy this item.");
                }
            }
        }

        private void OnClick_Sell(object sender, RoutedEventArgs e)
        {
            GroupedInventoryItem groupedInventory = ((FrameworkElement)sender).DataContext as GroupedInventoryItem;

            if (groupedInventory != null) 
            {
                session.currentPlayer.AddGold(groupedInventory.item.price);
                session.currentTrader.AddItemToInventory(groupedInventory.item);
                session.currentPlayer.RemoveItemFromInventory(groupedInventory.item);
            }
        }

        private void OnClick_Close(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
