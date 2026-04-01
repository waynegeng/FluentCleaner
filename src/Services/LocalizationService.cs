namespace FluentCleaner.Services;

public static class LocalizationService
{
    public static int LanguageIndex { get; private set; } = 0; // 0: zh-CN, 1: en-US

    public static bool IsEnglish => LanguageIndex == 1;

    public static void ApplyFromSettings(AppSettings settings)
    {
        LanguageIndex = settings.Language is 1 ? 1 : 0;
    }

    public static string T(string zh, string en) => IsEnglish ? en : zh;
}

