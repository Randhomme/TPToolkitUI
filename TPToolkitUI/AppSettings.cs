using System.IO;
using System.Xml.Serialization;
using TPToolkitLib.MeshScene.Classes;
using TPToolkitLib.Strings;
using TPToolkitLib.Tools;
using TPToolkitLib.WorldObject;
using TPToolkitLib.WorldObject.Definitions.CustomInfoFactories;
using TPToolkitUI.Enums;

namespace TPToolkitUI
{
    public class AppSettings
    {
        public static IList<WorldObjectType> Asteroids { get; } = [];
        public static IList<WorldObjectType> Bullets { get; } = [];
        public static IList<WorldObjectType> Guns { get; } = [];
        public static IList<string> Effects { get; } = [];
        public static IList<string> HudEntries { get; } = [];
        public static IList<string> Meshes { get; } = [];
        public static IList<MsbScene> MeshScenes { get; } = [];
        public static IList<string> RenderEffects { get; } = [];
        public static IList<string> SoundDialogues { get; } = [];
        public static IList<string> SoundEffects { get; } = [];
        public static IList<GameHeaderStrings> TPGameHeaderStrings { get; } = [];

        private readonly string filename = "TPToolkitUI.xml";
        public string TPGameDirectory { get; set; } = string.Empty;
        public bool ExportLods { get; set; } = true;
        public string LastMDBImportDirectory { get; set; } = string.Empty;
        public string LastMDBExportDirectory { get; set; } = string.Empty;
        public string LastMSBImportDirectory { get; set; } = string.Empty;
        public string LastMSBExportDirectory { get; set; } = string.Empty;
        public string Last3DFileImportDirectory { get; set; } = string.Empty;
        public string Last3DFileExportDirectory { get; set; } = string.Empty;
        public string LastWorldObjectImportDirectory { get; set; } = string.Empty;
        public string LastWorldObjectExportDirectory { get; set; } = string.Empty;
        public string LastTranslationImportDirectory { get; set; } = string.Empty;
        public string LastTranslationExportDirectory { get; set; } = string.Empty;
        public string LastGameHeadersImportDirectory { get; set; } = string.Empty;
        public string LastGameHeadersExportDirectory { get; set; } = string.Empty;
        public File3DFormat Prefered3DFileFormat { get; set; } = File3DFormat.glb;
        public void Load()
        {
            try
            {
                using (var reader = new StreamReader(File.OpenRead(filename)))
                {
                    var xmls = new XmlSerializer(typeof(AppSettings));
                    var newSettings = (AppSettings)xmls.Deserialize(reader);
                    TPGameDirectory = newSettings.TPGameDirectory;
                    ExportLods = newSettings.ExportLods;
                    LastMDBImportDirectory = newSettings.LastMDBImportDirectory;
                    LastMDBExportDirectory = newSettings.LastMDBExportDirectory;
                    LastMSBImportDirectory = newSettings.LastMSBImportDirectory;
                    LastMSBExportDirectory = newSettings.LastMSBExportDirectory;
                    Last3DFileImportDirectory = newSettings.Last3DFileImportDirectory;
                    Last3DFileExportDirectory = newSettings.Last3DFileExportDirectory;
                    LastWorldObjectImportDirectory = newSettings.LastWorldObjectImportDirectory;
                    LastWorldObjectExportDirectory = newSettings.LastWorldObjectExportDirectory;
                    LastTranslationImportDirectory = newSettings.LastTranslationImportDirectory;
                    LastTranslationExportDirectory = newSettings.LastTranslationExportDirectory;
                    LastGameHeadersImportDirectory = newSettings.LastGameHeadersImportDirectory;
                    LastGameHeadersExportDirectory = newSettings.LastGameHeadersExportDirectory;
                    Prefered3DFileFormat = newSettings.Prefered3DFileFormat;
                }
            }
            catch
            {
                Save();
            }
        }

        public void Save()
        {
            try
            {
                using (var writer = new StreamWriter(File.Open(filename, FileMode.Create, FileAccess.ReadWrite)))
                {
                    var xmls = new XmlSerializer(typeof(AppSettings));
                    xmls.Serialize(writer, this);
                }
            }
            catch { }
        }

        public static void RefreshCollections()
        {
            Asteroids.Clear();
            Bullets.Clear();
            Guns.Clear();
            Effects.Clear();
            HudEntries.Clear();
            Meshes.Clear();
            MeshScenes.Clear();
            RenderEffects.Clear();
            SoundDialogues.Clear();
            SoundEffects.Clear();
            TPGameHeaderStrings.Clear();
            foreach (var item in TPGameTool.WorldObjects)
            {
                if (item.CustomInfoDefinition is AsteroidCustomInfoFactory)
                    Asteroids.Add(item);
                else if (item.CustomInfoDefinition is BulletCustomInfoFactory)
                    Bullets.Add(item);
                else if (item.CustomInfoDefinition is GunCustomInfoFactory)
                    Guns.Add(item);
            }
            foreach (var item in TPGameTool.Effects)
            {
                Effects.Add(item);
            }
            foreach (var item in TPGameTool.HudEntries)
            {
                HudEntries.Add(item);
            }
            foreach (var item in TPGameTool.Meshes)
            {
                Meshes.Add(item);
            }
            MeshScenes.Add(MsbScene.None);
            foreach (var item in TPGameTool.MeshScenes)
            {
                MeshScenes.Add(item);
            }
            foreach (var item in TPGameTool.RenderEffects)
            {
                RenderEffects.Add(item);
            }
            foreach (var item in TPGameTool.SoundDialogues)
            {
                SoundDialogues.Add(item);
            }
            foreach (var item in TPGameTool.SoundEffects)
            {
                SoundEffects.Add(item);
            }
            foreach (var item in TPGameTool.TPGameHeaderStrings)
            {
                TPGameHeaderStrings.Add(item);
            }
        }
    }
}
