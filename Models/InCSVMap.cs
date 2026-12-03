using ConvertCSV.Models;
using CsvHelper.Configuration;

public partial class InCSVMap: ClassMap<InCSVRow>
{
    public InCSVMap()
    {
        Map(m => m.VneshniyUuidPaketa).Name("Внешний UUID пакета");
        Map(m => m.VneshniyUuidFakta).Name("Внешний UUID факта назначения");
        Map(m => m.FioPoluchatelya).Name("ФИО получателя МСЗ(П)");
        Map(m => m.SnilsPoluchatelya).Name("СНИЛС получателя МСЗ(П)");
        Map(m => m.KodLmsz).Name("Код ЛМСЗ");
        Map(m => m.DataResheniya).Name("Дата решения");
        Map(m => m.DataNachala).Name("Дата начала");
        Map(m => m.DataOkonchaniya).Name("Дата окончания");
        Map(m => m.RazmerNaznacheniya).Name("Размер назначения");
        Map(m => m.SummaEkvivalent).Name("Сумма-эквивалент");
        Map(m => m.FioLitsaOsnovaniya).Name("ФИО лица-основания");
        Map(m => m.SnilsLitsaOsnovaniya).Name("СНИЛС лица-основания");
        Map(m => m.DataZagruzki).Name("Дата загрузки");
    }
}