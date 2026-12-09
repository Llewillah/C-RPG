using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;

using Engine.ViewModels;
using Engine.EventArgs;
using Engine.Models;
using System.Windows.Controls;

namespace WPFUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GameSession _gameSession = new GameSession();
        private readonly Dictionary<Key, Action> _userInputActions = new Dictionary<Key, Action>();
        public MainWindow()
        {
            InitializeComponent();
            
            _gameSession.onMessageRaised += OnGameMessageRaised;

            InitialiseUserInput();

            DataContext = _gameSession;
        }

        private void InitialiseUserInput() 
        {
            _userInputActions.Add(Key.W, () => _gameSession.MoveNorth());
            _userInputActions.Add(Key.A, () => _gameSession.MoveWest());
            _userInputActions.Add(Key.S, () => _gameSession.MoveSouth());
            _userInputActions.Add(Key.D, () => _gameSession.MoveEast());
            _userInputActions.Add(Key.Z, () => _gameSession.AttackMonster());
            _userInputActions.Add(Key.C, () => _gameSession.UseCurrentConsumable());
            _userInputActions.Add(Key.E, () => SetTabFocus("inventoryTabItem"));
            _userInputActions.Add(Key.Q, () => SetTabFocus("questTabItem"));
            _userInputActions.Add(Key.R, () => SetTabFocus("recipeTabItem"));
            _userInputActions.Add(Key.T, () => OnClick_UseTrader(this, new RoutedEventArgs()));
        }

        private void MainWindow_OnKeyDown(object sender, KeyEventArgs e) 
        {
            if (_userInputActions.ContainsKey(e.Key)) 
            {
                _userInputActions[e.Key].Invoke();
            }
        }

        private void SetTabFocus(string tabName) 
        {
            foreach (object item in PlayerDataTabControl.Items)
            { 
                if (item is TabItem tabItem) 
                {
                    if (tabItem.Name == tabName) 
                    {
                        tabItem.IsSelected = true;
                        return;
                    }
                }
            }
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
            if (_gameSession.currentTrader != null)
            {
                TradeScreen tradeScreen = new TradeScreen();
                tradeScreen.Owner = this;
                tradeScreen.DataContext = _gameSession;
                tradeScreen.ShowDialog();
            }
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