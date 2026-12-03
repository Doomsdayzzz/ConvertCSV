using ConvertCSV.Models;

public static class CsvMapper
{
    // Разбиение ФИО: "Иванов Иван Иванович" → (Фамилия, Имя, Отчество)
    private static (string fam, string imya, string otch) SplitFio(string? fio)
    {
        if (string.IsNullOrWhiteSpace(fio))
            return ("", "", "");

        var parts = fio.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            1 => (parts[0], "", ""),
            2 => (parts[0], parts[1], ""),
            _ => (parts[0], parts[1], string.Join(' ', parts[2..]))
        };
    }
    public static string FormatSnils(string snils)
    {
        if (string.IsNullOrWhiteSpace(snils))
            return snils;

        // Оставляем только цифры на случай, если в строке уже есть пробелы или дефисы
        string digits = new string(snils.Where(char.IsDigit).ToArray());

        if (digits.Length != 11)
            throw new ArgumentException("СНИЛС должен состоять ровно из 11 цифр.", nameof(snils));

        return $"{digits[..3]}-{digits[3..6]}-{digits[6..9]} {digits[9..]}";
    }

    public static OutCSVRow Map(InCSVRow src)
    {
        var (famP, imyaP, otchP) = SplitFio(src.FioPoluchatelya);
        var (famO, imyaO, otchO) = SplitFio(src.FioLitsaOsnovaniya);
        
        return new OutCSVRow
        {
            // === Прямые соответствия ===
            IDPaketa = src.VneshniyUuidPaketa ?? "",
            ReshenieIDZapisi = src.VneshniyUuidFakta ?? "",
            ResheniePoluchatelSNILS = FormatSnils(src.SnilsPoluchatelya) ?? "",
            ReshenieKodLMSZ = src.KodLmsz ?? "",
            ReshenieRekvizityResheniyaDataResheniya = src.DataResheniya ?? "",
            ReshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaDataS = src.DataNachala ?? "",
            ReshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaDataPo = src.DataOkonchaniya ?? "",
            ReshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaSummaKolichestvo = src.RazmerNaznacheniya ?? "",
            ReshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaDenezhnyyEkvivalent = src.SummaEkvivalent ?? "",
            ReshenieSvedeniyaONaznacheniiSvyazannoeLitsoSNILS = src.SnilsLitsaOsnovaniya ?? "",
            ReshenieRekvizityResheniyaTekhnicheskieDataVremya = src.DataZagruzki ?? "",

            // === Разбиение ФИО получателя ===
            ResheniePoluchatelFIOFamiliya = famP,
            ResheniePoluchatelFIOImya = imyaP,
            ResheniePoluchatelFIOOtchestvo = otchP,

            // === Разбиение ФИО лица-основания ===
            ReshenieSvedeniyaONaznacheniiSvyazannoeLitsoFIOFamiliya = famO,
            ReshenieSvedeniyaONaznacheniiSvyazannoeLitsoFIOImya = imyaO,
            ReshenieSvedeniyaONaznacheniiSvyazannoeLitsoFIOOtchestvo = otchO,

            // === Константы (бизнес-логика) ===
            PostavshchikInformatsii = "",       // например "МСЗ"
            ReshenieTipDokumenta = "",          // тип документа решения
            ReshenieTipDeystviya = "",          // тип действия (назначение/отказ/…)
        };
    }
}