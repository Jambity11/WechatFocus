using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace WeChatFocus
{
    [Flags]
    internal enum DiscoverRows
    {
        None = 0, Moments = 1, Channels = 2, Search = 4, Games = 8, MiniPrograms = 16
    }

    internal sealed class Preferences
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WeChatFocus", "settings.xml");

        internal bool Enabled = true;
        internal bool Moments = true;
        internal bool Channels = true;
        internal bool Search;
        internal bool Games;
        internal bool MiniPrograms;

        internal DiscoverRows SelectedRows
        {
            get
            {
                return (Moments ? DiscoverRows.Moments : DiscoverRows.None)
                    | (Channels ? DiscoverRows.Channels : DiscoverRows.None)
                    | (Search ? DiscoverRows.Search : DiscoverRows.None)
                    | (Games ? DiscoverRows.Games : DiscoverRows.None)
                    | (MiniPrograms ? DiscoverRows.MiniPrograms : DiscoverRows.None);
            }
        }

        internal static Preferences Read()
        {
            try
            {
                var root = XElement.Load(SettingsPath);
                return new Preferences
                {
                    Enabled = ReadFlag(root, "enabled"),
                    Moments = ReadFlag(root, "moments"),
                    Channels = ReadFlag(root, "channels"),
                    Search = ReadFlag(root, "search", false),
                    Games = ReadFlag(root, "games", false),
                    MiniPrograms = ReadFlag(root, "miniPrograms", false)
                };
            }
            catch (IOException) { return new Preferences(); }
            catch (UnauthorizedAccessException) { return new Preferences(); }
            catch (XmlException) { return new Preferences(); }
        }

        internal bool TrySave()
        {
            string tempPath = SettingsPath + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                new XElement("settings", new XAttribute("enabled", Enabled),
                    new XAttribute("moments", Moments), new XAttribute("channels", Channels),
                    new XAttribute("search", Search), new XAttribute("games", Games),
                    new XAttribute("miniPrograms", MiniPrograms)).Save(tempPath);

                if (File.Exists(SettingsPath))
                    File.Replace(tempPath, SettingsPath, null);
                else
                    File.Move(tempPath, SettingsPath);
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        private static bool ReadFlag(XElement root, string name, bool defaultValue = true)
        {
            bool value;
            return Boolean.TryParse((string)root.Attribute(name), out value) ? value : defaultValue;
        }
    }
}
