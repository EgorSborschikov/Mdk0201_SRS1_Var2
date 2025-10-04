using Mdk0201_SRS1_Var2.Models;
using Mdk0201_SRS1_Var2.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Services
{
    /// <summary>
    /// Сервис для управления противниками
    /// </summary>
    public class EnemyService : IEnemyService
    {
        private readonly IEnemyRepository _enemyRepository;
        public ObservableCollection<Enemy> Enemies { get; }

        public EnemyService(IEnemyRepository enemyRepository)
        {
            _enemyRepository = enemyRepository;
            Enemies = new ObservableCollection<Enemy>();
        }

        public void AddEnemy(Enemy enemy)
        {
            Enemies.Add(enemy);
        }

        public void RemoveEnemy(Enemy enemy)
        {
            Enemies.Remove(enemy);
        }

        public void UpdateEnemy(Enemy enemy, string name, int health, int damage, double speed, int reward, string iconPath)
        {
            enemy.Update(name, health, damage, speed, reward, iconPath);
        }

        public void SaveEnemies(string filePath)
        {
            _enemyRepository.SaveEnemies(Enemies, filePath);
        }

        public void LoadEnemies(string filePath)
        {
            var loadedEnemies = _enemyRepository.LoadEnemies(filePath);
            Enemies.Clear();
            foreach (var enemy in loadedEnemies)
            {
                Enemies.Add(enemy);
            }
        }
    }
}
