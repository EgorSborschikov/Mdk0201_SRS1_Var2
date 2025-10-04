using Mdk0201_SRS1_Var2.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Services
{
    /// <summary>
    /// Интерфейс сервиса для работы с противниками
    /// </summary>
    public interface IEnemyService
    {
        ObservableCollection<Enemy> Enemies { get; }
        void AddEnemy(Enemy enemy);
        void RemoveEnemy(Enemy enemy);
        void UpdateEnemy(Enemy enemy, string name, int health, int damage, double speed, int reward, string iconPath);
        void SaveEnemies(string filePath);
        void LoadEnemies(string filePath);
    }
}
