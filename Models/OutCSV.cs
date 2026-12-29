namespace ConvertCSV.Models;

public class OutCSV{
    private readonly string postavshchikInformatsii = "ПоставщикИнформации";
    private readonly string iDPaketa = "ИДПакета";
    private readonly string reshenieIDZapisi = "Решение_ИДЗаписи";
    private readonly string reshenieTipDokumenta = "Решение_ТипДокумента";
    private readonly string resheniePoluchatelSNILS = "Решение_Получатель_СНИЛС";
    private readonly string resheniePoluchatelFIOFamiliya = "Решение_Получатель_ФИО_Фамилия";
    private readonly string resheniePoluchatelFIOImya = "Решение_Получатель_ФИО_Имя";
    private readonly string resheniePoluchatelFIOOtchestvo = "Решение_Получатель_ФИО_Отчество";
    private readonly string resheniePoluchatelDataRozhdeniya = "Решение_Получатель_ДатаРождения";
    private readonly string resheniePoluchatelDataRozhdeniyaOsobayaDen = "Решение_Получатель_ДатаРожденияОсобая_День";
    private readonly string resheniePoluchatelDataRozhdeniyaOsobayaMesyats =
        "Решение_Получатель_ДатаРожденияОсобая_Месяц";
    private readonly string resheniePoluchatelDataRozhdeniyaOsobayaGod = "Решение_Получатель_ДатаРожденияОсобая_Год";
    private readonly string reshenieRekvizityResheniyaNomerResheniya = "Решение_РеквизитыРешения_НомерРешения";
    private readonly string reshenieRekvizityResheniyaDataResheniya = "Решение_РеквизитыРешения_ДатаРешения";
    private readonly string reshenieRekvizityResheniyaTekhnicheskieDataVremya =
        "Решение_РеквизитыРешения_ТехническиеДатаВремя";
    private readonly string reshenieONMSZIdentifikatorONMSZ = "Решение_ОНМСЗ_ИдентификаторОНМСЗ";
    private readonly string reshenieONMSZRekvizityONMSZINN = "Решение_ОНМСЗ_РеквизитыОНМСЗ_ИНН";
    private readonly string reshenieONMSZRekvizityONMSZKPP = "Решение_ОНМСЗ_РеквизитыОНМСЗ_КПП";
    private readonly string reshenieONMSZRekvizityONMSZOGRN = "Решение_ОНМСЗ_РеквизитыОНМСЗ_ОГРН";
    private readonly string reshenieKodMSZ = "Решение_КодМСЗ";
    private readonly string reshenieKodLMSZ = "Решение_КодЛМСЗ";
    private readonly string reshenieTipDeystviya = "Решение_ТипДействия";
    private readonly string reshenieIDMeryETsP = "Решение_ИДМерыЕЦП";
    private readonly string reshenieSvedeniyaONaznacheniiOsnovanieResheniya =
        "Решение_СведенияОНазначении_ОснованиеРешения";
    private readonly string reshenieSvedeniyaONaznacheniiIDZayavleniya = "Решение_СведенияОНазначении_ИДЗаявления";
    private readonly string reshenieSvedeniyaONaznacheniiFormaPredostavleniya =
        "Решение_СведенияОНазначении_ФормаПредоставления";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodichnostPredostavleniya =
        "Решение_СведенияОНазначении_ПериодичностьПредоставления";
    private readonly string reshenieSvedeniyaONaznacheniiIstochnikFinansirovaniya =
        "Решение_СведенияОНазначении_ИсточникФинансирования";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaSummaKolichestvo =
        "Решение_СведенияОНазначении_ПериодыНазначения_СуммаКоличество";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaEdIzmereniya =
        "Решение_СведенияОНазначении_ПериодыНазначения_ЕдИзмерения";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaDataS =
        "Решение_СведенияОНазначении_ПериодыНазначения_ДатаС";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaDataPo =
        "Решение_СведенияОНазначении_ПериодыНазначения_ДатаПо";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaDenezhnyyEkvivalent =
        "Решение_СведенияОНазначении_ПериодыНазначения_ДенежныйЭквивалент";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaPriznakMonetizatsii =
        "Решение_СведенияОНазначении_ПериодыНазначения_ПризнакМонетизации";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaKommentariy =
        "Решение_СведенияОНазначении_ПериодыНазначения_Комментарий";
    private readonly string reshenieSvedeniyaONaznacheniiPeriodyNaznacheniyaSoderzhanie =
        "Решение_СведенияОНазначении_ПериодыНазначения_Содержание";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoSNILS =
        "Решение_СведенияОНазначении_СвязанноеЛицо_СНИЛС";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoFIOFamiliya =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ФИО_Фамилия";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoFIOImya =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ФИО_Имя";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoFIOOtchestvo =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ФИО_Отчество";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoDataRozhdeniya =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ДатаРождения";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoDataRozhdeniyaOsobayaDen =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ДатаРожденияОсобая_День";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoDataRozhdeniyaOsobayaMesyats =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ДатаРожденияОсобая_Месяц";
    private readonly string reshenieSvedeniyaONaznacheniiSvyazannoeLitsoDataRozhdeniyaOsobayaGod =
        "Решение_СведенияОНазначении_СвязанноеЛицо_ДатаРожденияОсобая_Год";
    private readonly string reshenieSvedeniyaONaznacheniiNomerSertifikata =
        "Решение_СведенияОНазначении_НомерСертификата";
    private readonly string reshenieSvedeniyaONaznacheniiIDMery = "Решение_СведенияОНазначении_ИДМеры";
    private readonly string reshenieSvedeniyaONaznacheniiKodRegiona = "Решение_СведенияОНазначении_КодРегиона";
    private readonly string reshenieSvedeniyaONaznacheniiOKTMO = "Решение_СведенияОНазначении_ОКТМО";
    private readonly string reshenieSvedeniyaONaznacheniiLMSZ = "Решение_СведенияОНазначении_ЛМСЗ";
    private readonly string reshenieSvedeniyaONaznacheniiKategoriyaPoluchatelyaLokalnaya =
        "Решение_СведенияОНазначении_КатегорияПолучателяЛокальная";
    private readonly string reshenieSvedeniyaONaznacheniiKodLokalnoyKategorii =
        "Решение_СведенияОНазначении_КодЛокальнойКатегории";
    private readonly string reshenieSvedeniyaONaznacheniiPriznakIstoricheskikhDannykh =
        "Решение_СведенияОНазначении_ПризнакИсторическихДанных";
    private readonly string reshenieSvedeniyaObOtkazePrichinaOtkaza = "Решение_СведенияОбОтказе_ПричинаОтказа";
    private readonly string reshenieSvedeniyaObOtkazeIDZayavleniya = "Решение_СведенияОбОтказе_ИДЗаявления";
    private readonly string reshenieSvedeniyaOPriostPrekrashchIDMery = "Решение_СведенияОПриостПрекращ_ИДМеры";
    private readonly string reshenieSvedeniyaOPriostPrekrashchDataPriostPrekrashch =
        "Решение_СведенияОПриостПрекращ_ДатаПриостПрекращ";
    private readonly string reshenieSvedeniyaOPriostPrekrashchPrichinaPrekrashchPriost =
        "Решение_СведенияОПриостПрекращ_ПричинаПрекращПриост";
    private readonly string reshenieSvedeniyaObAnnulirovaniiIDMery = "Решение_СведенияОбАннулировании_ИДМеры";
    private readonly string reshenieSvedeniyaObAnnulirovaniiPrichinaOtmeny =
        "Решение_СведенияОбАннулировании_ПричинаОтмены";
    private readonly string reshenieSvedeniyaOVozobnovleniiIDMery = "Решение_СведенияОВозобновлении_ИДМеры";
    private readonly string reshenieSvedeniyaOVozobnovleniiDataPriostPrekrashch =
        "Решение_СведенияОВозобновлении_ДатаПриостПрекращ";
    private readonly string reshenieSvedeniyaOVozobnovleniiDataVozobnovleniya =
        "Решение_СведенияОВозобновлении_ДатаВозобновления";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaSummaKolichestvo =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_СуммаКоличество";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaEdIzmereniya =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_ЕдИзмерения";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaDataS =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_ДатаС";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaDataPo =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_ДатаПо";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaDenezhnyyEkvivalent =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_ДенежныйЭквивалент";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaPriznakMonetizatsii =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_ПризнакМонетизации";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaKommentariy =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_Комментарий";
    private readonly string reshenieSvedeniyaOVozobnovleniiPeriodyRazmerNaznacheniyaSoderzhanie =
        "Решение_СведенияОВозобновлении_ПериодыРазмерНазначения_Содержание";
    private readonly string reshenieSvedeniyaObIndeksatsiiIDMery = "Решение_СведенияОбИндексации_ИДМеры";
    private readonly string reshenieSvedeniyaObIndeksatsiiPeriodyIRazmerSummaKolichestvo =
        "Решение_СведенияОбИндексации_ПериодыИРазмер_СуммаКоличество";
    private readonly string reshenieSvedeniyaObIndeksatsiiPeriodyIRazmerEdIzmereniya =
        "Решение_СведенияОбИндексации_ПериодыИРазмер_ЕдИзмерения";
    private readonly string reshenieSvedeniyaObIndeksatsiiPeriodyIRazmerDataS =
        "Решение_СведенияОбИндексации_ПериодыИРазмер_ДатаС";
    private readonly string reshenieSvedeniyaObIndeksatsiiPeriodyIRazmerDataPo =
        "Решение_СведенияОбИндексации_ПериодыИРазмер_ДатаПо";
    private readonly string reshenieSvedeniyaObIzmeneniiIDMery = "Решение_СведенияОбИзменении_ИДМеры";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaSummaKolichestvo =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_СуммаКоличество";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaEdIzmereniya =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_ЕдИзмерения";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaDataS =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_ДатаС";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaDataPo =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_ДатаПо";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaDenezhnyyEkvivalent =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_ДенежныйЭквивалент";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaPriznakMonetizatsii =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_ПризнакМонетизации";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaKommentariy =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_Комментарий";
    private readonly string reshenieSvedeniyaObIzmeneniiPeriodyRazmerNaznacheniyaSoderzhanie =
        "Решение_СведенияОбИзменении_ПериодыРазмерНазначения_Содержание";
    private readonly string reshenieSvedeniyaObIzmeneniiOshibochnyePeriodyIRazmeryDataS =
        "Решение_СведенияОбИзменении_ОшибочныеПериодыИРазмеры_ДатаС";
    private readonly string reshenieSvedeniyaObIzmeneniiOshibochnyePeriodyIRazmeryDataPo =
        "Решение_СведенияОбИзменении_ОшибочныеПериодыИРазмеры_ДатаПо";
    private readonly string reshenieSvedeniyaOProdleniiIDMery = "Решение_СведенияОПродлении_ИДМеры";
    private readonly string reshenieSvedeniyaOProdleniiDataPo = "Решение_СведенияОПродлении_ДатаПо";
    private readonly string reshenieSvedeniyaOProdleniiPriznakBessrochnogoPerioda =
        "Решение_СведенияОПродлении_ПризнакБессрочногоПериода";
    private readonly string reshenieSvedeniyaObOtsutstviiResheniyaBezResheniya =
        "Решение_СведенияОбОтсутствииРешения_БезРешения";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataDataNachalaDeystviyaES =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ДатаНачалаДействияЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataDataOkonchaniyaDeystviyaES =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ДатаОкончанияДействияЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataNomerKartyMIR =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_НомерКартыМИР";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataTipCertifikata =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ТипCертификата";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataKodProgrammyES =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_КодПрограммыЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataKodByudzhetnoyKlassifikatsii =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_КодБюджетнойКлассификации";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataNomerLitsevogoSchetaONMSZ =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_НомерЛицевогоСчетаОНМСЗ";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataPredelnyyRazmerOplatyES =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ПредельныйРазмерОплатыЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataPredelnoeKolichestvoTRU =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ПредельноеКоличествоТРУ";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataPerechenTRUKodTRU =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ПереченьТРУ_КодТРУ";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataPerechenTRUPredelnayaStoimostEdTRU =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ПереченьТРУ_ПредельнаяСтоимостьЕдТРУ";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhVypuskSertifikataPerechenTRUKolichestvoEdTRU =
        "Решение_СведенияОбЭлектронныхСертификатах_ВыпускСертификата_ПереченьТРУ_КоличествоЕдТРУ";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhBlokirovkaSertifikataRegNomerES =
        "Решение_СведенияОбЭлектронныхСертификатах_БлокировкаСертификата_РегНомерЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhBlokirovkaSertifikataPrichinaBlokirovkiES =
        "Решение_СведенияОбЭлектронныхСертификатах_БлокировкаСертификата_ПричинаБлокировкиЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhIzmenenieSertifikataRegNomerES =
        "Решение_СведенияОбЭлектронныхСертификатах_ИзменениеСертификата_РегНомерЭС";
    private readonly string reshenieSvedeniyaObElektronnykhSertifikatakhIzmenenieSertifikataNomerKartyMIR =
        "Решение_СведенияОбЭлектронныхСертификатах_ИзменениеСертификата_НомерКартыМИР";
    private readonly string kolichestvoZapisey = "КоличествоЗаписей";
}