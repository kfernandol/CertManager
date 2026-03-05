using System;
using System.Collections.Generic;
using System.Text;

namespace CertManager.Models
{
    public enum EntrySource { Memory, Registry, File }

    public class ConnEntry
    {
        public string Name { get; set; } = string.Empty;
        public string EncryptedData { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public EntrySource Source { get; set; } = EntrySource.Memory;

        private string SourceIcon => Source switch
        {
            EntrySource.Registry => "[R]",
            EntrySource.File => "[F]",
            _ => "[M]"
        };

        public override string ToString() =>
            $"{SourceIcon}  {Name}" + (string.IsNullOrWhiteSpace(Notes) ? "" : $"  — {Notes}");
    }
}
