using Mdk0201_SRS1_Var2.Models;
using Mdk0201_SRS1_Var2.Services;
using Mdk0201_SRS1_Var2.Utils;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows;

namespace Mdk0201_SRS1_Var2.ViewModels
{
    /// <summary>
    /// Main ViewModel для главного окна приложения
    /// </summary>
    public class MainViewModel : ObservableObject
    {
        private readonly IEnemyService _enemyService;
        private readonly IIconService _iconService;
        private readonly IFileDialogService _fileDialogService;

        private Enemy _selectedEnemy;

        public ObservableCollection<Enemy> Enemies => _enemyService.Enemies;
        public ObservableCollection<Icon> Icons { get; }

        public Enemy SelectedEnemy
        {
            get => _selectedEnemy;
            set => SetProperty(ref _selectedEnemy, value);
        }

        // Команды
        public ICommand AddEnemyCommand { get; }
        public ICommand RemoveEnemyCommand { get; }
        public ICommand SaveEnemiesCommand { get; }
        public ICommand LoadEnemiesCommand { get; }
        public ICommand LoadIconsCommand { get; }

        public MainViewModel()
        {
            // Инициализация сервисов
            _fileDialogService = new FileDialogService();
            _iconService = new IconService();

            var enemyRepository = new Repositories.EnemyRepository();
            _enemyService = new EnemyService(enemyRepository);

            Icons = new ObservableCollection<Icon>();

            // Инициализация команд
            AddEnemyCommand = new RelayCommand(AddEnemy);
            RemoveEnemyCommand = new RelayCommand(RemoveEnemy, CanRemoveEnemy);
            SaveEnemiesCommand = new RelayCommand(SaveEnemies);
            LoadEnemiesCommand = new RelayCommand(LoadEnemies);
            LoadIconsCommand = new RelayCommand(LoadIcons);
        }

        private void AddEnemy(object parameter)
        {
            var newEnemy = new Enemy("Новый противник", 100, 10, 1.0, 50, "");
            _enemyService.AddEnemy(newEnemy);
            SelectedEnemy = newEnemy;
        }

        private void RemoveEnemy(object parameter)
        {
            if (SelectedEnemy != null)
            {
                _enemyService.RemoveEnemy(SelectedEnemy);
                SelectedEnemy = null;
            }
        }

        private bool CanRemoveEnemy(object parameter) => SelectedEnemy != null;

        private void SaveEnemies(object parameter)
        {
            string filePath = _fileDialogService.ShowSaveDialog("JSON files|*.json");
            if (!string.IsNullOrEmpty(filePath))
            {
                _enemyService.SaveEnemies(filePath);
                MessageBox.Show("Список противников успешно сохранен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LoadEnemies(object parameter)
        {
            string filePath = _fileDialogService.ShowOpenDialog("JSON files|*.json");
            if (!string.IsNullOrEmpty(filePath))
            {
                _enemyService.LoadEnemies(filePath);
                MessageBox.Show("Список противников успешно загружен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LoadIcons(object parameter)
        {
            string directoryPath = _fileDialogService.ShowFolderDialog();
            if (!string.IsNullOrEmpty(directoryPath))
            {
                _iconService.LoadIconsFromDirectory(directoryPath);
                Icons.Clear();
                foreach (var icon in _iconService.Icons)
                {
                    Icons.Add(icon);
                }
            }
        }
    }
}
