#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace Editor
{
    public static class LocalizationCharsetExporter
    {
        [MenuItem("Tools/Localization/Export Charset")]
        public static void Export()
        {
            ExportLocaleCharset("en", "Assets/Localization/Charset/en.txt");
            ExportLocaleCharset("ko", "Assets/Localization/Charset/kr.txt");
            ExportLocaleCharset("ja", "Assets/Localization/Charset/jp.txt");
            AssetDatabase.Refresh();
            Debug.Log("Charset export completed.");
        }

        private static void ExportLocaleCharset(string localeCode, string outputPath)
        {
            var charset = new HashSet<char>();
            var collections = LocalizationEditorSettings.GetStringTableCollections();
            foreach (var collection in collections)
            {
                var table = collection.GetTable(localeCode) as StringTable;

                if (table == null)
                    continue;

                foreach (var entry in table.Values)
                {
                    var text = entry.LocalizedValue;

                    if (string.IsNullOrEmpty(text))
                        continue;

                    text = CleanText(text);

                    foreach (var c in text)
                    {
                        if (!char.IsControl(c))
                        {
                            charset.Add(c);
                        }
                    }
                }
            }

            AddCommonCharacters(charset);

            var chars = new List<char>(charset);
            chars.Sort();

            var builder = new StringBuilder();
            foreach (var c in chars)
            {
                builder.Append(c);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            File.WriteAllText(outputPath, builder.ToString(), Encoding.UTF8);
            AssetDatabase.ImportAsset(outputPath);
            Debug.Log($"Exported charset: {outputPath}");
        }

        private static string CleanText(string text)
        {
            text = Regex.Replace(text, @"</?[^>]+>", string.Empty);
            text = Regex.Replace(text, @"\{[^{}:]+\}", string.Empty);
            text = text.Replace("\r", string.Empty)
                .Replace("\n", string.Empty)
                .Replace("\t", string.Empty);

            return text;
        }

        private static void AddCommonCharacters(HashSet<char> charset)
        {
            const string commonChars =
                "0123456789" +
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz" +
                "!@#$%^&*()-_=+[]{}<>?/|\\~`.,:;\"' " +
                "♥★☆○●■□";

            foreach (var c in commonChars)
            {
                charset.Add(c);
            }
        }
    }
}
#endif
