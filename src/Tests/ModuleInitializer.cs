public static class ModuleInitializer
{
    #region enable

    [ModuleInitializer]
    public static void Init()
    {
        VerifierSettings.UseSsimForPng();
        VerifyQuestPdf.Initialize();
    }

    #endregion

    [ModuleInitializer]
    public static void InitOther()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        QuestPDF.Settings.License = LicenseType.Community;
        VerifierSettings.InitializePlugins();
    }
}
