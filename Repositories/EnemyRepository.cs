using Mdk0201_SRS1_Var2.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Repositories
{
    /// <summary>
    /// Репозиторий для сохранения и загрузки противников в JSON-формате
    /// </summary>
    public class EnemyRepository : IEnemyRepository
    {
        /// <summary>
        /// Сохранение списка противников в JSON файл
        /// </summary>
        public void SaveEnemies(IEnumerable<Enemy> enemies, string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true,
            };

            string jsonString = JsonSerializer.Serialize(enemies, options);
            File.WriteAllText(filePath, jsonString);
        }

        /// <summary>
        /// Загрузка списка противников из JSON файла
        /// </summary>
        public List<Enemy> LoadEnemies(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<Enemy>();
            
            string jsonString = File.ReadAllText(filePath);

            // Для приватных полей используется ручная десериализация
            var enemyDataList = JsonSerializer.Deserialize<List<EnemyData>>(jsonString);
        
            var enemies = new List<Enemy>();

            foreach (var data in enemyDataList)
            {
                var enemy = new Enemy(
                    data.Name,
                    data.Health,
                    data.Damage,
                    data.Speed,
                    data.Reward,
                    data.IconPath
                );
                enemies.Add(enemy);
            }

            return enemies;
        }

        /// <summary>
        /// Вспомогательный класс для десериализации JSON
        /// </summary>
        private class EnemyData
        {
            public string Name { get; set; }
            public int Health { get; set; }
            public int Damage { get; set; }
            public double Speed { get; set; }
            public int Reward { get; set; }
            public string IconPath { get; set; }
        }
    }
}
