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
    }
}
