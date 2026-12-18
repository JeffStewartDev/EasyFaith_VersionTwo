using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class Constants
    {
        public const string DatabaseFilename = "religious_texts.g.db";

        public static string BundlePath = $"Resources{Path.DirectorySeparatorChar}Data{Path.DirectorySeparatorChar}";

        public static string JsonAssetsPath = $"assets/data/";

        public static string AppDataDirectoryPath => $"";

        public static string DatabaseFilePath => $"Data Source={DatabaseFilename}";

        public static string DatabaseConnectionString => $"Data Source={DatabaseFilePath}";

    }
}
