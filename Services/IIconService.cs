using Mdk0201_SRS1_Var2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Services
{
    /// <summary>
    /// Интерфейс сервиса для работы с иконками
    /// </summary>
    public interface IIconService
    {
        List<Icon> Icons { get; }
        void LoadIconsFromDirectory(string directoryPath);
        Icon GetIconByName(string name);
    }
}
