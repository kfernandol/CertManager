using CertManager.Models;
using CertManager.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CertManager.Services
{
    public enum RegistryScope { CurrentUser, LocalMachine }

    public static class StorageService
    {
        private const string BinMagic = "SCSBIN01";

        // ── Registry ───────────────────────────────────────────────────────

        public static void SaveToRegistry(ConnEntry entry, RegistryScope scope, string folder, string subKey)
        {
            using var key = GetHive(scope).CreateSubKey($@"SOFTWARE\{folder}\{subKey}", writable: true);
            key.SetValue(entry.Name, entry.EncryptedData, RegistryValueKind.String);
        }

        public static string LoadFromRegistry(string name, RegistryScope scope, string folder, string subKey)
        {
            using var key = GetHive(scope).OpenSubKey($@"SOFTWARE\{folder}\{subKey}")
                ?? throw new Exception($"No entries found in registry ({scope}).");

            var value = key.GetValue(name) as string;
            if (string.IsNullOrEmpty(value)) throw new Exception($"Entry '{name}' not found.");
            return value;
        }

        public static List<string> ListFromRegistry(RegistryScope scope, string folder, string subKey)
        {
            using var key = GetHive(scope).OpenSubKey($@"SOFTWARE\{folder}\{subKey}");
            return key == null ? new List<string>() : new List<string>(key.GetValueNames());
        }

        public static void DeleteFromRegistry(string name, RegistryScope scope, string folder, string subKey)
        {
            using var key = GetHive(scope).OpenSubKey($@"SOFTWARE\{folder}\{subKey}", writable: true);
            key?.DeleteValue(name, throwOnMissingValue: false);
        }

        // ── .reg file ─────────────────────────────────────────────────────

        public static void ExportToReg(List<ConnEntry> entries, string filePath, RegistryScope scope, string folder, string subKey)
        {
            var hive = scope == RegistryScope.LocalMachine ? "HKEY_LOCAL_MACHINE" : "HKEY_CURRENT_USER";
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("Windows Registry Editor Version 5.00");
            sb.AppendLine();
            sb.AppendLine($@"[{hive}\SOFTWARE\{folder}\{subKey}]");

            foreach (var entry in entries)
            {
                var escaped = entry.EncryptedData.Replace(@"\", @"\\").Replace("\"", "\\\"");
                sb.AppendLine($"\"{entry.Name}\"=\"{escaped}\"");
            }

            File.WriteAllText(filePath, sb.ToString(), System.Text.Encoding.Unicode);
        }

        // Uses reg.exe instead of regedit.exe — no UAC prompt for HKCU entries
        public static List<ConnEntry> ImportFromReg(string filePath)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "reg.exe",
                Arguments = $"import \"{filePath}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };

            var process = System.Diagnostics.Process.Start(psi)!;
            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new Exception($"reg.exe import failed (exit {process.ExitCode}): {process.StandardError.ReadToEnd()}");

            return ParseEntriesFromRegFile(filePath);
        }

        private static List<ConnEntry> ParseEntriesFromRegFile(string filePath)
        {
            var entries = new List<ConnEntry>();
            var lines = File.ReadAllLines(filePath, System.Text.Encoding.Unicode);

            foreach (var line in lines)
            {
                if (!line.StartsWith("\"")) continue;
                var eqIdx = line.IndexOf("\"=\"");
                if (eqIdx < 0) continue;

                var name = line[1..eqIdx];
                var start = eqIdx + 3;
                var end = line.LastIndexOf('"');
                if (end <= start) continue;

                var value = line[start..end]
                    .Replace("\\\"", "\"")
                    .Replace(@"\\", @"\");

                entries.Add(new ConnEntry { Name = name, EncryptedData = value });
            }

            return entries;
        }

        // ── .bin file ─────────────────────────────────────────────────────

        public static void SaveToBin(List<ConnEntry> entries, string filePath)
        {
            var json = JsonSerializer.Serialize(entries);
            var magic = System.Text.Encoding.UTF8.GetBytes(BinMagic);
            var data = System.Text.Encoding.UTF8.GetBytes(json);

            using var fs = File.Create(filePath);
            fs.Write(magic, 0, magic.Length);
            fs.Write(data, 0, data.Length);
        }

        public static List<ConnEntry> LoadFromBin(string filePath)
        {
            var raw = File.ReadAllBytes(filePath);
            var magic = System.Text.Encoding.UTF8.GetBytes(BinMagic);

            if (raw.Length < magic.Length) throw new Exception("Invalid .bin file.");
            for (int i = 0; i < magic.Length; i++)
                if (raw[i] != magic[i]) throw new Exception("Invalid .bin file header.");

            var json = System.Text.Encoding.UTF8.GetString(raw, magic.Length, raw.Length - magic.Length);
            return JsonSerializer.Deserialize<List<ConnEntry>>(json) ?? new();
        }

        // ── Helper ────────────────────────────────────────────────────────

        private static RegistryKey GetHive(RegistryScope scope) =>
            scope == RegistryScope.LocalMachine ? Registry.LocalMachine : Registry.CurrentUser;
    }
}