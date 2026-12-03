using CsvHelper;
using CsvHelper.Configuration;
using ConvertCSV.Models;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;

public static class CsvConverter{
    public static Task ConvertAsync(string inputPath, string outputPath) {
        var readConfig = new CsvConfiguration(CultureInfo.InvariantCulture) {
            Delimiter = ";",
            HasHeaderRecord = true,
            MissingFieldFound = null,
            HeaderValidated = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim
        };

        var writeConfig = new CsvConfiguration(CultureInfo.InvariantCulture) {
            Delimiter = ",",
            HasHeaderRecord = true,
            Encoding = new UTF8Encoding(true) // BOM для Excel
        };

        try {
            using (var reader = new StreamReader(inputPath, Encoding.GetEncoding(1251)))
            using (var csv = new CsvReader(reader, readConfig)) {
                // 1. Читаем
                List<InCSVRow> input;
                csv.Context.RegisterClassMap<InCSVMap>();
                input = csv.GetRecords<InCSVRow>().ToList();
                // 2. Маппим в другую модель
                var output = input.Select(CsvMapper.Map).ToList();

                if (File.Exists(outputPath)) {
                    File.Delete(outputPath);
                }

                // 3. Пишем с другими именами колонок
                using var writer = new StreamWriter(outputPath, false, writeConfig.Encoding);
                using var csvWriter = new CsvWriter(writer, writeConfig);
                csvWriter.Context.RegisterClassMap<OutCSVMap>();
                csvWriter.WriteRecords(output);
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Ошибка чтения CSV, проверьте файлы", "Ошибка", MessageBoxButton.OK,
                MessageBoxImage.Error);
            return Task.FromException(ex);
        }

        return Task.CompletedTask;
    }
}