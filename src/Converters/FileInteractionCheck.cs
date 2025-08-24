using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;
using Godot;
using Mallet.src.Singletons;


namespace Mallet.src.Converters
{
    [GlobalClass]
    public partial class FileInteractionCheck : Node
    {
        public string CheckExistanceInMod(string filepath)
        {
            var filename = filepath.GetFile();

            string ModBasePath = $@"{GlobalVariables.UserAppdataFilepath}/data/mods/{GlobalVariables.ActiveProjectName}/";
            var file = Directory.GetFiles(ModBasePath, filename, SearchOption.AllDirectories).FirstOrDefault();
            if (file == null)
            {
                return filepath;
            }
            else
            {
                return file;
            }
        }

    }
}
