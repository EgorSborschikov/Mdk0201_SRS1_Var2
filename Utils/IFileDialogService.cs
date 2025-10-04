using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Utils
{
    public interface IFileDialogService
    {
        string ShowOpenDialog(string filter = null);
        string ShowSaveDialog(string filter = null);
        string ShowFolderDialog();
    }
}
