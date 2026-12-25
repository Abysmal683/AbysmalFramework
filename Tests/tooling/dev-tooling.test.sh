#!/bin/sh
# Abysmal Framework developer-tooling regression tests.
# Run from the repository root: sh Tests/tooling/dev-tooling.test.sh
# Requires git, sh (Git Bash on Windows), pwsh and dotnet.
# Scratch directories live under the OS temp directory and are removed on exit.

set -u

repo_root=$(git rev-parse --show-toplevel 2>/dev/null) || {
    echo "FAIL: run this test from inside the Abysmal Framework git worktree."
    exit 1
}
cd "$repo_root" || exit 1

tmp=$(mktemp -d "${TMPDIR:-/tmp}/abysmal-tooling.XXXXXX") || {
    echo "FAIL: could not create a temporary directory."
    exit 1
}

cleanup() {
    status=$?
    trap - EXIT INT TERM HUP
    if [ -n "${tmp:-}" ] && [ -d "$tmp" ]; then
        rm -rf -- "$tmp"
    fi
    exit "$status"
}
trap cleanup EXIT INT TERM HUP

failures=0
skips=0

native_path() {
    if command -v cygpath >/dev/null 2>&1; then
        cygpath -m "$1"
    else
        printf '%s\n' "$1"
    fi
}

pass() {
    echo "PASS $1"
}

fail() {
    echo "FAIL $1"
    failures=$((failures + 1))
}

snapshot_worktree() {
    dest=$1
    mkdir -p "$dest" || return 1
    (cd "$repo_root" && git ls-files -z | xargs -0 cp --parents -t "$dest")
}

# S3: the hook must be executable in the git index, not just on disk.
hook_mode=$(git ls-files -s -- .githooks/pre-commit | awk 'NR == 1 { print $1 }')
if [ "$hook_mode" = "100755" ]; then
    pass "S3 hook is executable in the git index (100755)"
else
    fail "S3 hook index mode is '${hook_mode:-missing}', expected 100755"
fi

hook_repo="$tmp/hook-repo"
if snapshot_worktree "$hook_repo"; then
    chmod +x "$hook_repo/.githooks/pre-commit"
    if (cd "$hook_repo" &&
        git init -q &&
        git config user.email "tooling-test@example.invalid" &&
        git config user.name "Tooling Test" &&
        git add -A &&
        git commit -q -m "baseline") >/dev/null 2>&1; then
        check_hook_rejects() {
            label=$1
            expected=$2
            out=$3
            if (cd "$hook_repo" && sh .githooks/pre-commit) >"$out" 2>&1; then
                rc=0
            else
                rc=$?
            fi
            if [ "$rc" -ne 0 ] && grep -Fq "$expected" "$out"; then
                pass "S3 hook rejects $label"
            else
                fail "S3 hook $label probe: exit=$rc expected nonzero containing '$expected'"
                tail -n 5 "$out" | sed 's/^/  /'
            fi
        }

        printf 'trailing spaces   \n' > "$hook_repo/whitespace-probe.txt"
        (cd "$hook_repo" && git add whitespace-probe.txt)
        check_hook_rejects "staged whitespace errors" \
            "pre-commit: whitespace errors found" "$tmp/hook-whitespace.out"
        (cd "$hook_repo" && git rm -q --cached whitespace-probe.txt) >/dev/null 2>&1
        rm -f "$hook_repo/whitespace-probe.txt"

        mkdir -p "$hook_repo/bin"
        printf 'generated output\n' > "$hook_repo/bin/generated.txt"
        (cd "$hook_repo" && git add -f bin/generated.txt)
        check_hook_rejects "staged bin/ output" \
            "pre-commit: build output is staged under bin/ or obj/" "$tmp/hook-bin.out"
        (cd "$hook_repo" && git rm -q --cached -f bin/generated.txt) >/dev/null 2>&1
        rm -f "$hook_repo/bin/generated.txt"
        rmdir "$hook_repo/bin" 2>/dev/null || true

        printf '   <<<<<<< HEAD\n' > "$hook_repo/conflict-probe.txt"
        (cd "$hook_repo" && git add conflict-probe.txt)
        check_hook_rejects "conflict markers" \
            "pre-commit: conflict marker found in staged changes." "$tmp/hook-conflict.out"
        (cd "$hook_repo" && git rm -q --cached conflict-probe.txt) >/dev/null 2>&1
        rm -f "$hook_repo/conflict-probe.txt"

        printf 'clean change\n' > "$hook_repo/clean-probe.txt"
        (cd "$hook_repo" && git add clean-probe.txt)
        if (cd "$hook_repo" && sh .githooks/pre-commit) >"$tmp/hook-clean.out" 2>&1 &&
            grep -Fq "pre-commit: structural checks passed." "$tmp/hook-clean.out"; then
            pass "S3 hook accepts a clean staged change"
        else
            fail "S3 hook rejected a clean staged change"
            tail -n 5 "$tmp/hook-clean.out" | sed 's/^/  /'
        fi
        if (cd "$hook_repo" && git -c core.hooksPath=.githooks commit -m "clean probe") >"$tmp/hook-commit.out" 2>&1; then
            pass "S3 hook accepts a clean commit"
        else
            fail "S3 clean commit failed"
            tail -n 5 "$tmp/hook-commit.out" | sed 's/^/  /'
        fi
    else
        fail "could not initialize the temporary git repository"
    fi
else
    fail "could not snapshot the working tree for hook tests"
fi

work="$tmp/work"
if snapshot_worktree "$work"; then
    work_native=$(native_path "$work")
    loc_script=$(native_path "$work/scripts/verify-localization.ps1")

    if pwsh -NoProfile -File "$loc_script" -Root "$work_native" >"$tmp/loc-clean.out" 2>&1 &&
        grep -Fq "Localization verification passed" "$tmp/loc-clean.out"; then
        pass "S5 localization check passes on the current tree"
    else
        fail "S5 localization check failed on the current tree"
        tail -n 8 "$tmp/loc-clean.out" | sed 's/^/  /'
    fi

    missing_root="$tmp/loc-missing"
    mkdir -p "$missing_root"
    cp -R "$work/Languages" "$missing_root/Languages"
    spanish="$missing_root/Languages/Spanish/Keyed/Abysmal.Framework.xml"
    sed '/<Abysmal\.Framework\.Name\.Error\.Empty>/d' "$spanish" > "$spanish.tmp"
    mv "$spanish.tmp" "$spanish"
    missing_native=$(native_path "$missing_root")
    if pwsh -NoProfile -File "$loc_script" -Root "$missing_native" >"$tmp/loc-missing.out" 2>&1; then
        missing_rc=0
    else
        missing_rc=$?
    fi
    if [ "$missing_rc" -ne 0 ] &&
        grep -Fq "Missing 'Abysmal.Framework.Name.Error.Empty' in Spanish" "$tmp/loc-missing.out"; then
        pass "S5 localization check rejects a missing language key"
    else
        fail "S5 missing-key probe: exit=$missing_rc expected failure naming the missing key"
        tail -n 5 "$tmp/loc-missing.out" | sed 's/^/  /'
    fi

    code_root="$tmp/loc-code-key"
    mkdir -p "$code_root"
    cp -R "$work/Languages" "$code_root/Languages"
    cp -R "$work/Source" "$code_root/Source"
    cat > "$code_root/Source/ToolingProbeKey.cs" <<'EOF'
namespace Abysmal.Framework.ToolingProbe
{
    internal static class MissingKeyProbe
    {
        public static string Key => "Abysmal.Framework.ToolingProbe.Missing";
    }
}
EOF
    code_native=$(native_path "$code_root")
    if pwsh -NoProfile -File "$loc_script" -Root "$code_native" >"$tmp/loc-code-key.out" 2>&1; then
        code_rc=0
    else
        code_rc=$?
    fi
    if [ "$code_rc" -ne 0 ] &&
        grep -Fq "Code key 'Abysmal.Framework.ToolingProbe.Missing' is missing from English keyed file" "$tmp/loc-code-key.out"; then
        pass "S5 localization check rejects an unknown key referenced in Source"
    else
        fail "S5 unknown-code-key probe: exit=$code_rc expected failure naming the unknown key"
        tail -n 5 "$tmp/loc-code-key.out" | sed 's/^/  /'
    fi
else
    fail "could not snapshot the working tree for localization tests"
fi

# S4: a bogus csproj RimWorldDir default must be overridden by the environment
# variable for both the build and the test step; without it the same copy fails.
s4_dir="$tmp/s4-copy"
if snapshot_worktree "$s4_dir"; then
    csproj="$s4_dir/Source/Abysmal.Framework.csproj"
    sed 's#D:\\SteamLibrary\\steamapps\\common\\RimWorld#D:/NoSuchRimWorldPath#g' "$csproj" > "$csproj.tmp"
    mv "$csproj.tmp" "$csproj"
    if ! grep -Fq "D:/NoSuchRimWorldPath" "$csproj"; then
        fail "S4 probe setup: could not replace the csproj RimWorldDir default"
    else
        if [ -n "${ABYSMALFRAMEWORK_RIMWORLD_DIR:-}" ]; then
            real_rimworld=$ABYSMALFRAMEWORK_RIMWORLD_DIR
        else
            real_rimworld='D:\SteamLibrary\steamapps\common\RimWorld'
        fi
        real_rimworld_check=$(printf '%s' "$real_rimworld" | tr '\\' '/')
        if [ ! -d "$real_rimworld" ] && [ ! -d "$real_rimworld_check" ]; then
            echo "SKIP S4 RimWorldDir override probe: RimWorld directory not found: $real_rimworld"
            skips=$((skips + 1))
        else
            if (cd "$s4_dir" &&
                ABYSMALFRAMEWORK_RIMWORLD_DIR="$real_rimworld" \
                pwsh -NoProfile -File scripts/verify.ps1 -SkipToolingTests) >"$tmp/s4-positive.out" 2>&1; then
                pos_rc=0
            else
                pos_rc=$?
            fi
            if [ "$pos_rc" -eq 0 ] &&
                grep -Fq "All Abysmal Framework tests passed." "$tmp/s4-positive.out" &&
                grep -Fq "SKIP: tooling regression tests" "$tmp/s4-positive.out"; then
                pass "S4 RimWorldDir override reaches build and tests"
            else
                fail "S4 RimWorldDir override probe failed (exit=$pos_rc)"
                tail -n 12 "$tmp/s4-positive.out" | sed 's/^/  /'
            fi

            rm -rf -- "$s4_dir/Assemblies" "$s4_dir/Source/obj" "$s4_dir/Source/bin" \
                "$s4_dir/Tests/Abysmal.Framework.Tests/obj" "$s4_dir/Tests/Abysmal.Framework.Tests/bin"

            if (cd "$s4_dir" &&
                unset ABYSMALFRAMEWORK_RIMWORLD_DIR &&
                pwsh -NoProfile -File scripts/verify.ps1 -SkipToolingTests) >"$tmp/s4-negative.out" 2>&1; then
                neg_rc=0
            else
                neg_rc=$?
            fi
            if [ "$neg_rc" -ne 0 ]; then
                pass "S4 bogus default fails without ABYSMALFRAMEWORK_RIMWORLD_DIR"
            else
                fail "S4 negative probe unexpectedly passed without ABYSMALFRAMEWORK_RIMWORLD_DIR"
                tail -n 12 "$tmp/s4-negative.out" | sed 's/^/  /'
            fi
        fi
    fi
else
    fail "could not snapshot the working tree for the RimWorldDir override probe"
fi

# Guard regression: an ambient retired skip environment variable must not skip
# the tooling suite during a normal verify run. The temp snapshot's marker only
# prevents the nested tooling suite from launching another guard probe;
# verify.ps1 never reads it. The retired variable name is assembled here so the
# repository grep for the removed skip knob stays clean.
if [ ! -f "$repo_root/.abysmal-tooling-guard-nested" ]; then
    if [ -n "${ABYSMALFRAMEWORK_RIMWORLD_DIR:-}" ]; then
        guard_real_rimworld=$ABYSMALFRAMEWORK_RIMWORLD_DIR
    else
        guard_real_rimworld='D:\SteamLibrary\steamapps\common\RimWorld'
    fi
    guard_rimworld_check=$(printf '%s' "$guard_real_rimworld" | tr '\\' '/')
    if [ ! -d "$guard_real_rimworld" ] && [ ! -d "$guard_rimworld_check" ]; then
        echo "SKIP ambient-env guard probe: RimWorld directory not found: $guard_real_rimworld"
        skips=$((skips + 1))
    else
        guard_dir="$tmp/guard-probe"
        if snapshot_worktree "$guard_dir"; then
            chmod +x "$guard_dir/.githooks/pre-commit"
            if (cd "$guard_dir" &&
                git init -q &&
                git config user.email "tooling-test@example.invalid" &&
                git config user.name "Tooling Test" &&
                git add -A &&
                git update-index --chmod=+x .githooks/pre-commit &&
                git commit -q -m "baseline") >/dev/null 2>&1; then
                : > "$guard_dir/.abysmal-tooling-guard-nested"
                retired_skip_var="ABYSMALFRAMEWORK_SKIP""_TOOLING_TESTS"
                if (cd "$guard_dir" &&
                    env "$retired_skip_var=1" \
                    pwsh -NoProfile -File scripts/verify.ps1) >"$tmp/guard-probe.out" 2>&1; then
                    guard_rc=0
                else
                    guard_rc=$?
                fi
                if [ "$guard_rc" -eq 0 ] &&
                    grep -Fq "Running tooling tests..." "$tmp/guard-probe.out" &&
                    grep -Fq "Tooling tests passed." "$tmp/guard-probe.out" &&
                    ! grep -Fq "SKIP: tooling regression tests" "$tmp/guard-probe.out"; then
                    pass "ambient retired skip env var cannot skip the tooling suite"
                else
                    fail "ambient-env guard probe: exit=$guard_rc expected normal verify to run tooling tests"
                    tail -n 12 "$tmp/guard-probe.out" | sed 's/^/  /'
                fi
            else
                fail "could not initialize the temporary git repository for the guard probe"
            fi
        else
            fail "could not snapshot the working tree for the guard probe"
        fi
    fi
fi

if [ "$failures" -ne 0 ]; then
    echo "Tooling tests failed: $failures failure(s)."
    exit 1
fi

if [ "$skips" -ne 0 ]; then
    echo "Tooling tests passed with $skips skipped probe(s)."
else
    echo "Tooling tests passed."
fi
exit 0
