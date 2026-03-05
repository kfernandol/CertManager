using CertManager.Services;
using System.Security.Cryptography.X509Certificates;

namespace CertManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Certificate
        private System.Windows.Forms.GroupBox grpCert, grpCertInfo, grpCertOptions, grpCertLoad, grpCertSearch;
        private System.Windows.Forms.Label lblCN, lblO, lblC, lblPassword, lblExpiry, lblCertStatus;
        private System.Windows.Forms.TextBox txtCN, txtO, txtC, txtPassword, txtThumbprint, txtCertSearch;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.CheckBox chkNonExportable, chkCertScope;
        private System.Windows.Forms.Button btnCreate, btnInstall, btnLoadFromPfx, btnLoadFromStore, btnDeleteCert;
        private System.Windows.Forms.ListBox listCerts;

        // Entries
        private System.Windows.Forms.GroupBox grpEntries;
        private System.Windows.Forms.Label lblName, lblConnString, lblNotes;
        private System.Windows.Forms.TextBox txtName, txtConnString, txtDecrypted, txtNotes;
        private System.Windows.Forms.Button btnAdd, btnEdit, btnDuplicate, btnRemove, btnDecrypt, btnCopyDecrypted;
        private System.Windows.Forms.ListBox listEntries;

        // Storage
        private System.Windows.Forms.GroupBox grpStorage;
        private System.Windows.Forms.Label lblScope;
        private System.Windows.Forms.ComboBox cboScope;
        private System.Windows.Forms.TextBox txtRegFolder, txtRegSubKey;
        private System.Windows.Forms.Button btnSaveRegistry, btnLoadRegistry, btnExportReg, btnImportReg, btnSaveBin, btnLoadBin;

        // Status
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpCert = new GroupBox();
            grpCertInfo = new GroupBox();
            lblCN = new Label();
            txtCN = new TextBox();
            lblO = new Label();
            txtO = new TextBox();
            lblC = new Label();
            txtC = new TextBox();
            grpCertOptions = new GroupBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblExpiry = new Label();
            dtpExpiry = new DateTimePicker();
            chkNonExportable = new CheckBox();
            chkCertScope = new CheckBox();
            btnCreate = new Button();
            btnInstall = new Button();
            lblCertStatus = new Label();
            grpCertSearch = new GroupBox();
            txtCertSearch = new TextBox();
            listCerts = new ListBox();
            btnLoadFromStore = new Button();
            btnLoadFromPfx = new Button();
            btnDeleteCert = new Button();
            txtThumbprint = new TextBox();
            grpCertLoad = new GroupBox();
            grpEntries = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblConnString = new Label();
            txtConnString = new TextBox();
            btnAdd = new Button();
            lblNotes = new Label();
            txtNotes = new TextBox();
            listEntries = new ListBox();
            btnEdit = new Button();
            btnDuplicate = new Button();
            btnRemove = new Button();
            grpDecrypted = new GroupBox();
            txtDecrypted = new TextBox();
            btnDecrypt = new Button();
            btnCopyDecrypted = new Button();
            grpStorage = new GroupBox();
            lblScope = new Label();
            cboScope = new ComboBox();
            lblRegFolder = new Label();
            txtRegFolder = new TextBox();
            lblRegSubKey = new Label();
            txtRegSubKey = new TextBox();
            lblReg2 = new Label();
            btnSaveRegistry = new Button();
            btnLoadRegistry = new Button();
            lblReg3 = new Label();
            btnExportReg = new Button();
            btnImportReg = new Button();
            lblBin2 = new Label();
            btnSaveBin = new Button();
            btnLoadBin = new Button();
            lblStatus = new Label();
            grpCert.SuspendLayout();
            grpCertInfo.SuspendLayout();
            grpCertOptions.SuspendLayout();
            grpCertSearch.SuspendLayout();
            grpEntries.SuspendLayout();
            grpDecrypted.SuspendLayout();
            grpStorage.SuspendLayout();
            SuspendLayout();
            // 
            // grpCert
            // 
            grpCert.Controls.Add(grpCertInfo);
            grpCert.Controls.Add(grpCertOptions);
            grpCert.Controls.Add(btnCreate);
            grpCert.Controls.Add(btnInstall);
            grpCert.Controls.Add(lblCertStatus);
            grpCert.Controls.Add(grpCertSearch);
            grpCert.Location = new Point(12, 12);
            grpCert.Name = "grpCert";
            grpCert.Size = new Size(700, 295);
            grpCert.TabIndex = 0;
            grpCert.TabStop = false;
            grpCert.Text = "Certificate";
            // 
            // grpCertInfo
            // 
            grpCertInfo.Controls.Add(lblCN);
            grpCertInfo.Controls.Add(txtCN);
            grpCertInfo.Controls.Add(lblO);
            grpCertInfo.Controls.Add(txtO);
            grpCertInfo.Controls.Add(lblC);
            grpCertInfo.Controls.Add(txtC);
            grpCertInfo.Location = new Point(10, 22);
            grpCertInfo.Name = "grpCertInfo";
            grpCertInfo.Size = new Size(280, 120);
            grpCertInfo.TabIndex = 0;
            grpCertInfo.TabStop = false;
            grpCertInfo.Text = "Identity";
            // 
            // lblCN
            // 
            lblCN.Location = new Point(10, 25);
            lblCN.Name = "lblCN";
            lblCN.Size = new Size(120, 20);
            lblCN.TabIndex = 0;
            lblCN.Text = "Common Name (CN):";
            // 
            // txtCN
            // 
            txtCN.Location = new Point(135, 22);
            txtCN.Name = "txtCN";
            txtCN.Size = new Size(135, 23);
            txtCN.TabIndex = 1;
            txtCN.Text = "SecureConnString";
            // 
            // lblO
            // 
            lblO.Location = new Point(10, 57);
            lblO.Name = "lblO";
            lblO.Size = new Size(120, 20);
            lblO.TabIndex = 2;
            lblO.Text = "Organization (O):";
            // 
            // txtO
            // 
            txtO.Location = new Point(135, 54);
            txtO.Name = "txtO";
            txtO.Size = new Size(135, 23);
            txtO.TabIndex = 3;
            txtO.Text = "MyOrg";
            // 
            // lblC
            // 
            lblC.Location = new Point(10, 89);
            lblC.Name = "lblC";
            lblC.Size = new Size(120, 20);
            lblC.TabIndex = 4;
            lblC.Text = "Country (C):";
            // 
            // txtC
            // 
            txtC.CharacterCasing = CharacterCasing.Upper;
            txtC.Location = new Point(135, 86);
            txtC.MaxLength = 2;
            txtC.Name = "txtC";
            txtC.Size = new Size(40, 23);
            txtC.TabIndex = 5;
            txtC.Text = "GT";
            // 
            // grpCertOptions
            // 
            grpCertOptions.Controls.Add(lblPassword);
            grpCertOptions.Controls.Add(txtPassword);
            grpCertOptions.Controls.Add(lblExpiry);
            grpCertOptions.Controls.Add(dtpExpiry);
            grpCertOptions.Controls.Add(chkNonExportable);
            grpCertOptions.Controls.Add(chkCertScope);
            grpCertOptions.Location = new Point(300, 22);
            grpCertOptions.Name = "grpCertOptions";
            grpCertOptions.Size = new Size(390, 120);
            grpCertOptions.TabIndex = 1;
            grpCertOptions.TabStop = false;
            grpCertOptions.Text = "Options";
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.Location = new Point(10, 25);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 23);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(78, 22);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(300, 23);
            txtPassword.TabIndex = 1;
            // 
            // lblExpiry
            // 
            lblExpiry.Location = new Point(10, 57);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Size = new Size(60, 23);
            lblExpiry.TabIndex = 2;
            lblExpiry.Text = "Expires:";
            // 
            // dtpExpiry
            // 
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Location = new Point(73, 54);
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Size = new Size(145, 23);
            dtpExpiry.TabIndex = 3;
            // 
            // chkNonExportable
            // 
            chkNonExportable.Location = new Point(228, 56);
            chkNonExportable.Name = "chkNonExportable";
            chkNonExportable.Size = new Size(100, 23);
            chkNonExportable.TabIndex = 4;
            chkNonExportable.Text = "Allow Export";
            // 
            // chkCertScope
            // 
            chkCertScope.Location = new Point(10, 88);
            chkCertScope.Name = "chkCertScope";
            chkCertScope.Size = new Size(155, 23);
            chkCertScope.TabIndex = 5;
            chkCertScope.Text = "Local Machine (admin)";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(10, 152);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(130, 30);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "1. Create (.pfx)";
            btnCreate.Click += btnCreate_Click;
            // 
            // btnInstall
            // 
            btnInstall.Location = new Point(148, 152);
            btnInstall.Name = "btnInstall";
            btnInstall.Size = new Size(145, 30);
            btnInstall.TabIndex = 3;
            btnInstall.Text = "2. Install to Store";
            btnInstall.Click += btnInstall_Click;
            // 
            // lblCertStatus
            // 
            lblCertStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCertStatus.ForeColor = Color.Red;
            lblCertStatus.Location = new Point(302, 158);
            lblCertStatus.Name = "lblCertStatus";
            lblCertStatus.Size = new Size(388, 20);
            lblCertStatus.TabIndex = 4;
            lblCertStatus.Text = "No certificate loaded";
            // 
            // grpCertSearch
            // 
            grpCertSearch.Controls.Add(txtCertSearch);
            grpCertSearch.Controls.Add(listCerts);
            grpCertSearch.Controls.Add(btnLoadFromStore);
            grpCertSearch.Controls.Add(btnLoadFromPfx);
            grpCertSearch.Controls.Add(btnDeleteCert);
            grpCertSearch.Controls.Add(txtThumbprint);
            grpCertSearch.Location = new Point(10, 190);
            grpCertSearch.Name = "grpCertSearch";
            grpCertSearch.Size = new Size(680, 95);
            grpCertSearch.TabIndex = 5;
            grpCertSearch.TabStop = false;
            grpCertSearch.Text = "Load existing certificate";
            // 
            // txtCertSearch
            // 
            txtCertSearch.Location = new Point(10, 22);
            txtCertSearch.Name = "txtCertSearch";
            txtCertSearch.PlaceholderText = "Type CN or thumbprint...";
            txtCertSearch.Size = new Size(470, 23);
            txtCertSearch.TabIndex = 1;
            txtCertSearch.TextChanged += txtCertSearch_TextChanged;
            // 
            // listCerts
            // 
            listCerts.Location = new Point(10, 50);
            listCerts.Name = "listCerts";
            listCerts.Size = new Size(468, 34);
            listCerts.TabIndex = 2;
            // 
            // btnLoadFromStore
            // 
            btnLoadFromStore.Location = new Point(486, 22);
            btnLoadFromStore.Name = "btnLoadFromStore";
            btnLoadFromStore.Size = new Size(95, 27);
            btnLoadFromStore.TabIndex = 3;
            btnLoadFromStore.Text = "Load Selected";
            btnLoadFromStore.Click += btnLoadFromStore_Click;
            // 
            // btnLoadFromPfx
            // 
            btnLoadFromPfx.Location = new Point(486, 55);
            btnLoadFromPfx.Name = "btnLoadFromPfx";
            btnLoadFromPfx.Size = new Size(95, 27);
            btnLoadFromPfx.TabIndex = 4;
            btnLoadFromPfx.Text = "Load .pfx";
            btnLoadFromPfx.Click += btnLoadFromPfx_Click;
            // 
            // btnDeleteCert
            // 
            btnDeleteCert.ForeColor = Color.Firebrick;
            btnDeleteCert.Location = new Point(589, 22);
            btnDeleteCert.Name = "btnDeleteCert";
            btnDeleteCert.Size = new Size(80, 27);
            btnDeleteCert.TabIndex = 5;
            btnDeleteCert.Text = "Delete";
            btnDeleteCert.Click += btnDeleteCert_Click;
            // 
            // txtThumbprint
            // 
            txtThumbprint.BackColor = Color.FromArgb(245, 245, 245);
            txtThumbprint.Font = new Font("Consolas", 7.5F);
            txtThumbprint.Location = new Point(68, 54);
            txtThumbprint.Name = "txtThumbprint";
            txtThumbprint.ReadOnly = true;
            txtThumbprint.Size = new Size(410, 19);
            txtThumbprint.TabIndex = 7;
            // 
            // grpCertLoad
            // 
            grpCertLoad.Location = new Point(0, 0);
            grpCertLoad.Name = "grpCertLoad";
            grpCertLoad.Size = new Size(200, 100);
            grpCertLoad.TabIndex = 0;
            grpCertLoad.TabStop = false;
            // 
            // grpEntries
            // 
            grpEntries.Controls.Add(lblName);
            grpEntries.Controls.Add(txtName);
            grpEntries.Controls.Add(lblConnString);
            grpEntries.Controls.Add(txtConnString);
            grpEntries.Controls.Add(btnAdd);
            grpEntries.Controls.Add(lblNotes);
            grpEntries.Controls.Add(txtNotes);
            grpEntries.Controls.Add(listEntries);
            grpEntries.Controls.Add(btnEdit);
            grpEntries.Controls.Add(btnDuplicate);
            grpEntries.Controls.Add(btnRemove);
            grpEntries.Controls.Add(grpDecrypted);
            grpEntries.Controls.Add(btnDecrypt);
            grpEntries.Controls.Add(btnCopyDecrypted);
            grpEntries.Location = new Point(12, 318);
            grpEntries.Name = "grpEntries";
            grpEntries.Size = new Size(700, 255);
            grpEntries.TabIndex = 1;
            grpEntries.TabStop = false;
            grpEntries.Text = "Connection Strings";
            // 
            // lblName
            // 
            lblName.Location = new Point(12, 28);
            lblName.Name = "lblName";
            lblName.Size = new Size(45, 23);
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(60, 25);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "e.g. QA01";
            txtName.Size = new Size(172, 23);
            txtName.TabIndex = 1;
            // 
            // lblConnString
            // 
            lblConnString.Location = new Point(239, 25);
            lblConnString.Name = "lblConnString";
            lblConnString.Size = new Size(43, 23);
            lblConnString.TabIndex = 2;
            lblConnString.Text = "Value:";
            lblConnString.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtConnString
            // 
            txtConnString.Location = new Point(288, 25);
            txtConnString.Name = "txtConnString";
            txtConnString.PlaceholderText = "Server=...;Database=...;";
            txtConnString.Size = new Size(310, 23);
            txtConnString.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(606, 24);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(82, 27);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add & Encrypt";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblNotes
            // 
            lblNotes.Location = new Point(12, 58);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(45, 23);
            lblNotes.TabIndex = 5;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(60, 55);
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Optional description";
            txtNotes.Size = new Size(538, 23);
            txtNotes.TabIndex = 6;
            // 
            // listEntries
            // 
            listEntries.Location = new Point(12, 88);
            listEntries.Name = "listEntries";
            listEntries.Size = new Size(220, 124);
            listEntries.TabIndex = 7;
            listEntries.SelectedIndexChanged += listEntries_SelectedIndexChanged;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(12, 225);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(68, 26);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDuplicate
            // 
            btnDuplicate.Location = new Point(85, 225);
            btnDuplicate.Name = "btnDuplicate";
            btnDuplicate.Size = new Size(75, 26);
            btnDuplicate.TabIndex = 9;
            btnDuplicate.Text = "Duplicate";
            btnDuplicate.Click += btnDuplicate_Click;
            // 
            // btnRemove
            // 
            btnRemove.ForeColor = Color.Firebrick;
            btnRemove.Location = new Point(165, 225);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(67, 26);
            btnRemove.TabIndex = 10;
            btnRemove.Text = "Remove";
            btnRemove.Click += btnRemove_Click;
            // 
            // grpDecrypted
            // 
            grpDecrypted.Controls.Add(txtDecrypted);
            grpDecrypted.Location = new Point(0, 0);
            grpDecrypted.Name = "grpDecrypted";
            grpDecrypted.Size = new Size(200, 100);
            grpDecrypted.TabIndex = 11;
            grpDecrypted.TabStop = false;
            // 
            // txtDecrypted
            // 
            txtDecrypted.BackColor = Color.FromArgb(245, 245, 245);
            txtDecrypted.Font = new Font("Consolas", 8F);
            txtDecrypted.Location = new Point(8, 20);
            txtDecrypted.Multiline = true;
            txtDecrypted.Name = "txtDecrypted";
            txtDecrypted.ReadOnly = true;
            txtDecrypted.ScrollBars = ScrollBars.Vertical;
            txtDecrypted.Size = new Size(432, 72);
            txtDecrypted.TabIndex = 0;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(240, 193);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(110, 27);
            btnDecrypt.TabIndex = 12;
            btnDecrypt.Text = "Decrypt (show)";
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // btnCopyDecrypted
            // 
            btnCopyDecrypted.Location = new Point(358, 193);
            btnCopyDecrypted.Name = "btnCopyDecrypted";
            btnCopyDecrypted.Size = new Size(120, 27);
            btnCopyDecrypted.TabIndex = 13;
            btnCopyDecrypted.Text = "Copy (no display)";
            btnCopyDecrypted.Click += btnCopyDecrypted_Click;
            // 
            // grpStorage
            // 
            grpStorage.Controls.Add(lblScope);
            grpStorage.Controls.Add(cboScope);
            grpStorage.Controls.Add(lblRegFolder);
            grpStorage.Controls.Add(txtRegFolder);
            grpStorage.Controls.Add(lblRegSubKey);
            grpStorage.Controls.Add(txtRegSubKey);
            grpStorage.Controls.Add(lblReg2);
            grpStorage.Controls.Add(btnSaveRegistry);
            grpStorage.Controls.Add(btnLoadRegistry);
            grpStorage.Controls.Add(lblReg3);
            grpStorage.Controls.Add(btnExportReg);
            grpStorage.Controls.Add(btnImportReg);
            grpStorage.Controls.Add(lblBin2);
            grpStorage.Controls.Add(btnSaveBin);
            grpStorage.Controls.Add(btnLoadBin);
            grpStorage.Location = new Point(12, 583);
            grpStorage.Name = "grpStorage";
            grpStorage.Size = new Size(700, 115);
            grpStorage.TabIndex = 2;
            grpStorage.TabStop = false;
            grpStorage.Text = "Storage";
            // 
            // lblScope
            // 
            lblScope.Location = new Point(12, 28);
            lblScope.Name = "lblScope";
            lblScope.Size = new Size(95, 23);
            lblScope.TabIndex = 0;
            lblScope.Text = "Registry scope:";
            // 
            // cboScope
            // 
            cboScope.DropDownStyle = ComboBoxStyle.DropDownList;
            cboScope.Items.AddRange(new object[] { "Current User (HKCU)", "Local Machine (HKLM)" });
            cboScope.Location = new Point(110, 25);
            cboScope.Name = "cboScope";
            cboScope.Size = new Size(160, 23);
            cboScope.TabIndex = 1;
            // 
            // lblRegFolder
            // 
            lblRegFolder.Location = new Point(0, 0);
            lblRegFolder.Name = "lblRegFolder";
            lblRegFolder.Size = new Size(100, 23);
            lblRegFolder.TabIndex = 2;
            // 
            // txtRegFolder
            // 
            txtRegFolder.Location = new Point(330, 25);
            txtRegFolder.Name = "txtRegFolder";
            txtRegFolder.Size = new Size(160, 23);
            txtRegFolder.TabIndex = 3;
            txtRegFolder.Text = "SecureConnString";
            // 
            // lblRegSubKey
            // 
            lblRegSubKey.Location = new Point(0, 0);
            lblRegSubKey.Name = "lblRegSubKey";
            lblRegSubKey.Size = new Size(100, 23);
            lblRegSubKey.TabIndex = 4;
            // 
            // txtRegSubKey
            // 
            txtRegSubKey.Location = new Point(535, 25);
            txtRegSubKey.Name = "txtRegSubKey";
            txtRegSubKey.Size = new Size(155, 23);
            txtRegSubKey.TabIndex = 5;
            txtRegSubKey.Text = "Connections";
            // 
            // lblReg2
            // 
            lblReg2.Location = new Point(0, 0);
            lblReg2.Name = "lblReg2";
            lblReg2.Size = new Size(100, 23);
            lblReg2.TabIndex = 6;
            // 
            // btnSaveRegistry
            // 
            btnSaveRegistry.Location = new Point(75, 81);
            btnSaveRegistry.Name = "btnSaveRegistry";
            btnSaveRegistry.Size = new Size(75, 27);
            btnSaveRegistry.TabIndex = 7;
            btnSaveRegistry.Text = "Save";
            btnSaveRegistry.Click += btnSaveRegistry_Click;
            // 
            // btnLoadRegistry
            // 
            btnLoadRegistry.Location = new Point(157, 81);
            btnLoadRegistry.Name = "btnLoadRegistry";
            btnLoadRegistry.Size = new Size(75, 27);
            btnLoadRegistry.TabIndex = 8;
            btnLoadRegistry.Text = "Load";
            btnLoadRegistry.Click += btnLoadRegistry_Click;
            // 
            // lblReg3
            // 
            lblReg3.Location = new Point(0, 0);
            lblReg3.Name = "lblReg3";
            lblReg3.Size = new Size(100, 23);
            lblReg3.TabIndex = 9;
            // 
            // btnExportReg
            // 
            btnExportReg.Location = new Point(318, 81);
            btnExportReg.Name = "btnExportReg";
            btnExportReg.Size = new Size(75, 27);
            btnExportReg.TabIndex = 10;
            btnExportReg.Text = "Export";
            btnExportReg.Click += btnExportReg_Click;
            // 
            // btnImportReg
            // 
            btnImportReg.Location = new Point(400, 81);
            btnImportReg.Name = "btnImportReg";
            btnImportReg.Size = new Size(75, 27);
            btnImportReg.TabIndex = 11;
            btnImportReg.Text = "Import";
            btnImportReg.Click += btnImportReg_Click;
            // 
            // lblBin2
            // 
            lblBin2.Location = new Point(0, 0);
            lblBin2.Name = "lblBin2";
            lblBin2.Size = new Size(100, 23);
            lblBin2.TabIndex = 12;
            // 
            // btnSaveBin
            // 
            btnSaveBin.Location = new Point(561, 81);
            btnSaveBin.Name = "btnSaveBin";
            btnSaveBin.Size = new Size(65, 27);
            btnSaveBin.TabIndex = 13;
            btnSaveBin.Text = "Save";
            btnSaveBin.Click += btnSaveBin_Click;
            // 
            // btnLoadBin
            // 
            btnLoadBin.Location = new Point(633, 81);
            btnLoadBin.Name = "btnLoadBin";
            btnLoadBin.Size = new Size(55, 27);
            btnLoadBin.TabIndex = 14;
            btnLoadBin.Text = "Load";
            btnLoadBin.Click += btnLoadBin_Click;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(12, 706);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(700, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Ready.";
            // 
            // Form1
            // 
            ClientSize = new Size(724, 731);
            Controls.Add(grpCert);
            Controls.Add(grpEntries);
            Controls.Add(grpStorage);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Secure Connection String Manager";
            grpCert.ResumeLayout(false);
            grpCertInfo.ResumeLayout(false);
            grpCertInfo.PerformLayout();
            grpCertOptions.ResumeLayout(false);
            grpCertOptions.PerformLayout();
            grpCertSearch.ResumeLayout(false);
            grpCertSearch.PerformLayout();
            grpEntries.ResumeLayout(false);
            grpEntries.PerformLayout();
            grpDecrypted.ResumeLayout(false);
            grpDecrypted.PerformLayout();
            grpStorage.ResumeLayout(false);
            grpStorage.PerformLayout();
            ResumeLayout(false);
        }
        private GroupBox grpDecrypted;
        private Label lblRegFolder;
        private Label lblRegSubKey;
        private Label lblReg2;
        private Label lblReg3;
        private Label lblBin2;
    }
}
