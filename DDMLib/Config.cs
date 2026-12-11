using System;
using System.Data;
using System.IO;
using IniParser;
using IniParser.Model;
using MySql.Data.MySqlClient;

namespace DDMLib
{
    public static class Config
    {
        private const string IniFileName = "config.ini";

        public static string ConnectionString { get; private set; }

        // Сначала ищем config.ini в рабочей папке (сайт запускается из папки проекта),
        // затем рядом с exe (админка запускается из bin\Debug)
        private static string FindIniFile()
        {
            string[] candidates =
            {
                Path.GetFullPath(IniFileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, IniFileName)
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }

        public static void InitializeConfiguration()
        {
            string iniFilePath = FindIniFile();
            if (iniFilePath == null)
            {
                throw new FileNotFoundException(
                    $"Конфигурационный файл {IniFileName} не найден. " +
                    "Создайте файл config.ini с необходимыми настройками.");
            }

            try
            {
                var parser = new FileIniDataParser();
                var iniData = parser.ReadFile(iniFilePath);

                ConnectionString = iniData["Database"]?["ConnectionString"]?.Trim();

                if (string.IsNullOrWhiteSpace(ConnectionString))
                {
                    throw new ArgumentException(
                        "Строка подключения к базе данных не указана в конфигурационном файле.");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Ошибка чтения конфигурационного файла: {ex.Message}", ex);
            }
        }
        public static bool TestDatabaseConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(ConnectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}