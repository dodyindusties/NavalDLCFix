# Installation Instructions

## Step 1: Extract Files

Extract the `NavalDLCNullOwnerFix` folder to:
```
C:\Users\[YourUsername]\Documents\Mount and Blade II Bannerlord\Modules\
```

## Step 2: Enable in Launcher

1. Open **Bannerlord Launcher**
2. Click **Mods**
3. Find and **check NavalDLC Null Owner Fix**
4. Verify load order:
   - **NavalDLC** should load BEFORE
   - **NavalDLC Null Owner Fix** should load AFTER
5. Click **Play**

## Step 3: Verify Installation

After launching:
1. Check log file: `Documents/Mount and Blade II Bannerlord/Logs/NavalDLCFix.log`
2. Look for: **"✓ Harmony patches successfully applied"**
3. If you see this, the patch is active!

## Folder Structure

After extraction:
```
NavalDLCNullOwnerFix/
├── SubModule.xml
├── bin/
│   └── Win64_Shipping_Client/
│       └── NavalDLCFix.dll
├── README.md
└── INSTALL.md
```

## Troubleshooting

**Mod not showing in launcher?**
- Verify folder location is correct
- Restart launcher
- Check SubModule.xml exists

**Still crashing?**
- Check NavalDLCFix.log for error details
- Make sure Bannerlord.Harmony is enabled
- Verify load order (NavalDLC before this fix)

**NavalDLC assembly not found error?**
- Make sure NavalDLC is enabled in mod list
- Restart the launcher
- Check your mod list for conflicts

## Uninstall

Simply delete the `NavalDLCNullOwnerFix` folder from your Modules directory.
