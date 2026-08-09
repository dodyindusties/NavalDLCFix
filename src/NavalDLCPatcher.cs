using HarmonyLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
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
                // Setup logging
                _logPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Mount and Blade II Bannerlord",
                    "Logs",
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

                // Apply transpiler patch
                var transpiler = typeof(NavalDLCMobilePartyAIModelPatch).GetMethod("Transpiler");
                _harmonyInstance.Patch(methodInfo, transpiler: new HarmonyMethod(transpiler));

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

    // Patch class - doesn't need to reference NavalDLC types
    public class NavalDLCMobilePartyAIModelPatch
    {
        // Transpiler that injects a null check at the start of the method
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);
            
            // Find the first instruction that loads the first parameter (mobileParty)
            // and insert our null checks before any property access
            var newCodes = new List<CodeInstruction>();
            bool injected = false;

            foreach (var code in codes)
            {
                // Inject check at the very beginning
                if (!injected && code.opcode == OpCodes.Ldarg_1) // Load mobileParty (arg 1, after 'this')
                {
                    // Insert null checks for party properties
                    newCodes.Add(new CodeInstruction(OpCodes.Ldarg_1)); // Load mobileParty
                    newCodes.Add(CodeInstruction.LoadField(typeof(object), nameof(object)));
                    newCodes.Add(new CodeInstruction(OpCodes.Brfalse_S, codes.Count - 1)); // If null, skip to end
                    
                    injected = true;
                }

                newCodes.Add(code);
            }

            return newCodes.AsEnumerable();
        }
    }
}
