import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
RUNS = ROOT / "TMP" / "0.5.8" / "wtw-act-fix-20261217" / "runs"


def load(name):
    return json.loads((RUNS / name / "result.json").read_text(encoding="utf-8"))


def ids(snapshot, field):
    return [value.split("|", 1)[0] for value in snapshot[field]]


def check(condition, message):
    if not condition:
        raise AssertionError(message)
    print("PASS:", message)


baseline = load("baseline-6")
candidate = load("candidate-5")
for name, result in (("baseline-6", baseline), ("candidate-5", candidate)):
    check(result.get("patchesInstalled") is True, f"{name}: CMI patches installed")
    check("fatal" not in result, f"{name}: probe has no fatal error")
    check(result["shinjukuLoaded"] is True, f"{name}: wtw.ShinjukuAct loaded")
    check(result["unfiltered"]["finalCount"] == 4, f"{name}: unfiltered random list has 4 acts")
    check(result["unfiltered"]["finalShinjukuCount"] == 1, f"{name}: unfiltered random list has one ShinjukuAct")
    check(result["isolatedWtw"]["defaultActForIndex0"].startswith("OVERGROWTH|"),
          f"{name}: vanilla index-0 fallback remains available")

check(ids(baseline["isolatedWtw"], "getRandomList")[-1] == "WTW_ACT_SHINJUKU_ACT",
      "baseline: isolating wtw still returns ShinjukuAct in GetRandomList")
check(baseline["isolatedWtw"]["defaultHasShinjuku"] is True,
      "baseline: isolating wtw still returns ShinjukuAct in GetDefaultList")
check(baseline["protectedWtw"]["defaultActForIndex3"].startswith("WTW_ACT_SHINJUKU_ACT|"),
      "baseline: protected wtw act is incorrectly eligible as index-3 fallback")
check(ids(candidate["isolatedWtw"], "getRandomList") == ["OVERGROWTH", "HIVE", "GLORY"],
      "candidate: isolating wtw returns exactly three vanilla acts")
check(ids(candidate["isolatedWtw"], "getDefaultList") == ["OVERGROWTH", "HIVE", "GLORY"],
      "candidate: default-list entry also excludes ShinjukuAct")
check(candidate["isolatedWtw"]["finalCount"] == 3 and candidate["isolatedWtw"]["finalShinjukuCount"] == 0,
      "candidate: GetRandomList has no fourth act when wtw is isolated")
check(candidate["isolatedWtw"]["defaultHasShinjuku"] is False,
      "candidate: GetDefaultList has no fourth act when wtw is isolated")
check(candidate["protectedWtw"]["finalCount"] == 4 and candidate["protectedWtw"]["finalShinjukuCount"] == 1,
      "candidate: protected wtw fourth act remains in GetRandomList")
check(candidate["protectedWtw"]["defaultHasShinjuku"] is True,
      "candidate: protected wtw fourth act remains in GetDefaultList")
check(candidate["isolatedWtw"]["defaultActForIndex3"] == "null",
      "candidate: isolated wtw is not an index-3 fallback")
check(candidate["protectedWtw"]["defaultActForIndex3"] == "null",
      "candidate: protected wtw is not an index-3 fallback for another removed act")
print("ALL ACT ISOLATION PROBE ASSERTIONS PASSED")
