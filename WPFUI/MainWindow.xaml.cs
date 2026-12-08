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

using Engine.ViewModels;
using Engine.EventArgs;
using Engine.Models;

namespace WPFUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GameSession _gameSession = new GameSession();
        public MainWindow()
        {
            InitializeComponent();
            
            _gameSession.onMessageRaised += OnGameMessageRaised;

            DataContext = _gameSession;
        }

        private void OnGameMessageRaised(object sender, GameMessageEventArgs e)
        {
            gameMessages.Document.Blocks.Add(new Paragraph(new Run(e.message)));
            gameMessages.ScrollToEnd();
        }

        private void OnClick_North(object sender, RoutedEventArgs e)
        {
            _gameSession.MoveNorth();
        }

        private void OnClick_West(object sender, RoutedEventArgs e)
        {
            _gameSession.MoveWest();
        }

        private void OnClick_East(object sender, RoutedEventArgs e)
        {
            _gameSession.MoveEast();
        }

        private void OnClick_South(object sender, RoutedEventArgs e)
        {
            _gameSession.MoveSouth();
        }

        private void OnClickUseWeapon(object sender, RoutedEventArgs e)
        {
            _gameSession.AttackMonster();
        }

        private void OnClick_UseTrader(object sender, RoutedEventArgs e)
        {
            TradeScreen tradeScreen = new TradeScreen();
            tradeScreen.Owner = this;
            tradeScreen.DataContext = _gameSession;
            tradeScreen.ShowDialog();
        }
        private void OnClick_UseCurrentConsumable(object sender, RoutedEventArgs e) 
        {
            _gameSession.UseCurrentConsumable();
        }

        private void OnClick_Craft(object sender, RoutedEventArgs e) 
        {
            Recipe recipe = ((FrameworkElement)sender).DataContext as Recipe;
            _gameSession.CraftItem(recipe);
        }
    }
}