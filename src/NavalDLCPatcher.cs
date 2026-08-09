using HarmonyLib;
using System;
using System.IO;
using System.Linq;
using TaleWorlds.Library;

namespace NavalDLCFix
{
    public static class NavalDLCPatcher
    {
        private static Harmony _harmonyInstance;
        private static string _logPath;
        private static int _patchCount = 0;

        public static void ApplyPatches()
        {
            try
            {
                // Setup logging - use Bannerlord's ModLogs directory
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                _logPath = Path.Combine(
                    documentsPath,
                    "Mount and Blade II Bannerlord",
                    "Configs",
                    "ModLogs",
                    "NavalDLCFix.log"
                );

                Directory.CreateDirectory(Path.GetDirectoryName(_logPath));
                LogMessage("=== NavalDLCFix Patch Applied ===");
                LogMessage($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                LogMessage($"Fixing NavalDLC GetBestInitiativeBehavior null owner crash...");

                _harmonyInstance = new Harmony("com.navalfix.patch");
                
                // Patch using reflection to avoid needing NavalDLC reference
                var navaldlcAssembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "NavalDLC");
                
                if (navaldlcAssembly == null)
                {
                    LogMessage("✗ NavalDLC assembly not found! Make sure NavalDLC is loaded first.");
                    return;
                }

                var modelType = navaldlcAssembly.GetType("NavalDLC.GameComponents.NavalDLCMobilePartyAIModel");
                var methodInfo = modelType?.GetMethod("GetBestInitiativeBehavior");

                if (methodInfo == null)
                {
                    LogMessage("✗ GetBestInitiativeBehavior method not found!");
                    return;
                }

                // Apply prefix patch - this runs before the method
                var prefixMethod = typeof(NavalDLCMobilePartyAIModelPatch).GetMethod("Prefix");
                _harmonyInstance.Patch(methodInfo, prefix: new HarmonyMethod(prefixMethod));

                LogMessage("✓ Harmony patches successfully applied");
                LogMessage("Listening for null owner parties...");
            }
            catch (Exception ex)
            {
                LogMessage($"✗ ERROR applying patches: {ex.Message}");
                LogMessage($"Stack trace: {ex.StackTrace}");
            }
        }

        public static void LogMessage(string message)
        {
            try
            {
                string timestampedMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
                File.AppendAllText(_logPath, timestampedMessage + Environment.NewLine);
                Debug.Print($"[NavalDLCFix] {message}");
            }
            catch { }
        }

        public static void OnNullOwnerPartyDetected(string partyName)
        {
            _patchCount++;
            string message = $"Skipped null owner party: {partyName} - Total skipped: {_patchCount}";
            LogMessage(message);
        }
    }

    // Patch class - uses Prefix instead of Transpiler
    public class NavalDLCMobilePartyAIModelPatch
    {
        // Prefix runs BEFORE the original method
        // If it returns false, the original method is skipped
        public static bool Prefix(object mobileParty)
        {
            try
            {
                // Get the Owner property
                var ownerProperty = mobileParty.GetType().GetProperty("Owner");
                if (ownerProperty == null)
                    return true; // Property not found, run original method
                
                var owner = ownerProperty.GetValue(mobileParty);
                
                // If owner is null, skip processing
                if (owner == null)
                {
                    var nameProperty = mobileParty.GetType().GetProperty("Name");
                    var partyName = nameProperty?.GetValue(mobileParty)?.ToString() ?? "Unknown";
                    NavalDLCPatcher.OnNullOwnerPartyDetected(partyName);
                    return false; // Skip the original method
                }
                
                return true; // Owner exists, run original method
            }
            catch (Exception ex)
            {
                NavalDLCPatcher.LogMessage($"Error in prefix: {ex.Message}");
                return true; // On error, run original method
            }
        }
    }
}
