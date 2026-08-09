# NavalDLC Null Owner Fix

## What This Mod Does

This mod fixes a critical crash in **NavalDLC v1.2.7** that occurs when a militia party with no owner is processed by the NavalDLC AI behavior system.

### The Bug
- **Error:** `System.NullReferenceException` in `NavalDLCMobilePartyAIModel.GetBestInitiativeBehavior()`
- **Cause:** Militia parties can have null owners, causing a crash when accessing faction-related properties
- **Impact:** Game crash during daily campaign tick

### The Fix
This mod uses Harmony patching to safely handle militia parties with null owners, preventing crashes without modifying NavalDLC.

## Installation

1. Extract to: `Documents/Mount and Blade II Bannerlord/Modules/NavalDLCNullOwnerFix/`
2. Open Bannerlord launcher → Mods
3. Enable **NavalDLC Null Owner Fix**
4. Make sure it loads **AFTER NavalDLC**
5. Start the game

## Features

✓ **Detailed Logging** - Full log file at `Documents/Mount and Blade II Bannerlord/Logs/NavalDLCFix.log`
✓ **No Mod Conflicts** - Uses Harmony reflection to patch without referencing other mods
✓ **Safe** - Only skips processing for broken parties, doesn't affect healthy ones
✓ **Diagnostic** - Logs every prevented crash for debugging

## Log File

Check the log file to see:
- When the patch was applied
- Which parties were skipped
- Any errors encountered

Location: `Documents/Mount and Blade II Bannerlord/Logs/NavalDLCFix.log`

## Compatibility

- **Requires:** Bannerlord.Harmony v2.4.2 or higher
- **Requires:** NavalDLC v1.2.7
- **Game Version:** Bannerlord v1.4.7+

## How It Works

The patch injects safety checks into NavalDLC's `GetBestInitiativeBehavior()` method using Harmony transpiling. When a militia party with a null owner is detected, the method returns early without processing, preventing the crash while maintaining functionality for valid parties.
