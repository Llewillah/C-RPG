using System.Collections.ObjectModel;


namespace Engine.Models
{
    public class Player : LivingEntity
    {
        //propereties
        #region 
        private string _charClass;
        private int _experience;

        public string charClass 
        { 
            get { return _charClass; } 
            set { _charClass = value; OnPropertyChanged(); } 
        }
        public int experience 
        { 
            get { return _experience; } 
            private set { 
                _experience = value; 
                OnPropertyChanged();
                SetLevel();
            } 
        }

        public ObservableCollection<QuestStatus> quests { get;} = new ObservableCollection<QuestStatus>();
        public ObservableCollection<Recipe> recipes { get; } = new ObservableCollection<Recipe>();

        #endregion

        public event EventHandler OnLeveledUp;

        public Player(string name, string charClass, int experience, int maximumHitPoints, int gold) : base(name, maximumHitPoints, gold) 
        {
            this.charClass = charClass;
            this.experience = experience;
        }

        public void AddExperience(int experience) 
        {
            this.experience += experience;
        }

        public void LearnRecipe(Recipe recipe) 
        {
            if (!recipes.Any(r => r.id == recipe.id)) 
            {
                recipes.Add(recipe);
            }
        }
        private void SetLevel() 
        {
            int originalLevel = level;

            level = experience / 100 + 1;

            if (level != originalLevel) 
            {
                maximumHitPoints = level * 10;

                OnLeveledUp?.Invoke(this, System.EventArgs.Empty);
            }
        }
    }
}
