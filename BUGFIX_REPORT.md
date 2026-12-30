# Bug-fix report
**No bug in the original APK has been reproduced or fixed.** It was not run; it is an IL2CPP build (Unity 2021.3.12f1), so its C# source is not in the APK. This remake is new code and does not patch it.

Seen by name only (behavior unknown): MoneyChanceTable, CalculateMoneyChance, CheckBet, BetSlider, INITIAL_MONEY, rewarded ads, daily rewards. Colors: Asul, Berde, Dilaw, Pula, Puti, Rosas.

Designed against (untested): overflow (BigInteger), number grouping, corrupted or truncated saves (validation and backup), double taps during a roll, notches and small screens (safe area and scaling).

Please send steps or screenshots for the bugs you see in the original.

## Version 2 (found by reading the code; fixes not yet compiled or run)
1. Save accepted scores that Load rejected (over 1,000 digits, or negative). Both now share one limit; score stops at the maximum.
2. An interrupted save could leave the newest score only in .tmp, and Load used the older backup.
3. A temporary read error was treated as zero, so the next save could overwrite a good score.
4. Very long scores could be clipped.
5. Selected color and matching dice were not clearly marked.
