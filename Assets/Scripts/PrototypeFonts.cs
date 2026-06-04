using System;
using UnityEngine;

public static class PrototypeFonts
{
    private static Font chineseFont;

    public static Font Chinese
    {
        get
        {
            if (chineseFont == null)
            {
                chineseFont = CreateChineseFont();
            }

            return chineseFont;
        }
    }

    private static Font CreateChineseFont()
    {
        string[] preferredFonts =
        {
            "Microsoft YaHei",
            "Microsoft YaHei UI",
            "Noto Sans CJK SC",
            "Source Han Sans SC",
            "Droid Sans Fallback",
            "SimHei",
            "Arial Unicode MS",
            "Arial"
        };

        string[] installedFonts = Font.GetOSInstalledFontNames();
        for (int i = 0; i < preferredFonts.Length; i++)
        {
            for (int j = 0; j < installedFonts.Length; j++)
            {
                if (string.Equals(preferredFonts[i], installedFonts[j], StringComparison.OrdinalIgnoreCase))
                {
                    return Font.CreateDynamicFontFromOSFont(installedFonts[j], 32);
                }
            }
        }

        try
        {
            return Font.CreateDynamicFontFromOSFont(preferredFonts, 32);
        }
        catch
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
    }
}
