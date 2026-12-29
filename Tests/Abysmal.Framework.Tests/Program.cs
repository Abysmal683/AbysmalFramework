using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Abysmal.Framework.Core;
using Abysmal.Framework.UI.Layout;

namespace Abysmal.Framework.Tests
{
    internal sealed class TestRecord
    {
        public int SchemaVersion { get; set; } = 1;
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
    }

    internal static class Program
    {
        private static int failures;

        private static int Main()
        {
            Run("SaveNameRules validates exact safe names", TestSaveNameRules);
            Run("SaveNameFieldRules evaluates names and framework error keys", TestSaveNameFieldRules);
            Run("AtomicJsonRecordStore roundtrips, backs up and recovers", TestAtomicStoreRoundtrip);
            Run("AtomicJsonRecordStore rejects unsupported schema", TestAtomicStoreSchema);
            Run("AtomicJsonRecordStore LoadAll ignores backups", TestAtomicStoreLoadAllIgnoresBackups);
            Run("CleanupPathRules normalizes rooted directories and direct children", TestCleanupPathRules);
            Run("CleanupNameRules formats and validates timestamps/counters", TestCleanupNameRules);
            Run("LibraryRowRules formats dates, rows and tooltips", TestLibraryRowRules);
            Run("UiScrollRules resolves wheel axis, steps and clamping", TestUiScrollRulesWheelAndClamp);
            Run("UiScrollRules resolves nested wheel owners", TestUiScrollRulesWheelOwner);
            Run("UiScrollRules resolves viewport gutters, overflow and thumbs", TestUiScrollRulesViewportAndThumbs);
            Run("Contract: About.xml identity", TestContractAboutIdentity);
            Run("Contract: Source/Core stays RimWorld-free", TestContractCorePurity);
            Run("Contract: localization parity for name error keys", TestContractLocalizationParity);
            Run("Contract: csproj output and non-private references", TestContractCsprojInvariants);
            Run("Contract: slice 2 files, namespaces and public types", TestContractSlice2Surface);
            Run("Contract: Source has no OrderedWork references", TestContractSourceHasNoOrderedWorkReferences);

            if (failures > 0)
            {
                Console.WriteLine(failures + " test(s) failed.");
                return 1;
            }
            Console.WriteLine("All Abysmal Framework tests passed.");
            return 0;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                Console.WriteLine("PASS " + name);
            }
            catch (Exception exception)
            {
                failures++;
                Console.WriteLine("FAIL " + name + ": " + exception.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static void AssertEqual(string expected, string actual)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
            {
                throw new Exception("Expected '" + expected + "' but got '" + actual + "'");
            }
        }

        private static void AssertEqual(int expected, int actual)
        {
            if (expected != actual)
            {
                throw new Exception("Expected " + expected + " but got " + actual);
            }
        }

        private static void AssertEqual(float expected, float actual)
        {
            if (Math.Abs(expected - actual) > 0.0001f)
            {
                throw new Exception("Expected " + expected + " but got " + actual);
            }
        }

        private static void TestSaveNameRules()
        {
            SaveNameValidation valid = SaveNameRules.Validate("  My Kit 2  ");
            Assert(valid.IsValid && valid.Error == SaveNameError.None, "valid trimmed name");
            AssertEqual("My Kit 2", valid.NormalizedName);
            AssertEqual("none", valid.Reason);

            SaveNameValidation variant = SaveNameRules.Validate("my kit 2");
            Assert(variant.IsValid && variant.NormalizedName != valid.NormalizedName,
                "case-sensitive variants remain distinct");

            Assert(SaveNameRules.Validate(null).Error == SaveNameError.Empty, "null rejected");
            Assert(SaveNameRules.Validate("   ").Error == SaveNameError.Empty, "blank rejected");
            foreach (string invalid in new[] { "Bad<Name", "Bad:Name", "Bad/Name", "Bad\\Name", "Bad?Name", "Bad*Name" })
            {
                Assert(SaveNameRules.Validate(invalid).Error == SaveNameError.InvalidCharacter,
                    "invalid symbol rejected: " + invalid);
            }
            Assert(SaveNameRules.Validate("Bad\tName").Error == SaveNameError.ControlCharacter,
                "control character rejected");
            foreach (string reserved in new[] { "CON", "con", "Prn.txt", "NUL", "COM1", "LPT9.log" })
            {
                Assert(SaveNameRules.Validate(reserved).Error == SaveNameError.ReservedDeviceName,
                    "reserved name rejected: " + reserved);
            }
            Assert(SaveNameRules.Validate("COM0").IsValid, "COM0 allowed");
            Assert(SaveNameRules.Validate("Name.").Error == SaveNameError.TrailingDotOrSpace,
                "trailing dot rejected");
            Assert(SaveNameRules.Validate("Name . ").Error == SaveNameError.TrailingDotOrSpace,
                "trailing dot after trim rejected");
            Assert(SaveNameRules.Validate("Name .txt").IsValid, "inner dot allowed");
        }

        private static void TestSaveNameFieldRules()
        {
            SaveNameFieldState valid = SaveNameFieldRules.Evaluate("  Alpha  ", null, false);
            Assert(valid.IsValid && valid.NormalizedName == "Alpha", "valid field state");

            SaveNameFieldState empty = SaveNameFieldRules.Evaluate("   ", null, false);
            Assert(!empty.IsValid && empty.Error == SaveNameError.Empty, "blank rejected");

            SaveNameFieldState optional = SaveNameFieldRules.Evaluate("   ", null, true);
            Assert(optional.IsValid && optional.NormalizedName == "", "optional blank accepted");

            SaveNameFieldState duplicate = SaveNameFieldRules.Evaluate("Alpha",
                name => !string.Equals(name, "Alpha", StringComparison.Ordinal), false);
            Assert(!duplicate.IsValid && duplicate.NameValid && !duplicate.UniqueValid,
                "duplicate uniqueness fails");

            Assert(SaveNameFieldRules.CanSubmit(" Alpha ", name => true, true), "CanSubmit accepts");
            Assert(!SaveNameFieldRules.CanSubmit("Alpha", name => false, false), "CanSubmit rejects duplicate");

            AssertEqual("Abysmal.Framework.Name.Error.Empty",
                SaveNameFieldRules.ErrorKey(SaveNameError.Empty));
            AssertEqual("Abysmal.Framework.Name.Error.ControlCharacter",
                SaveNameFieldRules.ErrorKey(SaveNameError.ControlCharacter));
            AssertEqual("Abysmal.Framework.Name.Error.InvalidCharacter",
                SaveNameFieldRules.ErrorKey(SaveNameError.InvalidCharacter));
            AssertEqual("Abysmal.Framework.Name.Error.ReservedDeviceName",
                SaveNameFieldRules.ErrorKey(SaveNameError.ReservedDeviceName));
            AssertEqual("Abysmal.Framework.Name.Error.TrailingDotOrSpace",
                SaveNameFieldRules.ErrorKey(SaveNameError.TrailingDotOrSpace));
            AssertEqual("", SaveNameFieldRules.ErrorKey(SaveNameError.None));
        }

        private static void TestAtomicStoreRoundtrip()
        {
            string root = Path.Combine(Path.GetTempPath(), "abysmal-framework-store-" + Guid.NewGuid().ToString("N"));
            try
            {
                AtomicJsonRecordStore<TestRecord> store = new AtomicJsonRecordStore<TestRecord>(
                    root,
                    value => value.SchemaVersion,
                    1,
                    1,
                    value => value.Name = value.Name ?? "",
                    null,
                    null,
                    value => value.Id,
                    value => AtomicJsonRecordStore<TestRecord>.SanitizeFileName(value, "record", false),
                    value => value.Name,
                    false,
                    null,
                    null);

                TestRecord record = new TestRecord { Id = "one", Name = "Alpha" };
                Assert(store.Save(record), "save first");
                Assert(File.Exists(Path.Combine(root, "one.json")), "record file exists");
                record.Name = "Beta";
                Assert(store.Save(record), "save second");
                Assert(File.Exists(Path.Combine(root, "one.json.bak")), "backup exists");
                TestRecord loaded = store.TryLoadById("one");
                Assert(loaded != null && loaded.Name == "Beta", "roundtrip");
                File.WriteAllText(Path.Combine(root, "one.json"), "{ corrupt");
                loaded = store.TryLoadById("one");
                Assert(loaded != null && loaded.Name == "Alpha", "backup fallback");
                Assert(File.ReadAllText(Path.Combine(root, "one.json")).Contains("Alpha"), "repaired main");
                Assert(store.LoadAll().Count == 1, "load all");
                Assert(store.Delete("one"), "delete");
                Assert(!File.Exists(Path.Combine(root, "one.json")), "delete removes file");
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }

        private static void TestAtomicStoreSchema()
        {
            string root = Path.Combine(Path.GetTempPath(), "abysmal-framework-store-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                File.WriteAllText(Path.Combine(root, "bad.json"),
                    "{\"SchemaVersion\":2,\"Id\":\"bad\",\"Name\":\"bad\"}");
                AtomicJsonRecordStore<TestRecord> store = new AtomicJsonRecordStore<TestRecord>(
                    root,
                    value => value.SchemaVersion,
                    1,
                    1,
                    null,
                    null,
                    null,
                    value => value.Id,
                    value => value,
                    value => value.Name,
                    false,
                    null,
                    null);
                Assert(store.TryLoadById("bad") == null, "unsupported schema rejected");
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }

        private static void TestAtomicStoreLoadAllIgnoresBackups()
        {
            string root = Path.Combine(Path.GetTempPath(), "abysmal-framework-store-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                List<string> warnings = new List<string>();
                AtomicJsonRecordStore<TestRecord> store = new AtomicJsonRecordStore<TestRecord>(
                    root,
                    value => value.SchemaVersion,
                    1,
                    1,
                    null,
                    null,
                    null,
                    value => value.Id,
                    value => AtomicJsonRecordStore<TestRecord>.SanitizeFileName(value, "record", false),
                    value => value.Name,
                    false,
                    message => warnings.Add(message),
                    null);

                File.WriteAllText(Path.Combine(root, "one.json"),
                    "{\"SchemaVersion\":1,\"Id\":\"one\",\"Name\":\"Main\"}");
                File.WriteAllText(Path.Combine(root, "one.json.bak"),
                    "{\"SchemaVersion\":1,\"Id\":\"one\",\"Name\":\"Backup\"}");
                File.WriteAllText(Path.Combine(root, "orphan.json.bak"),
                    "{\"SchemaVersion\":1,\"Id\":\"orphan\",\"Name\":\"Orphan\"}");
                List<TestRecord> loaded = store.LoadAll();
                AssertEqual(1, loaded.Count);
                AssertEqual("one", loaded[0].Id);
                AssertEqual("Main", loaded[0].Name);
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }

        private static void TestCleanupPathRules()
        {
            string root = Path.Combine(Path.GetTempPath(), "abysmal-framework-cleanup-path");
            Assert(CleanupPathRules.TryNormalizeRootedDirectory(root,
                    "empty", "chars", "rooted", "invalid",
                    out string normalized, out string error),
                "rooted directory normalizes: " + error);
            AssertEqual(Path.GetFullPath(root), normalized);
            Assert(!CleanupPathRules.TryNormalizeRootedDirectory(null,
                    "empty", "chars", "rooted", "invalid", out _, out error),
                "null rejected");
            AssertEqual("empty", error);
            Assert(!CleanupPathRules.TryNormalizeRootedDirectory("relative\\dir",
                    "empty", "chars", "rooted", "invalid", out _, out error),
                "relative rejected");
            AssertEqual("rooted", error);
            Assert(CleanupPathRules.TryGetDirectChildPath(normalized,
                    Path.Combine(normalized, "Child"),
                    out string child, out string childName, out string childError),
                "direct child resolves: " + childError);
            AssertEqual(Path.Combine(normalized, "Child"), child);
            AssertEqual("Child", childName);
            Assert(!CleanupPathRules.TryGetDirectChildPath(normalized,
                    Path.Combine(normalized, "Child", "nested.json"),
                    out _, out _, out _),
                "nested path rejected");
            Assert(!CleanupPathRules.TryGetDirectChildPath(normalized,
                    Path.Combine(normalized, "..", "Child"),
                    out _, out _, out _),
                "traversal rejected");
        }

        private static void TestCleanupNameRules()
        {
            DateTime utc = new DateTime(2026, 12, 24, 8, 5, 0, DateTimeKind.Utc);
            string stamp = CleanupNameRules.FormatTimestampCounter(utc, 2);
            AssertEqual("20261224080500000-2", stamp);
            Assert(CleanupNameRules.IsValidTimestampCounter(
                    "20261224080500000", "2"),
                "valid timestamp and counter");
            Assert(!CleanupNameRules.IsValidTimestampCounter("bad", "2"),
                "invalid timestamp rejected");
            Assert(CleanupNameRules.AllDigits("0123456789"), "digits accepted");
            Assert(!CleanupNameRules.AllDigits("12a"), "non-digit rejected");
            Assert(!CleanupNameRules.AllDigits(null), "null rejected");
        }

        private static void TestLibraryRowRules()
        {
            string local = new DateTime(2026, 12, 24, 8, 5, 0, DateTimeKind.Utc)
                .ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            AssertEqual(local, LibraryRowRules.FormatDate("2026-12-24 08:05", "No date"));
            AssertEqual("No date", LibraryRowRules.FormatDate("", "No date"));
            AssertEqual("No date", LibraryRowRules.FormatDate(null, "No date"));
            AssertEqual("No date", LibraryRowRules.FormatDate("not-a-date", "No date"));
            AssertEqual("Name · " + local,
                LibraryRowRules.RowText("Name", "2026-12-24 08:05", "No date"));
            AssertEqual("Name · No date",
                LibraryRowRules.RowText("Name", "", "No date"));
            AssertEqual("Name", LibraryRowRules.RowText("Name", "", ""));
            AssertEqual("Name\n" + local + "\nClick",
                LibraryRowRules.Tooltip("Name", "2026-12-24 08:05", "No date", "Click"));
            AssertEqual("Name\nNo date",
                LibraryRowRules.Tooltip("Name", null, "No date", null));
        }

        private static void TestUiScrollRulesWheelAndClamp()
        {
            AssertEqual(20f, UiScrollRules.VerticalWheelSpeed);
            AssertEqual(40f, UiScrollRules.HorizontalWheelSpeed);
            AssertEqual(24f, UiScrollRules.MinThumb);

            Assert(UiScrollRules.HasOverflow(120f, 100f), "larger content overflows");
            Assert(!UiScrollRules.HasOverflow(100f, 100f), "equal content does not overflow");
            Assert(!UiScrollRules.HasOverflow(100.05f, 100f), "overflow within epsilon ignored");
            Assert(UiScrollRules.HasOverflow(100.2f, 100f), "overflow beyond epsilon detected");
            Assert(UiScrollRules.HasOverflow(100.05f, 100f, 0.01f), "explicit epsilon applied");

            AssertEqual(20f, UiScrollRules.MaxScroll(120f, 100f));
            AssertEqual(0f, UiScrollRules.MaxScroll(80f, 100f));

            AssertEqual(-3f, UiScrollRules.ScrollDelta(0f, -3f));
            AssertEqual(2f, UiScrollRules.ScrollDelta(2f, 0f));
            AssertEqual(2f, UiScrollRules.ScrollDelta(2f, 0.0005f));

            Assert(UiScrollRules.RequestedAxis(false) == ScrollAxis.Vertical, "plain wheel is vertical");
            Assert(UiScrollRules.RequestedAxis(true) == ScrollAxis.Horizontal, "shift wheel is horizontal");
            Assert(UiScrollRules.CanScroll(ScrollAxis.Vertical, true, false), "vertical allowed");
            Assert(!UiScrollRules.CanScroll(ScrollAxis.Vertical, false, true), "vertical refused");
            Assert(UiScrollRules.CanScroll(ScrollAxis.Horizontal, false, true), "horizontal allowed");
            Assert(!UiScrollRules.CanScroll(ScrollAxis.None, true, true), "None never scrolls");

            Assert(UiScrollRules.ResolveWheelAxis(false, true, false) == ScrollAxis.Vertical,
                "vertical kept when available");
            Assert(UiScrollRules.ResolveWheelAxis(false, false, true) == ScrollAxis.Horizontal,
                "vertical falls back to horizontal");
            Assert(UiScrollRules.ResolveWheelAxis(true, true, false) == ScrollAxis.Vertical,
                "horizontal falls back to vertical");
            Assert(UiScrollRules.ResolveWheelAxis(true, false, true) == ScrollAxis.Horizontal,
                "horizontal kept when available");
            Assert(UiScrollRules.ResolveWheelAxis(false, false, false) == ScrollAxis.None,
                "no overflow yields None");

            AssertEqual(20f, UiScrollRules.WheelStep(ScrollAxis.Vertical, 1f));
            AssertEqual(40f, UiScrollRules.WheelStep(ScrollAxis.Vertical, 2f));
            AssertEqual(40f, UiScrollRules.WheelStep(ScrollAxis.Horizontal, 1f));
            AssertEqual(0f, UiScrollRules.WheelStep(ScrollAxis.None, 1f));

            AssertEqual(0f, UiScrollRules.ClampScroll(-5f, 100f));
            AssertEqual(100f, UiScrollRules.ClampScroll(150f, 100f));
            AssertEqual(50f, UiScrollRules.ClampScroll(50f, 100f));
            AssertEqual(0f, UiScrollRules.ClampScroll(50f, 0f));
            AssertEqual(0f, UiScrollRules.ClampScroll(50f, -1f));

            AssertEqual(28f, UiScrollRules.SnapScroll(37f, 28f, 100f));
            AssertEqual(84f, UiScrollRules.SnapScroll(150f, 28f, 100f));
            AssertEqual(0f, UiScrollRules.SnapScroll(20f, 28f, 100f));
            AssertEqual(37f, UiScrollRules.SnapScroll(37f, 0f, 100f));
            AssertEqual(37f, UiScrollRules.SnapScroll(37f, -5f, 100f));
        }

        private static void TestUiScrollRulesWheelOwner()
        {
            ScrollWheelTarget none = ScrollWheelTarget.None;
            AssertEqual(-1, none.OwnerId);
            Assert(!none.Handled, "None target is unhandled");

            ScrollRegion region = new ScrollRegion(1, 0f, 0f, 100f, 100f, 0, true, true);
            Assert(region.Contains(0f, 0f), "left/top edge is inside");
            Assert(region.Contains(99.9f, 99.9f), "inner corner is inside");
            Assert(!region.Contains(100f, 50f), "right edge is outside");
            Assert(!region.Contains(-1f, 50f), "left of region is outside");

            List<ScrollRegion> nested = new List<ScrollRegion>
            {
                new ScrollRegion(1, 0f, 0f, 100f, 100f, 0, true, true),
                new ScrollRegion(2, 10f, 10f, 50f, 50f, 1, true, true),
                new ScrollRegion(3, 10f, 10f, 50f, 50f, 2, false, true)
            };
            ScrollWheelTarget vertical = UiScrollRules.ResolveWheelOwner(nested, 20f, 20f, false);
            AssertEqual(2, vertical.OwnerId);
            Assert(vertical.Axis == ScrollAxis.Vertical && vertical.Handled,
                "innermost vertical owner wins");
            ScrollWheelTarget horizontal = UiScrollRules.ResolveWheelOwner(nested, 20f, 20f, true);
            AssertEqual(3, horizontal.OwnerId);
            Assert(horizontal.Axis == ScrollAxis.Horizontal, "innermost horizontal owner wins");
            Assert(!UiScrollRules.ResolveWheelOwner(nested, 200f, 200f, false).Handled,
                "pointer outside all regions is unhandled");
            Assert(!UiScrollRules.ResolveWheelOwner(null, 20f, 20f, false).Handled,
                "null regions unhandled");
            Assert(!UiScrollRules.ResolveWheelOwner(new List<ScrollRegion>(), 20f, 20f, false).Handled,
                "empty regions unhandled");

            List<ScrollRegion> fallback = new List<ScrollRegion>
            {
                new ScrollRegion(10, 0f, 0f, 100f, 100f, 0, true, false),
                new ScrollRegion(11, 10f, 10f, 50f, 50f, 1, false, false)
            };
            ScrollWheelTarget fallbackTarget = UiScrollRules.ResolveWheelOwner(fallback, 20f, 20f, true);
            AssertEqual(10, fallbackTarget.OwnerId);
            Assert(fallbackTarget.Axis == ScrollAxis.Vertical,
                "requested horizontal falls back to vertical owner");

            List<ScrollRegion> tied = new List<ScrollRegion>
            {
                new ScrollRegion(20, 0f, 0f, 100f, 100f, 0, true, false),
                new ScrollRegion(21, 0f, 0f, 100f, 100f, 0, true, false)
            };
            AssertEqual(21, UiScrollRules.ResolveWheelOwner(tied, 20f, 20f, false).OwnerId);
        }

        private static void TestUiScrollRulesViewportAndThumbs()
        {
            ScrollOverflow overflow = UiScrollRules.ResolveOverflow(100f, 100f, 120f, 80f);
            Assert(!overflow.Vertical && overflow.Horizontal, "only width overflows");
            overflow = UiScrollRules.ResolveOverflow(100f, 100f, 120f, 150f, false);
            Assert(!overflow.Vertical && overflow.Horizontal, "allowVertical false hides vertical");
            overflow = UiScrollRules.ResolveOverflow(100f, 100f, 120f, 150f, true, false);
            Assert(overflow.Vertical && !overflow.Horizontal, "allowHorizontal false hides horizontal");
            overflow = UiScrollRules.ResolveOverflow(100f, 100f, 0f, 150f);
            Assert(overflow.Vertical && !overflow.Horizontal, "zero content width never scrolls horizontally");

            ScrollViewportLayout layout = UiScrollRules.ResolveViewport(200f, 100f, 80f, 150f, 16f, 4f);
            Assert(!layout.Vertical && !layout.Horizontal, "no gutters without overflow");
            AssertEqual(200f, layout.Width);
            AssertEqual(100f, layout.Height);

            layout = UiScrollRules.ResolveViewport(200f, 100f, 200f, 150f, 16f, 4f);
            Assert(layout.Vertical && !layout.Horizontal, "vertical gutter only");
            AssertEqual(180f, layout.Width);
            AssertEqual(100f, layout.Height);

            layout = UiScrollRules.ResolveViewport(200f, 100f, 300f, 400f, 16f, 4f);
            Assert(layout.Vertical && layout.Horizontal, "both gutters reserved");
            AssertEqual(180f, layout.Width);
            AssertEqual(80f, layout.Height);

            layout = UiScrollRules.ResolveViewport(200f, 100f, 95f, 400f, 16f, 4f);
            Assert(layout.Vertical && layout.Horizontal,
                "horizontal track exposes vertical overflow after reducing height");
            AssertEqual(180f, layout.Width);
            AssertEqual(80f, layout.Height);

            layout = UiScrollRules.ResolveViewport(200f, 100f, 300f, 400f, 16f, 4f, false);
            Assert(!layout.Vertical && layout.Horizontal, "vertical gutter suppressed when disallowed");
            AssertEqual(200f, layout.Width);
            AssertEqual(80f, layout.Height);

            AssertEqual(0f, UiScrollRules.ThumbLength(0f, 100f, 200f));
            AssertEqual(0f, UiScrollRules.ThumbLength(100f, 100f, 0f));
            AssertEqual(50f, UiScrollRules.ThumbLength(100f, 100f, 200f));
            AssertEqual(24f, UiScrollRules.ThumbLength(100f, 10f, 1000f));
            AssertEqual(100f, UiScrollRules.ThumbLength(100f, 200f, 100f));

            AssertEqual(10f, UiScrollRules.ThumbOffset(10f, 100f, 20f, 0f, 50f));
            AssertEqual(90f, UiScrollRules.ThumbOffset(10f, 100f, 20f, 50f, 50f));
            AssertEqual(50f, UiScrollRules.ThumbOffset(10f, 100f, 20f, 25f, 50f));
            AssertEqual(10f, UiScrollRules.ThumbOffset(10f, 100f, 20f, 10f, 0f));
        }

        private static string repoRoot;

        private static readonly string[] LocalizationKeys =
        {
            "Abysmal.Framework.Name.Error.Empty",
            "Abysmal.Framework.Name.Error.ControlCharacter",
            "Abysmal.Framework.Name.Error.InvalidCharacter",
            "Abysmal.Framework.Name.Error.ReservedDeviceName",
            "Abysmal.Framework.Name.Error.TrailingDotOrSpace"
        };

        private static string RepoRoot()
        {
            if (repoRoot != null)
            {
                return repoRoot;
            }
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "About", "About.xml")))
                {
                    repoRoot = dir.FullName;
                    return repoRoot;
                }
                dir = dir.Parent;
            }
            throw new Exception("Could not find repository root containing About/About.xml from "
                + AppContext.BaseDirectory);
        }

        private static string ElementValue(XElement root, string localName)
        {
            XElement element = root.Elements().FirstOrDefault(e => e.Name.LocalName == localName);
            return element == null ? null : element.Value.Trim();
        }

        private static void TestContractAboutIdentity()
        {
            string path = Path.Combine(RepoRoot(), "About", "About.xml");
            Assert(File.Exists(path), "About/About.xml missing: " + path);
            XDocument doc = XDocument.Parse(File.ReadAllText(path));
            XElement root = doc.Root;
            Assert(root != null, "About.xml has no root element");
            AssertEqual("Abysmal683.AbysmalFramework", ElementValue(root, "packageId"));
            AssertEqual("Abysmal Framework", ElementValue(root, "name"));
            AssertEqual("Abysmal683", ElementValue(root, "author"));
            Assert(!string.IsNullOrWhiteSpace(ElementValue(root, "modVersion")),
                "modVersion must be non-empty");
            Assert(!string.IsNullOrWhiteSpace(ElementValue(root, "url")),
                "url must be present");
            Assert(root.Elements().FirstOrDefault(e => e.Name.LocalName == "downloadUrl") == null,
                "About.xml must not have a top-level downloadUrl (invalid ModMetaData field; use url)");
            Assert(root.Elements().FirstOrDefault(e => e.Name.LocalName == "steamWorkshopUrl") == null,
                "About.xml must not have a top-level steamWorkshopUrl (invalid ModMetaData field; use url)");
            XElement versions = root.Elements().FirstOrDefault(e => e.Name.LocalName == "supportedVersions");
            Assert(versions != null, "supportedVersions missing");
            List<string> supported = versions.Elements()
                .Where(e => e.Name.LocalName == "li")
                .Select(e => e.Value.Trim())
                .ToList();
            Assert(supported.Contains("1.7"), "supportedVersions must include 1.7");
        }

        private static string StripComments(string source)
        {
            StringBuilder builder = new StringBuilder(source.Length);
            int i = 0;
            while (i < source.Length)
            {
                char c = source[i];
                char next = i + 1 < source.Length ? source[i + 1] : '\0';
                if (c == '/' && next == '/')
                {
                    while (i < source.Length && source[i] != '\n')
                    {
                        i++;
                    }
                    continue;
                }
                if (c == '/' && next == '*')
                {
                    i += 2;
                    while (i < source.Length && !(source[i] == '*' && i + 1 < source.Length && source[i + 1] == '/'))
                    {
                        i++;
                    }
                    if (i < source.Length)
                    {
                        i += 2;
                    }
                    builder.Append(' ');
                    continue;
                }
                if (c == '"')
                {
                    builder.Append(c);
                    i++;
                    while (i < source.Length)
                    {
                        builder.Append(source[i]);
                        if (source[i] == '\\' && i + 1 < source.Length)
                        {
                            i++;
                            builder.Append(source[i]);
                            i++;
                            continue;
                        }
                        if (source[i] == '"')
                        {
                            i++;
                            break;
                        }
                        i++;
                    }
                    continue;
                }
                builder.Append(c);
                i++;
            }
            return builder.ToString();
        }

        private static string FindCoreForbiddenToken(string source)
        {
            string stripped = StripComments(source);
            Match match = Regex.Match(stripped, @"\b(Verse|RimWorld|UnityEngine)\b");
            return match.Success ? match.Value : null;
        }

        private static void TestContractCorePurity()
        {
            string coreDir = Path.Combine(RepoRoot(), "Source", "Core");
            Assert(Directory.Exists(coreDir), "Source/Core missing: " + coreDir);
            string[] files = Directory.GetFiles(coreDir, "*.cs");
            Assert(files.Length > 0, "Source/Core has no source files");
            foreach (string file in files)
            {
                string token = FindCoreForbiddenToken(File.ReadAllText(file));
                Assert(token == null, Path.GetFileName(file) + " references forbidden token '" + token + "'");
            }

            AssertEqual("Verse", FindCoreForbiddenToken("using Verse;\ninternal sealed class X { }"));
            AssertEqual("RimWorld", FindCoreForbiddenToken("using RimWorld;\ninternal sealed class X { }"));
            AssertEqual("UnityEngine", FindCoreForbiddenToken("using UnityEngine;\ninternal sealed class X { }"));
            AssertEqual("UnityEngine", FindCoreForbiddenToken("internal sealed class X { UnityEngine.Vector2 v; }"));
            AssertEqual("RimWorld", FindCoreForbiddenToken("internal sealed class X { RimWorld.Pawn p; }"));
            Assert(FindCoreForbiddenToken("/// <summary>stays independent from UnityEngine.</summary>\ninternal sealed class X { }")
                == null, "XML doc comments are tolerated");
            Assert(FindCoreForbiddenToken("// Verse.RimWorld note\n/* UnityEngine.Vector2 */\ninternal sealed class X { }")
                == null, "line and block comments are tolerated");
        }

        private static List<string> CollectLocalizationKeyErrors(XDocument doc)
        {
            List<string> errors = new List<string>();
            XElement root = doc.Root;
            if (root == null || root.Name.LocalName != "LanguageData")
            {
                errors.Add("missing LanguageData root");
                return errors;
            }
            List<XElement> entries = root.Elements().ToList();
            List<string> names = entries.Select(e => e.Name.LocalName).ToList();
            foreach (IGrouping<string, string> group in names.GroupBy(n => n))
            {
                if (group.Count() > 1)
                {
                    errors.Add("duplicate key " + group.Key + " x" + group.Count());
                }
            }
            foreach (string key in LocalizationKeys)
            {
                int count = names.Count(n => string.Equals(n, key, StringComparison.Ordinal));
                if (count != 1)
                {
                    errors.Add("key " + key + " expected once but found " + count);
                }
            }
            foreach (XElement entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Value))
                {
                    errors.Add("empty value for " + entry.Name.LocalName);
                }
            }
            return errors;
        }

        private static void TestContractLocalizationParity()
        {
            foreach (string language in new[] { "English", "Spanish", "SpanishLatin" })
            {
                string path = Path.Combine(RepoRoot(), "Languages", language, "Keyed", "Abysmal.Framework.xml");
                Assert(File.Exists(path), "localization file missing: " + path);
                List<string> errors = CollectLocalizationKeyErrors(XDocument.Parse(File.ReadAllText(path)));
                Assert(errors.Count == 0, language + ": " + string.Join("; ", errors));
            }

            XDocument missing = XDocument.Parse(
                "<LanguageData><Abysmal.Framework.Name.Error.Empty>x</Abysmal.Framework.Name.Error.Empty></LanguageData>");
            Assert(CollectLocalizationKeyErrors(missing).Count > 0, "missing keys are detected");
            XDocument duplicate = XDocument.Parse(
                "<LanguageData>"
                + "<Abysmal.Framework.Name.Error.Empty>a</Abysmal.Framework.Name.Error.Empty>"
                + "<Abysmal.Framework.Name.Error.Empty>b</Abysmal.Framework.Name.Error.Empty>"
                + "</LanguageData>");
            Assert(CollectLocalizationKeyErrors(duplicate).Count > 0, "duplicate keys are detected");
        }

        private static List<string> CollectCsprojErrors(XDocument doc)
        {
            List<string> errors = new List<string>();
            string outputPath = doc.Descendants()
                .Where(e => e.Name.LocalName == "OutputPath")
                .Select(e => e.Value.Trim())
                .FirstOrDefault();
            if (!string.Equals(outputPath, @"..\Assemblies", StringComparison.Ordinal))
            {
                errors.Add("OutputPath expected '..\\Assemblies' but got '" + outputPath + "'");
            }
            string assemblyName = doc.Descendants()
                .Where(e => e.Name.LocalName == "AssemblyName")
                .Select(e => e.Value.Trim())
                .FirstOrDefault();
            if (!string.Equals(assemblyName, "Abysmal.Framework", StringComparison.Ordinal))
            {
                errors.Add("AssemblyName expected 'Abysmal.Framework' but got '" + assemblyName + "'");
            }
            List<XElement> references = doc.Descendants()
                .Where(e => e.Name.LocalName == "Reference")
                .ToList();
            if (references.Count == 0)
            {
                errors.Add("no RimWorld references declared");
            }
            foreach (XElement reference in references)
            {
                XAttribute include = reference.Attribute("Include");
                string label = include == null ? "<unnamed>" : include.Value;
                XElement privateFlag = reference.Elements()
                    .FirstOrDefault(e => e.Name.LocalName == "Private");
                if (privateFlag == null
                    || !string.Equals(privateFlag.Value.Trim(), "false", StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add("reference " + label + " must declare <Private>false</Private>");
                }
            }
            return errors;
        }

        private static void TestContractCsprojInvariants()
        {
            string path = Path.Combine(RepoRoot(), "Source", "Abysmal.Framework.csproj");
            Assert(File.Exists(path), "Source/Abysmal.Framework.csproj missing: " + path);
            List<string> errors = CollectCsprojErrors(XDocument.Parse(File.ReadAllText(path)));
            Assert(errors.Count == 0, string.Join("; ", errors));

            XDocument broken = XDocument.Parse(
                "<Project><PropertyGroup><OutputPath>bin</OutputPath>"
                + "<AssemblyName>Wrong</AssemblyName></PropertyGroup>"
                + "<ItemGroup><Reference Include=\"RimWorld\"><HintPath>x</HintPath></Reference>"
                + "</ItemGroup></Project>");
            Assert(CollectCsprojErrors(broken).Count >= 3, "csproj guard detects broken output and private copy");
        }

        private static void AssertSlice2File(string relativePath, string expectedNamespace, string[] expectedTypes)
        {
            string path = Path.Combine(RepoRoot(), relativePath.Replace('/', Path.DirectorySeparatorChar));
            Assert(File.Exists(path), "slice 2 source file missing: " + relativePath);
            string stripped = StripComments(File.ReadAllText(path));
            bool hasNamespace = Regex.IsMatch(stripped,
                @"^\s*namespace\s+" + Regex.Escape(expectedNamespace) + @"\b", RegexOptions.Multiline);
            Assert(hasNamespace, relativePath + " must declare namespace " + expectedNamespace);
            foreach (string expectedType in expectedTypes)
            {
                string[] parts = expectedType.Split(' ');
                string kind = parts[0];
                string name = parts[1];
                string pattern = @"\bpublic\s+(?:(?:static|sealed|readonly|abstract)\s+)*"
                    + kind + @"\s+" + Regex.Escape(name) + @"\b";
                Assert(Regex.IsMatch(stripped, pattern),
                    relativePath + " must declare public " + expectedType);
            }
        }

        private static void TestContractSlice2Surface()
        {
            AssertSlice2File("Source/Core/UiScrollRules.cs", "Abysmal.Framework.Core", new[]
            {
                "enum ScrollAxis",
                "struct ScrollRegion",
                "struct ScrollWheelTarget",
                "struct ScrollViewportLayout",
                "struct ScrollOverflow",
                "class UiScrollRules"
            });
            AssertSlice2File("Source/UI/Layout/UiInset.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class UiInset"
            });
            AssertSlice2File("Source/UI/Layout/UiKeyBindings.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class UiKeyBindings"
            });
            AssertSlice2File("Source/UI/Layout/UiDragGhost.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "enum UiDragAxis",
                "class UiDragMidpoint",
                "class UiDragGap",
                "class UiDragCardLayout",
                "class UiDragLane",
                "class UiDragCardGesture",
                "class UiDragPaintGesture",
                "class UiCardPreview",
                "class UiDragGhost"
            });
            AssertSlice2File("Source/UI/Layout/UiDragPriority.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class UiDragPriority"
            });
            AssertSlice2File("Source/UI/Layout/UiDragToggle.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class UiDragToggle"
            });
            AssertSlice2File("Source/UI/Layout/UiDragState.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "struct UiDragTarget",
                "struct UiDragResult",
                "class UiDragRelease",
                "class UiDragState"
            });
            AssertSlice2File("Source/UI/Layout/UiDragList.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class UiDragList"
            });
            AssertSlice2File("Source/UI/Layout/UiScrollPane.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class UiScrollPane",
                "struct Frame"
            });
            AssertSlice2File("Source/UI/Layout/WorkGridScrollView.cs", "Abysmal.Framework.UI.Layout", new[]
            {
                "class WorkGridScrollView"
            });
        }

        private static void CollectSourceFiles(string directory, List<string> results)
        {
            results.AddRange(Directory.GetFiles(directory));
            foreach (string child in Directory.GetDirectories(directory))
            {
                string name = Path.GetFileName(child);
                if (string.Equals(name, "obj", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "bin", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                CollectSourceFiles(child, results);
            }
        }

        private static string FindOrderedWorkToken(string source)
        {
            foreach (string token in new[] { "OrderedWork.Core", "OrderedWorkMod", "OrderedWorkText" })
            {
                if (source.Contains(token))
                {
                    return token;
                }
            }
            return null;
        }

        private static void TestContractSourceHasNoOrderedWorkReferences()
        {
            string sourceDir = Path.Combine(RepoRoot(), "Source");
            Assert(Directory.Exists(sourceDir), "Source missing: " + sourceDir);
            List<string> files = new List<string>();
            CollectSourceFiles(sourceDir, files);
            Assert(files.Count > 0, "no files discovered under Source");
            foreach (string file in files)
            {
                string token = FindOrderedWorkToken(File.ReadAllText(file));
                Assert(token == null, "forbidden token '" + token + "' in " + file);
            }
            Assert(FindOrderedWorkToken("OrderedWorkMod.DebugLog(\"x\");") == "OrderedWorkMod",
                "OrderedWork token guard detects references");
            Assert(FindOrderedWorkToken("Abysmal.Framework.Core.UiScrollRules") == null,
                "clean source has no OrderedWork tokens");
        }
    }
}
