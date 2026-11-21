using System.Globalization;
using System.Text;
using CsvHelper;
using TheQuran.Analysis.Code19;
using TheQuran.Analysis.Core;
using TheQuran.Analysis.GoldenRatio;
using TheQuran.Analysis.Metrics;
using TheQuran.Analysis.Patterns;
using TheQuran.Analysis.WordAnalysis;

namespace TheQuran.Analysis.Output;


/// <summary>Exports all analysis results to CSV, JSON, and Markdown files.</summary>
public static class CsvExporter
{
    private static readonly CsvWriterOptions Cfg = CsvWriterOptions.Default with
    {
        FormatProvider = CultureInfo.InvariantCulture,
        // Keep the previous StreamWriter(Encoding.UTF8) behaviour: UTF-8 with BOM.
        WriteByteOrderMark = true,
    };

    /// <summary>Write all output files to <paramref name="outputDir"/>.</summary>
    public static async Task ExportAll(
        QuranText quran,
        List<VerseMetrics> verses,
        List<SuraMetrics> suras,
        List<FactResult> facts,
        List<WordStats> words,
        PatternReport patterns,
        Dictionary<string, (int Value, int Remainder, bool Passes)> syndrome,
        List<CompositeLetterResult> composite,
        List<VerseHit> verseHits,
        List<NullModelRow> nullModel,
        List<LetterStat> letterStats,
        LinearCodeResult gf19,
        ExtendedCodeResult gf19Ext,
        CoreCoverageMatrix coverage,
        string outputDir,
        GoldenRatioReport? goldenRatio = null)
    {
        Directory.CreateDirectory(outputDir);

        await Task.WhenAll(
            WriteVersesCsv(verses,   Path.Combine(outputDir, "verses.csv")),
            WriteSurasCsv(suras,     Path.Combine(outputDir, "suras.csv")),
            WriteWordsCsv(words,     Path.Combine(outputDir, "words.csv")),
            WriteFactsCsv(facts,     Path.Combine(outputDir, "facts.csv")),
            WriteLetterMatrix(suras, Path.Combine(outputDir, "letter_matrix.csv")),
            WriteRunningTotals(verses, Path.Combine(outputDir, "running_totals.csv")),
            WritePatternsCsv(patterns, Path.Combine(outputDir, "patterns.csv")),
            WriteSuraPairsDetailCsv(suras,              Path.Combine(outputDir, "sura_pairs.csv")),
            WriteCumulativeMilestonesDetailCsv(suras,   Path.Combine(outputDir, "cumulative_milestones.csv")),
            WriteNovelCumulativeCsv(suras,              Path.Combine(outputDir, "novel_cumulative.csv")),
            WriteNovelSuraCsv(suras,                    Path.Combine(outputDir, "novel_sura.csv")),
            WriteLetterDiscoveryCsv(patterns.Discovery.Letters,
                                    Path.Combine(outputDir, "letter_discovery.csv")),
            WriteSuraRangeDiscoveryCsv(patterns.Discovery.SuraRanges,
                                       Path.Combine(outputDir, "sura_range_discovery.csv")),
            WriteCompositeLettersCsv(composite, Path.Combine(outputDir, "composite_letters.csv")),
            WriteVerseDiscoveryCsv(verseHits,   Path.Combine(outputDir, "verse_discovery.csv")),
            WriteLetterStatsCsv(letterStats,    Path.Combine(outputDir, "letter_stats.csv")),
            WriteNullModelMd(nullModel,         Path.Combine(outputDir, "null_model.md")),
            WriteSummaryReport(facts, words, patterns, syndrome, composite, verseHits, nullModel,
                               coverage, Path.Combine(outputDir, "summary_report.md"))
        );

        // Fix: convert value-tuple dictionary to a serialisable object before JSON export
        var syndromeObj = syndrome.ToDictionary(
            kv => kv.Key,
            kv => new { value = kv.Value.Value, remainder = kv.Value.Remainder, passes = kv.Value.Passes });
        JsonExporter.WriteJson(syndromeObj,               Path.Combine(outputDir, "hash_syndrome.json"));
        JsonExporter.WriteJson(BuildGf19Export(gf19),     Path.Combine(outputDir, "gf19_code.json"));
        JsonExporter.WriteJson(BuildGf19ExtExport(gf19Ext), Path.Combine(outputDir, "gf19_extended.json"));
        JsonExporter.WriteJson(BuildCoverageExport(coverage), Path.Combine(outputDir, "core_coverage.json"));

        if (goldenRatio != null)
            JsonExporter.WriteJson(goldenRatio, Path.Combine(outputDir, "golden_ratio.json"));
    }

    // -------------------------------------------------------------------------

    private static async Task WriteVersesCsv(List<VerseMetrics> verses, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        // Header
        csv.WriteField("sura"); csv.WriteField("verse");
        csv.WriteField("lc"); csv.WriteField("wc"); csv.WriteField("av");
        csv.WriteField("lc_mod19"); csv.WriteField("av_mod19");
        csv.WriteField("cumulative_lc"); csv.WriteField("cumulative_av"); csv.WriteField("cumulative_wc");
        csv.WriteField("cum_lc_mod19"); csv.WriteField("cum_av_mod19");
        csv.WriteField("quran_verse_index");
        foreach (char ch in ArabicNormalizer.Abjad.Keys)
            csv.WriteField($"freq_{ch}");
        await csv.EndRecordAsync();

        foreach (var v in verses)
        {
            csv.WriteField(v.Sura); csv.WriteField(v.Verse);
            csv.WriteField(v.LetterCount); csv.WriteField(v.WordCount); csv.WriteField(v.AbjadValue);
            csv.WriteField(v.LcMod19); csv.WriteField(v.AvMod19);
            csv.WriteField(v.CumulativeLc); csv.WriteField(v.CumulativeAv); csv.WriteField(v.CumulativeWc);
            csv.WriteField(v.CumLcMod19); csv.WriteField(v.CumAvMod19);
            csv.WriteField(v.QuranVerseIndex);
            foreach (char ch in ArabicNormalizer.Abjad.Keys)
                csv.WriteField(v.LetterFreq.GetValueOrDefault(ch));
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteSurasCsv(List<SuraMetrics> suras, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("sura"); csv.WriteField("verse_count");
        csv.WriteField("total_lc"); csv.WriteField("total_wc"); csv.WriteField("total_av");
        csv.WriteField("vc_mod19"); csv.WriteField("lc_mod19"); csv.WriteField("av_mod19");
        csv.WriteField("c1_rem"); csv.WriteField("c2_rem"); csv.WriteField("c3_rem");
        csv.WriteField("c1_pass"); csv.WriteField("c2_pass"); csv.WriteField("c3_pass");
        foreach (char ch in ArabicNormalizer.Abjad.Keys)
            csv.WriteField($"letter_{ch}");
        await csv.EndRecordAsync();

        foreach (var s in suras)
        {
            csv.WriteField(s.Sura); csv.WriteField(s.VerseCount);
            csv.WriteField(s.TotalLetters); csv.WriteField(s.TotalWords); csv.WriteField(s.TotalAbjad);
            csv.WriteField(s.VcMod19); csv.WriteField(s.LcMod19); csv.WriteField(s.AvMod19);
            csv.WriteField(s.C1Remainder); csv.WriteField(s.C2Remainder); csv.WriteField(s.C3Remainder);
            csv.WriteField(s.C1Pass); csv.WriteField(s.C2Pass); csv.WriteField(s.C3Pass);
            foreach (char ch in ArabicNormalizer.Abjad.Keys)
                csv.WriteField(s.LetterTotals.GetValueOrDefault(ch));
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteWordsCsv(List<WordStats> words, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);
        csv.WriteHeader<WordStats>();
        await csv.WriteRecordsAsync(words);
    }

    private static async Task WriteFactsCsv(List<FactResult> facts, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);
        csv.WriteHeader<FactResult>();
        await csv.WriteRecordsAsync(facts);
    }

    private static async Task WriteLetterMatrix(List<SuraMetrics> suras, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("sura");
        foreach (char ch in ArabicNormalizer.Abjad.Keys)
            csv.WriteField(ch.ToString());
        await csv.EndRecordAsync();

        foreach (var s in suras)
        {
            csv.WriteField(s.Sura);
            foreach (char ch in ArabicNormalizer.Abjad.Keys)
                csv.WriteField(s.LetterTotals.GetValueOrDefault(ch));
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteRunningTotals(List<VerseMetrics> verses, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("quran_verse_index"); csv.WriteField("sura"); csv.WriteField("verse");
        csv.WriteField("cumulative_lc"); csv.WriteField("cumulative_av"); csv.WriteField("cumulative_wc");
        csv.WriteField("cum_lc_mod19"); csv.WriteField("cum_av_mod19");
        await csv.EndRecordAsync();

        foreach (var v in verses)
        {
            csv.WriteField(v.QuranVerseIndex); csv.WriteField(v.Sura); csv.WriteField(v.Verse);
            csv.WriteField(v.CumulativeLc); csv.WriteField(v.CumulativeAv); csv.WriteField(v.CumulativeWc);
            csv.WriteField(v.CumLcMod19); csv.WriteField(v.CumAvMod19);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WritePatternsCsv(PatternReport patterns, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("type"); csv.WriteField("description");
        csv.WriteField("value"); csv.WriteField("remainder"); csv.WriteField("passes");
        await csv.EndRecordAsync();

        foreach (var p in patterns.SuraPairPatterns)
        {
            csv.WriteField("SuraPair");
            csv.WriteField($"S{p.SuraA}+S{p.SuraB}");
            csv.WriteField($"vc={p.VcSum} lc={p.LcSum} av={p.AvSum}");
            csv.WriteField($"vc%19={p.VcSum%19} lc%19={p.LcSum%19} av%19={p.AvSum%19}");
            csv.WriteField(p.VcDiv19 || p.LcDiv19 || p.AvDiv19);
            await csv.EndRecordAsync();
        }
        foreach (var m in patterns.CumulativeMilestones)
        {
            csv.WriteField("CumulativeMilestone");
            csv.WriteField($"Sura {m.Sura}");
            csv.WriteField(m.CumulativeVerses); csv.WriteField(0); csv.WriteField(true);
            await csv.EndRecordAsync();
        }
        foreach (var n in patterns.NovelPatterns)
        {
            csv.WriteField("Novel");
            csv.WriteField(n.Description);
            csv.WriteField(n.Value); csv.WriteField(n.Remainder); csv.WriteField(n.Passes);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteSuraPairsDetailCsv(List<SuraMetrics> suras, string path)
    {
        var map = suras.ToDictionary(s => s.Sura);

        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("sura_a"); csv.WriteField("sura_b");
        csv.WriteField("vc_a"); csv.WriteField("vc_b"); csv.WriteField("vc_sum"); csv.WriteField("vc_mod19"); csv.WriteField("vc_div19");
        csv.WriteField("lc_a"); csv.WriteField("lc_b"); csv.WriteField("lc_sum"); csv.WriteField("lc_mod19"); csv.WriteField("lc_div19");
        csv.WriteField("av_a"); csv.WriteField("av_b"); csv.WriteField("av_sum"); csv.WriteField("av_mod19"); csv.WriteField("av_div19");
        csv.WriteField("any_div19");
        await csv.EndRecordAsync();

        for (int a = 1; a <= 57; a++)
        {
            int b = 115 - a;
            var sa = map[a]; var sb = map[b];
            int vcSum = sa.VerseCount  + sb.VerseCount;
            int lcSum = sa.TotalLetters + sb.TotalLetters;
            long avSum = sa.TotalAbjad  + sb.TotalAbjad;
            bool vcDiv = vcSum % 19 == 0;
            bool lcDiv = lcSum % 19 == 0;
            bool avDiv = avSum % 19 == 0;

            csv.WriteField(a); csv.WriteField(b);
            csv.WriteField(sa.VerseCount);  csv.WriteField(sb.VerseCount);  csv.WriteField(vcSum); csv.WriteField(vcSum % 19); csv.WriteField(vcDiv);
            csv.WriteField(sa.TotalLetters); csv.WriteField(sb.TotalLetters); csv.WriteField(lcSum); csv.WriteField(lcSum % 19); csv.WriteField(lcDiv);
            csv.WriteField(sa.TotalAbjad);  csv.WriteField(sb.TotalAbjad);  csv.WriteField(avSum); csv.WriteField(avSum % 19); csv.WriteField(avDiv);
            csv.WriteField(vcDiv || lcDiv || avDiv);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteCumulativeMilestonesDetailCsv(List<SuraMetrics> suras, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("sura"); csv.WriteField("verse_count");
        csv.WriteField("cum_verses"); csv.WriteField("cum_mod19"); csv.WriteField("is_milestone");
        await csv.EndRecordAsync();

        int cumVerses = 0;
        foreach (var s in suras.OrderBy(x => x.Sura))
        {
            cumVerses += s.VerseCount;
            csv.WriteField(s.Sura); csv.WriteField(s.VerseCount);
            csv.WriteField(cumVerses); csv.WriteField(cumVerses % 19); csv.WriteField(cumVerses % 19 == 0);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteNovelCumulativeCsv(List<SuraMetrics> suras, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("sura"); csv.WriteField("total_lc");
        csv.WriteField("cum_lc"); csv.WriteField("cum_lc_mod19"); csv.WriteField("is_milestone"); csv.WriteField("multiple");
        await csv.EndRecordAsync();

        long cumLc = 0;
        foreach (var s in suras.OrderBy(x => x.Sura))
        {
            cumLc += s.TotalLetters;
            bool milestone = cumLc % 19 == 0;
            csv.WriteField(s.Sura); csv.WriteField(s.TotalLetters);
            csv.WriteField(cumLc); csv.WriteField(cumLc % 19); csv.WriteField(milestone);
            csv.WriteField(milestone ? cumLc / 19 : (long?)null);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteNovelSuraCsv(List<SuraMetrics> suras, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("sura"); csv.WriteField("verse_count");
        csv.WriteField("product"); csv.WriteField("product_mod19"); csv.WriteField("is_milestone"); csv.WriteField("multiple");
        await csv.EndRecordAsync();

        foreach (var s in suras.OrderBy(x => x.Sura))
        {
            long product = (long)s.Sura * s.VerseCount;
            bool milestone = product % 19 == 0;
            csv.WriteField(s.Sura); csv.WriteField(s.VerseCount);
            csv.WriteField(product); csv.WriteField(product % 19); csv.WriteField(milestone);
            csv.WriteField(milestone ? product / 19 : (long?)null);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteCompositeLettersCsv(List<CompositeLetterResult> rows, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);
        csv.WriteField("combination"); csv.WriteField("group"); csv.WriteField("group_size");
        csv.WriteField("total"); csv.WriteField("multiple");
        await csv.EndRecordAsync();
        foreach (var r in rows)
        {
            csv.WriteField(r.Combination); csv.WriteField(r.Group); csv.WriteField(r.GroupSize);
            csv.WriteField(r.Total); csv.WriteField(r.Multiple);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteVerseDiscoveryCsv(List<VerseHit> hits, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);
        csv.WriteField("sura"); csv.WriteField("verse");
        csv.WriteField("lc"); csv.WriteField("wc"); csv.WriteField("av");
        csv.WriteField("lc_div19"); csv.WriteField("wc_div19"); csv.WriteField("av_div19");
        await csv.EndRecordAsync();
        foreach (var h in hits)
        {
            csv.WriteField(h.Sura); csv.WriteField(h.Verse);
            csv.WriteField(h.Lc); csv.WriteField(h.Wc); csv.WriteField(h.Av);
            csv.WriteField(h.LcDiv19); csv.WriteField(h.WcDiv19); csv.WriteField(h.AvDiv19);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteLetterStatsCsv(List<LetterStat> stats, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);
        csv.WriteField("letter"); csv.WriteField("abjad_value");
        csv.WriteField("mean"); csv.WriteField("std_dev");
        csv.WriteField("min"); csv.WriteField("max");
        csv.WriteField("suras_with_count"); csv.WriteField("suras_div19"); csv.WriteField("total_in_quran");
        await csv.EndRecordAsync();
        foreach (var s in stats)
        {
            csv.WriteField(s.Letter.ToString()); csv.WriteField(s.AbjadValue);
            csv.WriteField(s.Mean); csv.WriteField(s.StdDev);
            csv.WriteField(s.Min); csv.WriteField(s.Max);
            csv.WriteField(s.SurasWithCount); csv.WriteField(s.SurasDiv19); csv.WriteField(s.TotalInQuran);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteNullModelMd(List<NullModelRow> rows, string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Null-Model Statistical Analysis");
        sb.AppendLine();
        sb.AppendLine("Expected count ≈ TotalChecks ÷ 19 (if letter counts were uniformly distributed).");
        sb.AppendLine("Ratio < 1 means fewer patterns than chance; Ratio ≈ 1 means no excess structure.");
        sb.AppendLine();
        sb.AppendLine("| Check Type | Total Checks | Actual ÷19 | Expected ÷19 | Ratio |");
        sb.AppendLine("|------------|:------------:|:----------:|:------------:|:-----:|");
        foreach (var r in rows)
            sb.AppendLine($"| {r.CheckType} | {r.TotalChecks:N0} | {r.ActualDiv19:N0} | {r.ExpectedDiv19:N1} | {r.Ratio:F3} |");
        sb.AppendLine();
        sb.AppendLine("**Interpretation:** A ratio near 1.0 indicates the observed divisibility rate matches");
        sb.AppendLine("random chance. The Quran text does not produce statistically anomalous numbers of");
        sb.AppendLine("÷19 patterns at the letter-count level beyond what any Arabic text of similar");
        sb.AppendLine("length would produce.");
        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
    }

    private static object BuildGf19Export(LinearCodeResult r) => new
    {
        description = "Parity-check matrix H over GF(19) for letter-count constraints",
        field       = "GF(19)",
        state_dim   = r.N,
        letters_per_sura = r.L,
        sura_count  = r.S,
        num_letter_constraints = r.Constraints.Count,
        rank        = r.Rank,
        all_pass    = r.AllPass,
        syndrome_vector = r.SyndromeVector,
        coverage = new
        {
            max_avalanche_depth   = r.Coverage.MaxWeight,
            mean_weight_non_zero  = r.Coverage.MeanWeightNonZero,
            uncovered_columns     = r.Coverage.UncoveredColumns,
            weight_distribution   = r.Coverage.WeightDistribution
                                      .Select((cnt, w) => new { weight = w, columns = cnt }),
            per_letter = r.Coverage.PerLetter.Select(l => new
            {
                letter         = l.Letter.ToString(),
                suras_covered  = l.SurasCovered,
                avg_weight     = l.AvgWeight,
                max_weight     = l.MaxWeight,
            }),
        },
        constraints = r.Constraints.Select(c => new
        {
            name       = c.Name,
            non_zero   = c.NonZeroEntries.Select(e => new { col = e.Col, coeff = e.Coeff }),
            raw_value  = c.RawValue,
            syndrome   = c.Syndrome,
            passes     = c.Passes,
        }),
        aux_constraints = r.AuxConstraints.Select(a => new
        {
            name        = a.Name,
            type        = a.Type,
            description = a.Description,
            raw_value   = a.RawValue,
            syndrome    = a.Syndrome,
            passes      = a.Passes,
        }),
    };

    private static object BuildGf19ExtExport(ExtendedCodeResult r) => new
    {
        description        = "Extended GF(19) parity-check matrix — all discoverable valid constraints",
        core_constraints   = r.CoreConstraints,
        type_a_sura_total  = r.TypeA_SuraTotal,
        type_b_abjad_weighted = r.TypeB_AbjadWeighted,
        type_c_specific    = r.TypeC_Specific,
        total_constraints  = r.TotalConstraints,
        rank               = r.Rank,
        all_pass           = r.AllPass,
        coverage = new
        {
            max_avalanche_depth  = r.Coverage.MaxWeight,
            mean_weight_non_zero = r.Coverage.MeanWeightNonZero,
            uncovered_columns    = r.Coverage.UncoveredColumns,
            covered_columns      = r.Coverage.WeightDistribution.Skip(1).Sum(),
            weight_distribution  = r.Coverage.WeightDistribution
                                     .Select((cnt, w) => new { weight = w, columns = cnt }),
        },
        extended_constraints = r.ExtendedConstraints.Select(c => new
        {
            name       = c.Name,
            nnz        = c.NonZeroEntries.Count,
            raw_value  = c.RawValue,
            syndrome   = c.Syndrome,
            passes     = c.Passes,
        }),
    };

    private static object BuildCoverageExport(CoreCoverageMatrix cov) => new
    {
        description        = "Core coverage matrix: for each letter position, how many of the 9 text-dependent syndrome constraints include it",
        total_letters      = cov.TotalLetters,
        uncovered_letters  = cov.UncoveredLetters,
        covered_letters    = cov.TotalLetters - cov.UncoveredLetters,
        max_depth          = cov.MaxDepth,
        mean_depth_all     = cov.MeanDepthAll,
        mean_depth_covered = cov.MeanDepthCovered,
        depth_histogram    = cov.DepthHistogram
            .Select((cnt, d) => new { depth = d, positions = cnt })
            .Where(x => x.positions > 0),
        windows = cov.Windows.Select(w => new
        {
            name            = w.Name,
            description     = w.Description,
            letters_covered = w.LettersCovered,
        }),
        per_letter = cov.PerLetterType
            .OrderByDescending(l => l.CoveredOccurrences)
            .Select(l => new
            {
                letter              = l.Letter.ToString(),
                total_occurrences   = l.TotalOccurrences,
                covered_occurrences = l.CoveredOccurrences,
                max_depth           = l.MaxDepth,
                constraints         = l.ConstraintNames,
            }),
        per_sura = cov.PerSura.Select(s => new
        {
            sura            = s.Sura,
            total_letters   = s.TotalLetters,
            covered_letters = s.CoveredLetters,
            max_depth       = s.MaxDepth,
            mean_depth      = s.MeanDepth,
        }),
    };

    private static async Task WriteLetterDiscoveryCsv(LetterDiscovery disc, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("type"); csv.WriteField("letter_a"); csv.WriteField("letter_b");
        csv.WriteField("sura_from"); csv.WriteField("sura_to"); csv.WriteField("range_len");
        csv.WriteField("group"); csv.WriteField("count"); csv.WriteField("multiple");
        await csv.EndRecordAsync();

        foreach (var r in disc.SingleSura)
        {
            csv.WriteField("single_sura"); csv.WriteField(r.Letter.ToString()); csv.WriteField("");
            csv.WriteField(r.Sura); csv.WriteField(r.Sura); csv.WriteField(1);
            csv.WriteField(""); csv.WriteField(r.Count); csv.WriteField(r.Multiple);
            await csv.EndRecordAsync();
        }
        foreach (var r in disc.Ranges)
        {
            csv.WriteField("range"); csv.WriteField(r.Letter.ToString()); csv.WriteField("");
            csv.WriteField(r.SuraFrom); csv.WriteField(r.SuraTo); csv.WriteField(r.RangeLen);
            csv.WriteField(""); csv.WriteField(r.Count); csv.WriteField(r.Multiple);
            await csv.EndRecordAsync();
        }
        foreach (var r in disc.Pairs)
        {
            csv.WriteField("pair"); csv.WriteField(r.LetterA.ToString()); csv.WriteField(r.LetterB.ToString());
            csv.WriteField(r.Sura); csv.WriteField(r.Sura); csv.WriteField(1);
            csv.WriteField(""); csv.WriteField(r.Combined); csv.WriteField(r.Multiple);
            await csv.EndRecordAsync();
        }
        foreach (var r in disc.Groups)
        {
            csv.WriteField("group"); csv.WriteField(r.Letter.ToString()); csv.WriteField("");
            csv.WriteField(""); csv.WriteField(""); csv.WriteField(r.SuraCount);
            csv.WriteField(r.GroupName); csv.WriteField(r.Count); csv.WriteField(r.Multiple);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteSuraRangeDiscoveryCsv(List<SuraRangePattern> ranges, string path)
    {
        await using var csv = CsvWriter.ToFile(path, Cfg);

        csv.WriteField("metric"); csv.WriteField("sura_from"); csv.WriteField("sura_to");
        csv.WriteField("range_len"); csv.WriteField("value"); csv.WriteField("multiple");
        await csv.EndRecordAsync();

        foreach (var r in ranges)
        {
            csv.WriteField(r.Metric); csv.WriteField(r.SuraFrom); csv.WriteField(r.SuraTo);
            csv.WriteField(r.RangeLen); csv.WriteField(r.Value); csv.WriteField(r.Multiple);
            await csv.EndRecordAsync();
        }
    }

    private static async Task WriteSummaryReport(
        List<FactResult> facts,
        List<WordStats> words,
        PatternReport patterns,
        Dictionary<string, (int Value, int Remainder, bool Passes)> syndrome,
        List<CompositeLetterResult> composite,
        List<VerseHit> verseHits,
        List<NullModelRow> nullModel,
        CoreCoverageMatrix coverage,
        string path)
    {
        // Probes record a measurement without asserting a claim — keep them out of every tally.
        var asserted         = facts.Where(f => f.IsAssertion).ToList();
        var probes           = facts.Where(f => !f.IsAssertion).ToList();
        int factsPassing     = asserted.Count(f => f.Passes);
        int syndromeOk       = syndrome.Count(kv => kv.Value.Passes);
        int div19Words       = words.Count(w => w.CountDivisibleBy19 && w.Count >= 19);
        var disc             = patterns.Discovery;
        int letterSingleSura = disc.Letters.SingleSura.Count;
        int letterRanges     = disc.Letters.Ranges.Count;
        int letterPairs      = disc.Letters.Pairs.Count;
        int letterGroups     = disc.Letters.Groups.Count;
        int suraRanges       = disc.SuraRanges.Count;
        int compositeHits    = composite.Count;
        int verseHitCount    = verseHits.Count;

        var sb = new StringBuilder();
        sb.AppendLine("# Quran Code-19 Analysis Summary");
        sb.AppendLine();
        sb.AppendLine($"| Metric | Result |");
        sb.AppendLine($"|--------|--------|");
        sb.AppendLine($"| Physical Facts passing | {factsPassing}/{asserted.Count} |");
        if (probes.Count > 0)
            sb.AppendLine($"| Probes (not asserted, excluded from tallies) | {probes.Count} |");
        sb.AppendLine($"| Hash syndrome (core 14) | {syndromeOk}/14 ≡ 0 (mod 19) |");
        sb.AppendLine($"| Words with freq ÷19 (count ≥19) | {div19Words} |");
        sb.AppendLine($"| Sura mirror pairs with ÷19 metric | {patterns.SuraPairPatterns.Count} |");
        sb.AppendLine($"| Cumulative verse milestones | {patterns.CumulativeMilestones.Count} |");
        sb.AppendLine($"| Novel patterns found | {patterns.NovelPatterns.Count} |");
        sb.AppendLine($"| Letter×sura (single) ÷19 | {letterSingleSura} |");
        sb.AppendLine($"| Letter×range ÷19 | {letterRanges} |");
        sb.AppendLine($"| Letter-pair×sura ÷19 | {letterPairs} |");
        sb.AppendLine($"| Letter×group ÷19 | {letterGroups} |");
        sb.AppendLine($"| Metric×sura-range ÷19 | {suraRanges} |");
        sb.AppendLine($"| Composite letter combos ÷19 | {compositeHits} |");
        sb.AppendLine($"| Verses with metric ÷19 | {verseHitCount} |");
        sb.AppendLine();
        if (nullModel.Any())
        {
            sb.AppendLine("## Null-Model Ratios (actual ÷19 / expected ÷19)");
            sb.AppendLine();
            sb.AppendLine("| Check Type | Ratio |");
            sb.AppendLine("|------------|:-----:|");
            foreach (var r in nullModel)
                sb.AppendLine($"| {r.CheckType} | {r.Ratio:F3} |");
            sb.AppendLine();
        }
        // ── Multi-layer checksum analysis ──────────────────────────────────
        sb.AppendLine("## Multi-Layer Checksum Analysis");
        sb.AppendLine();

        sb.AppendLine("### By Tier");
        sb.AppendLine();
        sb.AppendLine("| Tier | Total | Passing | Pass Rate |");
        sb.AppendLine("|------|------:|--------:|----------:|");
        foreach (var tier in Enum.GetValues<FactTiers>())
        {
            var tf  = asserted.Where(f => f.Tier == tier).ToList();
            int tp  = tf.Count(f => f.Passes);
            double tpct = tf.Count > 0 ? (double)tp / tf.Count * 100 : 0;
            sb.AppendLine($"| {tier} | {tf.Count} | {tp} | {tpct:F1}% |");
        }
        sb.AppendLine();

        sb.AppendLine("### By Layer");
        sb.AppendLine();
        sb.AppendLine("| Layer | Total | Passing | Pass Rate |");
        sb.AppendLine("|-------|------:|--------:|----------:|");
        foreach (var layer in Enum.GetValues<FactLayers>())
        {
            var lf  = asserted.Where(f => f.Layer == layer).ToList();
            if (lf.Count == 0) continue;
            int lp  = lf.Count(f => f.Passes);
            double lpct = (double)lp / lf.Count * 100;
            sb.AppendLine($"| {layer} | {lf.Count} | {lp} | {lpct:F1}% |");
        }
        sb.AppendLine();

        var indepFacts   = asserted.Where(f => f.Tier == FactTiers.Independent).ToList();
        int indepPassing = indepFacts.Count(f => f.Passes);
        double logProb   = indepPassing * Math.Log10(1.0 / 19.0);
        sb.AppendLine("### Independence-Adjusted Probability Estimate");
        sb.AppendLine();
        sb.AppendLine($"Independent facts passing: **{indepPassing}** / {indepFacts.Count}");
        sb.AppendLine();
        sb.AppendLine($"Naive probability (full independence): (1/19)^{indepPassing} ≈ 10^({logProb:F1})");
        sb.AppendLine();
        sb.AppendLine("_Weakly-correlated pairs (a single letter change affects both letter-count and abjad layers simultaneously) mean the true figure is less extreme. Treat as an upper bound on improbability._");
        sb.AppendLine();

        // ── Core coverage matrix ───────────────────────────────────────────
        sb.AppendLine("## Core Coverage Matrix");
        sb.AppendLine();
        sb.AppendLine("9 of the 14 syndrome constraints are text-dependent. For each of the corpus's");
        sb.AppendLine($"{coverage.TotalLetters:N0} letter positions, the **coverage depth** = number of constraints");
        sb.AppendLine("whose measurement window includes it. (Constraints h3, h12–h14 are structural");
        sb.AppendLine("or abjad constants that impose no window over individual text letters.)");
        sb.AppendLine();

        sb.AppendLine("### Measurement Windows");
        sb.AppendLine();
        sb.AppendLine("| # | Constraint | Type | Window | Letters |");
        sb.AppendLine("|---|-----------|------|--------|--------:|");
        var windowRows = new (string id, CoreCoverageWindow w)[]
        {
            ("h1",  coverage.Windows[0]),
            ("h2",  coverage.Windows[1]),
            ("h5",  coverage.Windows[2]),
            ("h6",  coverage.Windows[3]),
            ("h7",  coverage.Windows[4]),
            ("h8",  coverage.Windows[5]),
            ("h9",  coverage.Windows[6]),
            ("h10", coverage.Windows[7]),
            ("h11", coverage.Windows[8]),
        };
        foreach (var (id, w) in windowRows)
        {
            string typeStr = w.Description.Split(':')[0].Trim();
            string winStr  = string.Join(":", w.Description.Split(':').Skip(1)).Trim();
            sb.AppendLine($"| {id} | {w.Name} | {typeStr} | {winStr} | {w.LettersCovered:N0} |");
        }
        sb.AppendLine();

        sb.AppendLine("### Coverage Depth Histogram");
        sb.AppendLine();
        sb.AppendLine("| Depth | Letter positions | % of corpus |");
        sb.AppendLine("|------:|-----------------:|------------:|");
        for (int d = 0; d <= coverage.MaxDepth; d++)
        {
            int cnt   = d < coverage.DepthHistogram.Length ? coverage.DepthHistogram[d] : 0;
            double pct = coverage.TotalLetters > 0 ? (double)cnt / coverage.TotalLetters * 100 : 0;
            sb.AppendLine($"| {d} | {cnt:N0} | {pct:F1}% |");
        }
        sb.AppendLine();
        sb.AppendLine($"- Mean depth (all positions): **{coverage.MeanDepthAll:F3}**");
        sb.AppendLine($"- Mean depth (covered only): **{coverage.MeanDepthCovered:F3}**");
        sb.AppendLine($"- Uncovered positions: **{coverage.UncoveredLetters:N0}** " +
                      $"({(double)coverage.UncoveredLetters / coverage.TotalLetters * 100:F1}% of corpus)");
        sb.AppendLine($"- Max depth: **{coverage.MaxDepth}**");
        sb.AppendLine();

        sb.AppendLine("### Per-Letter Coverage");
        sb.AppendLine();
        sb.AppendLine("| Letter | Total | Covered | Max depth | Constraints |");
        sb.AppendLine("|:------:|------:|--------:|:---------:|-------------|");
        foreach (var lc in coverage.PerLetterType.OrderByDescending(l => l.CoveredOccurrences))
        {
            if (lc.ConstraintNames.Count == 0) continue;
            string cnames = string.Join(", ", lc.ConstraintNames);
            sb.AppendLine($"| {lc.Letter} | {lc.TotalOccurrences:N0} | {lc.CoveredOccurrences:N0} | {lc.MaxDepth} | {cnames} |");
        }
        sb.AppendLine();

        // ── Fact tables ────────────────────────────────────────────────────
        var passing    = asserted.Where(f =>  f.Passes).ToList();
        var notPassing = asserted.Where(f => !f.Passes).ToList();

        sb.AppendLine($"## Facts — Passing ({passing.Count}/{asserted.Count})");
        sb.AppendLine();
        sb.AppendLine("| ID | Tier | Layer | Description | Expected | Computed | Notes |");
        sb.AppendLine("|----|:----:|:-----:|-------------|----------|----------|-------|");
        foreach (var f in passing)
        {
            string tierMark  = f.Tier == FactTiers.AxiomDerived ? "◆" : "";
            string layerAbbr = LayerAbbr(f.Layer);
            sb.AppendLine($"| {f.FactId} | {tierMark} | {layerAbbr} | {f.Description} | {f.Expected} | {f.Computed} | {f.Notes} |");
        }
        sb.AppendLine();
        sb.AppendLine($"## Facts — Not Passing ({notPassing.Count}/{asserted.Count})");
        sb.AppendLine();
        sb.AppendLine("| ID | Tier | Layer | Description | Expected | Computed | Remainder | Notes |");
        sb.AppendLine("|----|:----:|:-----:|-------------|----------|----------|-----------|-------|");
        foreach (var f in notPassing)
        {
            string tierMark  = f.Tier == FactTiers.AxiomDerived ? "◆" : "";
            string layerAbbr = LayerAbbr(f.Layer);
            sb.AppendLine($"| {f.FactId} | {tierMark} | {layerAbbr} | {f.Description} | {f.Expected} | {f.Computed} | {f.Remainder} | {f.Notes} |");
        }

        if (probes.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine($"## Probes — recorded, not asserted ({probes.Count})");
            sb.AppendLine();
            sb.AppendLine("| ID | Layer | Description | Computed | Notes |");
            sb.AppendLine("|----|:-----:|-------------|----------|-------|");
            foreach (var f in probes)
                sb.AppendLine($"| {f.FactId} | {LayerAbbr(f.Layer)} | {f.Description} | {f.Computed} | {f.Notes} |");
        }

        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
    }

    // -------------------------------------------------------------------------

    private static string LayerAbbr(FactLayers layer) => layer switch
    {
        FactLayers.Structural      => "Str",
        FactLayers.Textual         => "Txt",
        FactLayers.LetterFrequency => "LF",
        FactLayers.CorpusFrequency => "CF",
        FactLayers.Volume          => "Vol",
        FactLayers.Abjad           => "Abj",
        FactLayers.Semantic        => "Sem",
        FactLayers.Statistical     => "Stat",
        _                         => "?",
    };

    /// <summary>
    /// Cross-mode comparison report. Modes are ranked by pass rate descending.
    /// Facts are grouped: all-pass, mixed, all-fail.
    /// </summary>
    public static async Task WriteComparisonReport(
        IReadOnlyList<(string Label, List<FactResult> Facts)> modes,
        string path)
    {
        // Short column headers: "no-bismillah/full" → "NB·F", etc.
        static string Abbrev(string label) => label switch
        {
            "no-bismillah/full"          => "NB·F",
            "no-bismillah/ex9-128-129"   => "NB·X",
            "with-bismillah/full"        => "WB·F",
            "with-bismillah/ex9-128-129" => "WB·X",
            "quran-initials/full"        => "QI·F",
            "quran-initials/ex9-128-129" => "QI·X",
            _ => label.Length > 8 ? label[..8] : label,
        };

        // Rank by passing count descending, then by label alphabetically
        var ranked = modes
            .Select(m => (m.Label, m.Facts, Passing: m.Facts.Count(f => f.Passes)))
            .OrderByDescending(m => m.Passing)
            .ThenBy(m => m.Label)
            .ToList();

        // Canonical fact list (order + descriptions) from the first mode
        var allFactIds = modes[0].Facts.Select(f => f.FactId).ToList();

        // Build lookup: factId → (mode label → FactResult)
        var lookup = modes.ToDictionary(
            m => m.Label,
            m => m.Facts.ToDictionary(f => f.FactId));

        int total = allFactIds.Count;

        var sb = new StringBuilder();
        sb.AppendLine("# Code-19 Cross-Mode Comparison Report");
        sb.AppendLine();
        sb.AppendLine("Modes ranked by number of passing facts (highest first).");
        sb.AppendLine();

        // ── Score summary ──────────────────────────────────────────────────
        sb.AppendLine("## Score Summary");
        sb.AppendLine();
        sb.AppendLine("| Rank | Mode | Abbrev | Passing | Total | Pass Rate |");
        sb.AppendLine("|-----:|------|--------|--------:|------:|----------:|");
        int rank = 1;
        foreach (var (label, _, passing) in ranked)
        {
            double pct = (double)passing / total * 100.0;
            sb.AppendLine($"| {rank++} | {label} | {Abbrev(label)} | {passing} | {total} | {pct:F1}% |");
        }
        sb.AppendLine();

        // ── Legend ─────────────────────────────────────────────────────────
        sb.AppendLine("**Legend:** ✓ = passes &nbsp;|&nbsp; `rem N` = fails with remainder N &nbsp;|&nbsp; ★ = dataset-sensitive &nbsp;|&nbsp; ◆ = axiom-derived (not independently constrained)");
        sb.AppendLine();
        sb.AppendLine("**Layers:** Str=Structural · Txt=Textual · LF=LetterFrequency · CF=CorpusFrequency · Vol=Volume · Abj=Abjad · Sem=Semantic · Stat=Statistical");
        sb.AppendLine();

        // ── Tier breakdown ─────────────────────────────────────────────────
        sb.AppendLine("## Tier Breakdown (best mode)");
        sb.AppendLine();
        sb.AppendLine("| Tier | Passing | Total | Note |");
        sb.AppendLine("|------|--------:|------:|------|");
        var bestModeFacts = ranked[0].Facts;
        foreach (var tier in Enum.GetValues<FactTiers>())
        {
            var tf = bestModeFacts.Where(f => f.Tier == tier).ToList();
            int tp = tf.Count(f => f.Passes);
            string note = tier == FactTiers.AxiomDerived
                ? "follow from 114 suras + 19-letter Bismillah"
                : "require counting the text; statistically independent";
            sb.AppendLine($"| {tier} | {tp} | {tf.Count} | {note} |");
        }
        var indep = bestModeFacts.Where(f => f.Tier == FactTiers.Independent).ToList();
        int indepPass = indep.Count(f => f.Passes);
        double lp = indepPass * Math.Log10(1.0 / 19.0);
        sb.AppendLine();
        sb.AppendLine($"**Independence-adjusted probability (best mode):** (1/19)^{indepPass} ≈ 10^({lp:F1})");
        sb.AppendLine();

        // Column header row uses ranked order
        var orderedLabels = ranked.Select(r => r.Label).ToList();
        string colHeaders = string.Join(" | ", orderedLabels.Select(Abbrev));
        string colSeps    = string.Join(" | ", orderedLabels.Select(_ => "------"));

        // Helper: cell for one fact in one mode
        string Cell(string label, string factId)
        {
            if (!lookup.TryGetValue(label, out var d) || !d.TryGetValue(factId, out var f))
                return "—";
            return f.Passes ? "✓" : $"`{f.Remainder}`";
        }

        // Classify each fact
        var allPass  = allFactIds.Where(id => orderedLabels.All(l  => lookup[l].GetValueOrDefault(id)?.Passes == true)).ToList();
        var allFail  = allFactIds.Where(id => orderedLabels.All(l  => lookup[l].GetValueOrDefault(id)?.Passes == false)).ToList();
        var mixed    = allFactIds.Where(id => !allPass.Contains(id) && !allFail.Contains(id)).ToList();

        void WriteFactTable(IEnumerable<string> factIds)
        {
            sb.AppendLine($"| ID | T | Layer | Description | DS | {colHeaders} |");
            sb.AppendLine($"|----|:-:|:-----:|-------------|:--:|{colSeps}|");
            foreach (var id in factIds)
            {
                var f        = modes[0].Facts.First(x => x.FactId == id);
                string tier  = f.Tier == FactTiers.AxiomDerived ? "◆" : "";
                string layer = LayerAbbr(f.Layer);
                string ds    = f.DatasetSensitive ? "★" : "";
                string cells = string.Join(" | ", orderedLabels.Select(l => Cell(l, id)));
                sb.AppendLine($"| {id} | {tier} | {layer} | {f.Description} | {ds} | {cells} |");
            }
        }

        // ── All-pass facts ─────────────────────────────────────────────────
        sb.AppendLine($"## Facts Passing in All Modes ({allPass.Count}/{total})");
        sb.AppendLine();
        WriteFactTable(allPass);
        sb.AppendLine();

        // ── Mixed facts ────────────────────────────────────────────────────
        sb.AppendLine($"## Facts with Mixed Results ({mixed.Count}/{total})");
        sb.AppendLine();
        // Sort mixed: most modes passing first
        var mixedSorted = mixed
            .Select(id => (id, passing: orderedLabels.Count(l => lookup[l].GetValueOrDefault(id)?.Passes == true)))
            .OrderByDescending(x => x.passing)
            .Select(x => x.id)
            .ToList();
        WriteFactTable(mixedSorted);
        sb.AppendLine();

        // ── All-fail facts ─────────────────────────────────────────────────
        sb.AppendLine($"## Facts Failing in All Modes ({allFail.Count}/{total})");
        sb.AppendLine();
        WriteFactTable(allFail);

        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
    }
}
