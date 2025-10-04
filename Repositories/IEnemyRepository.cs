using Mdk0201_SRS1_Var2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Repositories
{
    /// <summary>
    /// Интерфейс репозитория для работы с противниками
    /// </summary>
    public interface IEnemyRepository
    {
        void SaveEnemies(IEnumerable<Enemy> enemies, string filePath);
        List<Enemy> LoadEnemies(string filePath);
    }
}
