using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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
    }
}
