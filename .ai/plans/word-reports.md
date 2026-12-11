# Word reports instead of PDF

Requested by the user on 2026-12-06 ("in plaats van PDF's Word-documenten maken, zodat ik die kan openen in Word").
Replaces the PDF output of `.ai/plans/pdf-reports-book-method.md`; its content (book method, version B, computed
prose, null-model figures) stays.

## Design

- The report content is already separate from drawing (`BookReportModel`, `ReportText`). Add a Word writer that
  renders the same content as `.docx`.
- Library: Open XML SDK (`DocumentFormat.OpenXml`, MIT, no licence key). Added with `dotnet add package`, version in
  the central package file if the solution uses one.
- Word shapes Arabic and handles right-to-left itself: Arabic runs get right-to-left and complex-script font
  properties, so the inline Arabic problem of the PDF disappears. Arabic text keeps the real Unicode string.
- Output: `documents/analysis/Code19-Khalifa-Claims.docx` and `Code19-Project-Findings.docx`. No licence key needed;
  the Markdown report and both Word files are always written. The old committed PDFs are not touched or deleted.
- Real Word structure: heading styles, tables with header rows, page numbers in the footer, document title and
  language properties. Tables must fit the page width.
- Remove the Syncfusion PDF drawing code and package only when nothing else uses it; tell the user what was removed.

## Limits

Verification without Word: tests on the document XML (zip opens, headings, table counts, Arabic runs marked
right-to-left, totals equal version B), plus a read-back with the Open XML SDK. The user opens the files in Word.
