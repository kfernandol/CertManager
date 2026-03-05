using CertManager.Models;
using CertManager.Services;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace CertManager
{
    public partial class Form1 : Form
    {
        private X509Certificate2? _cert;
        private List<ConnEntry> _entries = new();
        private bool _isDirty = false;
        private int _editingIndex = -1;

        public Form1()
        {
            InitializeComponent();
            dtpExpiry.MinDate = DateTime.Now.AddDays(1);
            dtpExpiry.Value = DateTime.Now.AddDays(1);
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private RegistryScope Scope =>
            cboScope.SelectedIndex == 1 ? RegistryScope.LocalMachine : RegistryScope.CurrentUser;

        private StoreLocation CertStoreLocation =>
            chkCertScope.Checked ? StoreLocation.LocalMachine : StoreLocation.CurrentUser;

        private string RegFolder => string.IsNullOrWhiteSpace(txtRegFolder.Text) ? "SecureConnString" : txtRegFolder.Text.Trim();
        private string RegSubKey => string.IsNullOrWhiteSpace(txtRegSubKey.Text) ? "Connections" : txtRegSubKey.Text.Trim();

        private void SetStatus(string msg) => lblStatus.Text = msg;
        private void Warn(string msg) => MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private void ShowError(Exception ex) => MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        private void MarkDirty() => _isDirty = true;

        private void UpdateCertStatus()
        {
            if (_cert == null)
            {
                lblCertStatus.Text = "No certificate loaded";
                lblCertStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            var daysLeft = (_cert.NotAfter - DateTime.Now).Days;
            if (daysLeft <= 30)
            {
                lblCertStatus.Text = $"⚠ {_cert.GetNameInfo(X509NameType.SimpleName, false)}  |  Expires in {daysLeft} days ({_cert.NotAfter:yyyy-MM-dd})";
                lblCertStatus.ForeColor = System.Drawing.Color.OrangeRed;
            }
            else
            {
                lblCertStatus.Text = $"✔ {_cert.GetNameInfo(X509NameType.SimpleName, false)}  |  Expires: {_cert.NotAfter:yyyy-MM-dd}";
                lblCertStatus.ForeColor = System.Drawing.Color.Green;
            }
        }

        private void RefreshList()
        {
            var idx = listEntries.SelectedIndex;
            listEntries.Items.Clear();
            foreach (var e in _entries) listEntries.Items.Add(e);
            if (idx >= 0 && idx < listEntries.Items.Count) listEntries.SelectedIndex = idx;
        }

        private ConnEntry? SelectedEntry => listEntries.SelectedItem as ConnEntry;

        private string BuildDistinguishedName() =>
            string.Join(", ", new[]
            {
                string.IsNullOrWhiteSpace(txtCN.Text) ? null : $"CN={txtCN.Text.Trim()}",
                string.IsNullOrWhiteSpace(txtO.Text)  ? null : $"O={txtO.Text.Trim()}",
                string.IsNullOrWhiteSpace(txtC.Text)  ? null : $"C={txtC.Text.Trim().ToUpper()}"
            }.Where(x => x != null));

        private void PopulateDnFields(string subject)
        {
            txtCN.Clear(); txtO.Clear(); txtC.Clear();
            foreach (var part in subject.Split(','))
            {
                var kv = part.Trim().Split('=');
                if (kv.Length != 2) continue;
                switch (kv[0].Trim().ToUpper())
                {
                    case "CN": txtCN.Text = kv[1].Trim(); break;
                    case "O": txtO.Text = kv[1].Trim(); break;
                    case "C": txtC.Text = kv[1].Trim(); break;
                }
            }
        }

        // ── Certificate — Create / Install ────────────────────────────────

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCN.Text)) { Warn("Common Name (CN) is required."); return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { Warn("Enter a password."); return; }
            try
            {
                var pfxBytes = CertificateService.Create(txtPassword.Text, BuildDistinguishedName(), dtpExpiry.Value);
                using var dlg = new SaveFileDialog { Filter = "PFX|*.pfx", FileName = "secure_conn.pfx" };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(dlg.FileName, pfxBytes);
                    SetStatus($"Certificate saved: {dlg.FileName}");
                    MessageBox.Show("Certificate created.\nNow install it into the Store.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnInstall_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { Warn("Enter the certificate password."); return; }
            using var dlg = new OpenFileDialog { Filter = "PFX|*.pfx" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                var thumbprint = CertificateService.Install(dlg.FileName, txtPassword.Text, chkNonExportable.Checked, CertStoreLocation);
                txtThumbprint.Text = thumbprint;
                _cert = CertificateService.LoadFromStore(thumbprint, CertStoreLocation);
                UpdateCertStatus();
                var msg = !chkNonExportable.Checked
                    ? "Private key is NON-EXPORTABLE.\nYou can safely delete the .pfx file."
                    : "Private key is EXPORTABLE. Keep the .pfx secure.";
                SetStatus($"Installed | {thumbprint[..16]}...");
                MessageBox.Show($"Certificate installed.\n\n{msg}", "Installed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Certificate — Load ────────────────────────────────────────────

        private void btnLoadFromStore_Click(object sender, EventArgs e)
        {
            if (listCerts.SelectedItem is not X509Certificate2 selected) { Warn("Select a certificate from the list."); return; }
            try
            {
                _cert = CertificateService.LoadFromStore(selected.Thumbprint, CertStoreLocation);
                txtThumbprint.Text = _cert.Thumbprint;
                PopulateDnFields(_cert.Subject);
                dtpExpiry.Value = _cert.NotAfter > dtpExpiry.MinDate ? _cert.NotAfter : dtpExpiry.MinDate;
                UpdateCertStatus();
                SetStatus("Certificate loaded from store.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnLoadFromPfx_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { Warn("Enter the certificate password."); return; }
            using var dlg = new OpenFileDialog { Filter = "PFX|*.pfx" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                _cert = CertificateService.LoadFromPfx(dlg.FileName, txtPassword.Text);
                txtThumbprint.Text = _cert.Thumbprint;
                PopulateDnFields(_cert.Subject);
                dtpExpiry.Value = _cert.NotAfter > dtpExpiry.MinDate ? _cert.NotAfter : dtpExpiry.MinDate;
                UpdateCertStatus();
                SetStatus("Certificate loaded from .pfx.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Certificate — Search store ─────────────────────────────────────

        private void txtCertSearch_TextChanged(object sender, EventArgs e)
        {
            listCerts.Items.Clear();
            var query = txtCertSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) return;

            using var store = new X509Store(StoreName.My, CertStoreLocation);
            store.Open(OpenFlags.ReadOnly);
            foreach (var cert in store.Certificates)
            {
                var name = cert.GetNameInfo(X509NameType.SimpleName, false);
                if (name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    cert.Thumbprint.Contains(query, StringComparison.OrdinalIgnoreCase))
                    listCerts.Items.Add(cert);
            }
        }

        // ── Certificate — Delete ──────────────────────────────────────────

        private void btnDeleteCert_Click(object sender, EventArgs e)
        {
            if (listCerts.SelectedItem is not X509Certificate2 selected) { Warn("Select a certificate to delete."); return; }
            var name = selected.GetNameInfo(X509NameType.SimpleName, false);
            if (MessageBox.Show($"Delete '{name}' from the store?\nThis cannot be undone.", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var store = new X509Store(StoreName.My, CertStoreLocation);
                store.Open(OpenFlags.ReadWrite);
                store.Remove(selected);
                listCerts.Items.Remove(selected);
                if (_cert?.Thumbprint == selected.Thumbprint) { _cert = null; UpdateCertStatus(); }
                SetStatus($"Certificate '{name}' deleted.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Entries — Add / Edit ──────────────────────────────────────────

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_cert == null) { Warn("Load a certificate first."); return; }
            if (string.IsNullOrWhiteSpace(txtName.Text)) { Warn("Enter a name (e.g. QA01)."); return; }
            if (string.IsNullOrWhiteSpace(txtConnString.Text)) { Warn("Enter the connection string."); return; }

            var name = txtName.Text.Trim();
            if (_editingIndex < 0 && _entries.Any(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            { Warn($"An entry named '{name}' already exists."); return; }

            try
            {
                var entry = new ConnEntry
                {
                    Name = name,
                    EncryptedData = CertificateService.Encrypt(txtConnString.Text, _cert),
                    Notes = txtNotes.Text.Trim(),
                    Source = EntrySource.Memory
                };

                if (_editingIndex >= 0) { _entries[_editingIndex] = entry; _editingIndex = -1; btnAdd.Text = "Add & Encrypt"; }
                else _entries.Add(entry);

                _entries = _entries.OrderBy(x => x.Name).ToList();
                txtConnString.Clear(); // clear plain text immediately after encrypting
                txtName.Clear();
                txtNotes.Clear();
                txtDecrypted.Clear();
                MarkDirty();
                RefreshList();
                SetStatus($"Entry '{name}' saved.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (SelectedEntry == null) { Warn("Select an entry to edit."); return; }
            _editingIndex = listEntries.SelectedIndex;
            txtName.Text = SelectedEntry.Name;
            txtNotes.Text = SelectedEntry.Notes;
            txtConnString.Clear();
            btnAdd.Text = "Save Edit";
            SetStatus($"Editing '{SelectedEntry.Name}' — enter the new connection string and click Save Edit.");
        }

        private void btnDuplicate_Click(object sender, EventArgs e)
        {
            if (SelectedEntry == null) { Warn("Select an entry to duplicate."); return; }
            var copy = new ConnEntry
            {
                Name = SelectedEntry.Name + "_copy",
                EncryptedData = SelectedEntry.EncryptedData,
                Notes = SelectedEntry.Notes,
                Source = EntrySource.Memory
            };
            _entries.Add(copy);
            _entries = _entries.OrderBy(x => x.Name).ToList();
            MarkDirty();
            RefreshList();
            SetStatus($"Duplicated as '{copy.Name}'.");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (SelectedEntry == null) { Warn("Select an entry."); return; }
            var name = SelectedEntry.Name;
            if (MessageBox.Show($"Remove '{name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _entries.Remove(SelectedEntry);
            txtDecrypted.Clear();
            MarkDirty();
            RefreshList();
            SetStatus($"Entry '{name}' removed.");
        }

        // ── Entries — Decrypt / Copy ──────────────────────────────────────

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (_cert == null) { Warn("Load a certificate first."); return; }
            if (SelectedEntry == null) { Warn("Select an entry."); return; }
            try { txtDecrypted.Text = CertificateService.Decrypt(SelectedEntry.EncryptedData, _cert); SetStatus($"Decrypted: {SelectedEntry.Name}"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnCopyDecrypted_Click(object sender, EventArgs e)
        {
            if (_cert == null) { Warn("Load a certificate first."); return; }
            if (SelectedEntry == null) { Warn("Select an entry."); return; }
            try
            {
                Clipboard.SetText(CertificateService.Decrypt(SelectedEntry.EncryptedData, _cert));
                txtDecrypted.Clear();
                SetStatus("Copied to clipboard (not shown on screen).");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void listEntries_SelectedIndexChanged(object sender, EventArgs e) => txtDecrypted.Clear();

        // ── Storage — Registry ────────────────────────────────────────────

        private void btnSaveRegistry_Click(object sender, EventArgs e)
        {
            if (_entries.Count == 0) { Warn("No entries to save."); return; }
            try
            {
                foreach (var entry in _entries)
                    StorageService.SaveToRegistry(entry, Scope, RegFolder, RegSubKey);
                _isDirty = false;
                SetStatus($"Saved {_entries.Count} entries → HKEY\\SOFTWARE\\{RegFolder}\\{RegSubKey}");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnLoadRegistry_Click(object sender, EventArgs e)
        {
            try
            {
                var names = StorageService.ListFromRegistry(Scope, RegFolder, RegSubKey);
                if (names.Count == 0) { Warn($"No entries found at SOFTWARE\\{RegFolder}\\{RegSubKey}"); return; }

                var loaded = names.Select(n => new ConnEntry
                {
                    Name = n,
                    EncryptedData = StorageService.LoadFromRegistry(n, Scope, RegFolder, RegSubKey),
                    Source = EntrySource.Registry
                }).ToList();

                MergeOrReplace(loaded);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Storage — .reg ────────────────────────────────────────────────

        private void btnExportReg_Click(object sender, EventArgs e)
        {
            if (_entries.Count == 0) { Warn("No entries to export."); return; }
            using var dlg = new SaveFileDialog { Filter = "Registry|*.reg", FileName = "connections.reg" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try { StorageService.ExportToReg(_entries, dlg.FileName, Scope, RegFolder, RegSubKey); SetStatus($"Exported: {dlg.FileName}"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnImportReg_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Registry|*.reg" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                var imported = StorageService.ImportFromReg(dlg.FileName);
                imported.ForEach(x => x.Source = EntrySource.File);
                MergeOrReplace(imported);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Storage — .bin ────────────────────────────────────────────────

        private void btnSaveBin_Click(object sender, EventArgs e)
        {
            if (_entries.Count == 0) { Warn("No entries to save."); return; }
            using var dlg = new SaveFileDialog { Filter = "Binary|*.bin", FileName = "connections.bin" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try { StorageService.SaveToBin(_entries, dlg.FileName); _isDirty = false; SetStatus($"Saved: {dlg.FileName}"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnLoadBin_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Binary|*.bin" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                var loaded = StorageService.LoadFromBin(dlg.FileName);
                loaded.ForEach(x => x.Source = EntrySource.File);
                MergeOrReplace(loaded);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Merge or Replace ──────────────────────────────────────────────

        private void MergeOrReplace(List<ConnEntry> incoming)
        {
            if (_entries.Count > 0)
            {
                var result = MessageBox.Show(
                    "Yes = Replace all\nNo = Merge (skip duplicates)\nCancel = Abort",
                    "Load entries", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes) _entries = incoming;
                else foreach (var entry in incoming)
                        if (!_entries.Any(x => x.Name.Equals(entry.Name, StringComparison.OrdinalIgnoreCase)))
                            _entries.Add(entry);
            }
            else _entries = incoming;

            _entries = _entries.OrderBy(x => x.Name).ToList();
            MarkDirty();
            RefreshList();
            SetStatus($"Loaded {incoming.Count} entries.");
        }

        // ── Form close ────────────────────────────────────────────────────

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isDirty && MessageBox.Show("You have unsaved entries. Close anyway?", "Unsaved changes",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
