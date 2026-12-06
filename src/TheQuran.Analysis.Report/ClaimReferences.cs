namespace TheQuran.Analysis.Report;

/// <summary>
/// Where each claim comes from: the Quran passage it turns on, or the source it is taken from.
/// </summary>
public static class ClaimReferences
{
    private const string Khalifa = "Khalifa App. 1";
    private const string Site = "Site";
    private const string Pdf = "PDF";
    private const string Qm = "QM";
    private const string Qv = "QV";

    private static readonly Dictionary<string, string> Map = new(StringComparer.Ordinal)
    {
        // ── The 9:128–129 claim ───────────────────────────────────────────
        ["A1"] = "Q 9:127–129 · 74:30 · Khalifa's thesis",

        // ── Khalifa's numbered facts ──────────────────────────────────────
        ["F01"] = $"Q 1:1 · {Khalifa}",
        ["F02"] = $"Q 114 suras · {Khalifa}",
        ["F03"] = $"Q 96:1–5 · {Khalifa}",
        ["F04"] = $"Q 96:1–5 · {Khalifa}",
        ["F05"] = $"Q 96 · {Khalifa}",
        ["F06"] = $"Q 96 · {Khalifa}",
        ["F07"] = $"Q 96 · {Khalifa}",
        ["F08"] = $"Q 110 · {Khalifa}",
        ["F09"] = $"Q 110:1 · {Khalifa}",
        ["F10"] = $"اسم · {Khalifa}",
        ["F11"] = $"الله · {Khalifa}",
        ["F12"] = $"الرحمن · {Khalifa}",
        ["F13"] = $"رحيم · {Khalifa}",
        ["F14"] = "Q 9:1 · 27:30",
        ["F15"] = "Q 9 → 27",
        ["F16"] = $"Q Bismillahs · {Khalifa}",
        ["F17"] = $"Q 73:1–10 · {Khalifa}",
        ["F18"] = "Q 74:30",
        ["F19"] = $"Q 1:1 · {Khalifa}",
        ["F20"] = $"Q 96 · {Khalifa}",
        ["F21"] = $"Q 1:1 · {Khalifa}",
        ["F22"] = "واحد · abjad",
        ["F23a"] = $"Q 42 · {Khalifa}",
        ["F23b"] = $"Q 50 · {Khalifa}",
        ["F23c"] = $"Q 42 + 50 · {Khalifa}",
        ["F24"] = $"Q 68 · {Khalifa}",
        ["F25"] = $"Q 7 + 19 + 38 · {Khalifa}",
        ["F26"] = $"Q 40–46 · {Khalifa}",
        ["F27"] = "Q 42:2 · probe",
        ["F28"] = $"Q 42:2 · {Khalifa}",
        ["F29"] = $"Q 2,3,29,30,31,32 · {Khalifa}",
        ["F30"] = $"Q 10,11,12,14,15 · {Khalifa}",
        ["F31"] = $"Q 13 · {Khalifa}",
        ["F32"] = $"Q 7 · {Khalifa}",
        ["F33"] = $"Q 19 · {Khalifa}",
        ["F34"] = $"Q 19,20,26,27,28 · {Khalifa}",
        ["FX08"] = "Q 1:1",
        ["FX10"] = "Q 96:1–9",
        ["FX14"] = "Q 1:1 · corpus",
        ["FX15"] = "بسم · Q 1:1, 11:41, 27:30",

        // ── Novel findings ────────────────────────────────────────────────
        ["N01"] = "Q 1–114 · structural",
        ["N02"] = "Q 9 · letters",
        ["N03"] = "Q 9:1–127 · letters",
        ["N04"] = "Q 9:128–129 · letters",
        ["N05"] = "Q 107 · letters",
        ["N06"] = "ع · corpus",
        ["N07"] = "ط · corpus",
        ["N08"] = "ا · 29 initialed suras",
        ["N09"] = "ص · 29 initialed suras",
        ["N10"] = "عشر · abjad",
        ["N11"] = "سبعة · abjad",
        ["N12"] = "Q 6 + 109",
        ["N13"] = "Q 7 + 108",
        ["N14"] = "وما · هذا",
        ["N15"] = "ومن · corpus",
        ["N16"] = "وان · corpus",
        ["N17"] = "Q 7 · ر",
        ["N18"] = "Q 41 · ي",
        ["N19"] = "شيء · corpus",
        ["N20"] = "Q 1–9:127 · الله",
        ["N21"] = "بسم · Q 1:1, 11:41, 27:30",
        ["N22"] = "Q 57 · abjad",
        ["N23"] = "Q 87 · abjad",
        ["N24"] = "وهو · corpus",
        ["N25"] = "انزل · corpus",

        // ── Numerical concatenations ──────────────────────────────────────
        ["NC01"] = $"Q 1–114 · concatenation",
        ["NC02"] = $"Q 1–114 · concatenation",
        ["NC03"] = $"Q 1–114 · concatenation",
        ["NC04"] = $"Q 1–114 · concatenation",
        ["NC05"] = $"Q 1–114 · concatenation",
        ["NC06"] = $"Q 1–114 · concatenation",
        ["NC07"] = $"Q 1–114 · concatenation",
        ["NC08"] = $"Q 1–114 · concatenation",
        ["NC09"] = $"Q 1–114 · concatenation",
        ["NC10"] = $"Q 1–114 · concatenation",
        ["NC11"] = $"Q 1–114 · concatenation",
        ["NC12"] = $"Q 1–114 · concatenation",
        ["NC13"] = $"Q 1–114 · concatenation",
        ["NC14"] = $"Q 1–114 · concatenation",
        ["NC15"] = $"Q 1–114 · concatenation",

        // ── Site claims ───────────────────────────────────────────────────
        ["SC01"] = $"{Site} §4.1.2.3",
        ["SC02"] = $"{Site} §4.1.2.4",
        ["SC03"] = $"{Site} §4.1.2.4.1",
        ["SC04"] = $"{Site} Ch. 4 · Q 1",
        ["SC05"] = $"{Site} Ch. 4 · Q 83:20",
        ["SC06"] = $"{Site} Ch. 4 · Q 10:38",

        // ── PDF claims ────────────────────────────────────────────────────
        ["P01"] = $"{Pdf} · Q 1–114",
        ["P02"] = $"{Pdf} · يوم",
        ["P03"] = $"{Pdf} · أيام",
        ["P04"] = $"{Pdf} · شهر",
        ["P05"] = $"{Pdf} · قل / قالوا",
        ["P06"] = $"{Pdf} · Q 98 · البينة",
        ["P07"] = $"{Pdf} · Q 20:1 · ط",
        ["P08"] = $"{Pdf} · Q 1–114",
        ["P09"] = $"{Pdf} · صلاة",
        ["P10"] = $"{Pdf} · صلاة",

        // ── Golden ratio and structure (G) ────────────────────────────────
        ["G01"] = "Q 1–114 · structure · GoldenRatioEngine",
        ["G02"] = "Q 1–114 · structure",
        ["G03"] = "Q 1–114 · structure",
        ["G04"] = "Q 1–114 · structure",
        ["G05"] = "Q 1–114 · structure",
        ["G06"] = "Q 1–114 · probe",
        ["G07"] = $"{Qm} · Q 16:18 · probe",
        ["G08"] = $"{Qm} · Q 1–114",
        ["G09"] = $"{Qm} · Q 1–114",
        ["G10"] = $"{Qm} · Q 1–114",

        // ── Word-count claims (W) ─────────────────────────────────────────
        ["W01"] = $"{Qm} · ملائكة",
        ["W02"] = $"{Qm} · شياطين",
        ["W03"] = $"{Qm} · إيمان",
        ["W04"] = $"{Qm} · كفر",
        ["W05"] = $"{Qm} · حر",
        ["W06"] = $"{Qm} · برد",
        ["W07"] = $"{Qm} · البر",
        ["W08"] = $"{Qm} · البحر",
        ["W09"] = $"{Qm} · حياة",
        ["W10"] = $"{Qm} · موت",
        ["W11"] = $"{Qm} · الدنيا",
        ["W12"] = $"{Qm} · الآخرة",
        ["W13"] = $"{Qm} · نفع",
        ["W14"] = $"{Qm} · فساد",
        ["W15"] = $"{Qv} · آدم",
        ["W16"] = $"{Qv} · عيسى",
        ["W17"] = $"{Qv} · يوم",
    };

    public static string For(string factId) => Map.GetValueOrDefault(factId, "—");
}
