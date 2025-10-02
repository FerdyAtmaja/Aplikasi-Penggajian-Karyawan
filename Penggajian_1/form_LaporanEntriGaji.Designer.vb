<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_LaporanEntriGaji
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim No_slipLabel As System.Windows.Forms.Label
        Dim Tgl_gajianLabel As System.Windows.Forms.Label
        Dim NIPLabel As System.Windows.Forms.Label
        Dim NamaKarLabel As System.Windows.Forms.Label
        Dim Tgl_masukLabel As System.Windows.Forms.Label
        Dim JabatanLabel As System.Windows.Forms.Label
        Dim GajiPokokLabel As System.Windows.Forms.Label
        Dim BiayaLemburLabel As System.Windows.Forms.Label
        Dim TotalLemburLabel As System.Windows.Forms.Label
        Dim BonusLabel As System.Windows.Forms.Label
        Dim GajiBersihLabel As System.Windows.Forms.Label
        Dim AsuransiLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(form_LaporanEntriGaji))
        Me.Db_penggajianDataSet = New Penggajian_1.db_penggajianDataSet()
        Me.TransaksiBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TransaksiTableAdapter = New Penggajian_1.db_penggajianDataSetTableAdapters.transaksiTableAdapter()
        Me.TableAdapterManager = New Penggajian_1.db_penggajianDataSetTableAdapters.TableAdapterManager()
        Me.TransaksiBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TransaksiBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.TransaksiDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.No_slipTextBox = New System.Windows.Forms.TextBox()
        Me.Tgl_gajianDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.NIPTextBox = New System.Windows.Forms.TextBox()
        Me.NamaKarTextBox = New System.Windows.Forms.TextBox()
        Me.Tgl_masukDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.JabatanTextBox = New System.Windows.Forms.TextBox()
        Me.GajiPokokTextBox = New System.Windows.Forms.TextBox()
        Me.BiayaLemburTextBox = New System.Windows.Forms.TextBox()
        Me.TotalLemburTextBox = New System.Windows.Forms.TextBox()
        Me.BonusTextBox = New System.Windows.Forms.TextBox()
        Me.GajiBersihTextBox = New System.Windows.Forms.TextBox()
        Me.AsuransiTextBox = New System.Windows.Forms.TextBox()
        Me.btnExit = New System.Windows.Forms.Button()
        No_slipLabel = New System.Windows.Forms.Label()
        Tgl_gajianLabel = New System.Windows.Forms.Label()
        NIPLabel = New System.Windows.Forms.Label()
        NamaKarLabel = New System.Windows.Forms.Label()
        Tgl_masukLabel = New System.Windows.Forms.Label()
        JabatanLabel = New System.Windows.Forms.Label()
        GajiPokokLabel = New System.Windows.Forms.Label()
        BiayaLemburLabel = New System.Windows.Forms.Label()
        TotalLemburLabel = New System.Windows.Forms.Label()
        BonusLabel = New System.Windows.Forms.Label()
        GajiBersihLabel = New System.Windows.Forms.Label()
        AsuransiLabel = New System.Windows.Forms.Label()
        CType(Me.Db_penggajianDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TransaksiBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TransaksiBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TransaksiBindingNavigator.SuspendLayout()
        CType(Me.TransaksiDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'No_slipLabel
        '
        No_slipLabel.AutoSize = True
        No_slipLabel.Location = New System.Drawing.Point(12, 312)
        No_slipLabel.Name = "No_slipLabel"
        No_slipLabel.Size = New System.Drawing.Size(47, 13)
        No_slipLabel.TabIndex = 2
        No_slipLabel.Text = "No Slip :"
        '
        'Tgl_gajianLabel
        '
        Tgl_gajianLabel.AutoSize = True
        Tgl_gajianLabel.Location = New System.Drawing.Point(9, 342)
        Tgl_gajianLabel.Name = "Tgl_gajianLabel"
        Tgl_gajianLabel.Size = New System.Drawing.Size(85, 13)
        Tgl_gajianLabel.TabIndex = 4
        Tgl_gajianLabel.Text = "Tanggal Gajian :"
        '
        'NIPLabel
        '
        NIPLabel.AutoSize = True
        NIPLabel.Location = New System.Drawing.Point(12, 368)
        NIPLabel.Name = "NIPLabel"
        NIPLabel.Size = New System.Drawing.Size(31, 13)
        NIPLabel.TabIndex = 6
        NIPLabel.Text = "NIP :"
        '
        'NamaKarLabel
        '
        NamaKarLabel.AutoSize = True
        NamaKarLabel.Location = New System.Drawing.Point(12, 393)
        NamaKarLabel.Name = "NamaKarLabel"
        NamaKarLabel.Size = New System.Drawing.Size(91, 13)
        NamaKarLabel.TabIndex = 8
        NamaKarLabel.Text = "Nama Karyawan :"
        '
        'Tgl_masukLabel
        '
        Tgl_masukLabel.AutoSize = True
        Tgl_masukLabel.Location = New System.Drawing.Point(12, 420)
        Tgl_masukLabel.Name = "Tgl_masukLabel"
        Tgl_masukLabel.Size = New System.Drawing.Size(87, 13)
        Tgl_masukLabel.TabIndex = 10
        Tgl_masukLabel.Text = "Tanggal Masuk :"
        '
        'JabatanLabel
        '
        JabatanLabel.AutoSize = True
        JabatanLabel.Location = New System.Drawing.Point(331, 319)
        JabatanLabel.Name = "JabatanLabel"
        JabatanLabel.Size = New System.Drawing.Size(51, 13)
        JabatanLabel.TabIndex = 12
        JabatanLabel.Text = "Jabatan :"
        '
        'GajiPokokLabel
        '
        GajiPokokLabel.AutoSize = True
        GajiPokokLabel.Location = New System.Drawing.Point(331, 345)
        GajiPokokLabel.Name = "GajiPokokLabel"
        GajiPokokLabel.Size = New System.Drawing.Size(59, 13)
        GajiPokokLabel.TabIndex = 14
        GajiPokokLabel.Text = "Gaji Pokok"
        '
        'BiayaLemburLabel
        '
        BiayaLemburLabel.AutoSize = True
        BiayaLemburLabel.Location = New System.Drawing.Point(331, 372)
        BiayaLemburLabel.Name = "BiayaLemburLabel"
        BiayaLemburLabel.Size = New System.Drawing.Size(77, 13)
        BiayaLemburLabel.TabIndex = 16
        BiayaLemburLabel.Text = "Biaya Lembur :"
        '
        'TotalLemburLabel
        '
        TotalLemburLabel.AutoSize = True
        TotalLemburLabel.Location = New System.Drawing.Point(331, 397)
        TotalLemburLabel.Name = "TotalLemburLabel"
        TotalLemburLabel.Size = New System.Drawing.Size(69, 13)
        TotalLemburLabel.TabIndex = 18
        TotalLemburLabel.Text = "Total Lembur"
        '
        'BonusLabel
        '
        BonusLabel.AutoSize = True
        BonusLabel.Location = New System.Drawing.Point(331, 423)
        BonusLabel.Name = "BonusLabel"
        BonusLabel.Size = New System.Drawing.Size(43, 13)
        BonusLabel.TabIndex = 20
        BonusLabel.Text = "Bonus :"
        '
        'GajiBersihLabel
        '
        GajiBersihLabel.AutoSize = True
        GajiBersihLabel.Location = New System.Drawing.Point(546, 346)
        GajiBersihLabel.Name = "GajiBersihLabel"
        GajiBersihLabel.Size = New System.Drawing.Size(63, 13)
        GajiBersihLabel.TabIndex = 22
        GajiBersihLabel.Text = "Gaji Bersih :"
        '
        'AsuransiLabel
        '
        AsuransiLabel.AutoSize = True
        AsuransiLabel.Location = New System.Drawing.Point(546, 319)
        AsuransiLabel.Name = "AsuransiLabel"
        AsuransiLabel.Size = New System.Drawing.Size(53, 13)
        AsuransiLabel.TabIndex = 24
        AsuransiLabel.Text = "Asuransi :"
        '
        'Db_penggajianDataSet
        '
        Me.Db_penggajianDataSet.DataSetName = "db_penggajianDataSet"
        Me.Db_penggajianDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TransaksiBindingSource
        '
        Me.TransaksiBindingSource.DataMember = "transaksi"
        Me.TransaksiBindingSource.DataSource = Me.Db_penggajianDataSet
        '
        'TransaksiTableAdapter
        '
        Me.TransaksiTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.hrdTableAdapter = Nothing
        Me.TableAdapterManager.karyawanTableAdapter = Nothing
        Me.TableAdapterManager.transaksiTableAdapter = Me.TransaksiTableAdapter
        Me.TableAdapterManager.UpdateOrder = Penggajian_1.db_penggajianDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TransaksiBindingNavigator
        '
        Me.TransaksiBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TransaksiBindingNavigator.BindingSource = Me.TransaksiBindingSource
        Me.TransaksiBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TransaksiBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TransaksiBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TransaksiBindingNavigatorSaveItem})
        Me.TransaksiBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TransaksiBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TransaksiBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TransaksiBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TransaksiBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TransaksiBindingNavigator.Name = "TransaksiBindingNavigator"
        Me.TransaksiBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TransaksiBindingNavigator.Size = New System.Drawing.Size(885, 25)
        Me.TransaksiBindingNavigator.TabIndex = 0
        Me.TransaksiBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Add new"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(35, 22)
        Me.BindingNavigatorCountItem.Text = "of {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Delete"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'TransaksiBindingNavigatorSaveItem
        '
        Me.TransaksiBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TransaksiBindingNavigatorSaveItem.Image = CType(resources.GetObject("TransaksiBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TransaksiBindingNavigatorSaveItem.Name = "TransaksiBindingNavigatorSaveItem"
        Me.TransaksiBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TransaksiBindingNavigatorSaveItem.Text = "Save Data"
        '
        'TransaksiDataGridView
        '
        Me.TransaksiDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TransaksiDataGridView.AutoGenerateColumns = False
        Me.TransaksiDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TransaksiDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12})
        Me.TransaksiDataGridView.DataSource = Me.TransaksiBindingSource
        Me.TransaksiDataGridView.Location = New System.Drawing.Point(12, 28)
        Me.TransaksiDataGridView.Name = "TransaksiDataGridView"
        Me.TransaksiDataGridView.ReadOnly = True
        Me.TransaksiDataGridView.Size = New System.Drawing.Size(864, 257)
        Me.TransaksiDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "no_slip"
        Me.DataGridViewTextBoxColumn1.HeaderText = "no_slip"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "tgl_gajian"
        Me.DataGridViewTextBoxColumn2.HeaderText = "tgl_gajian"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "NIP"
        Me.DataGridViewTextBoxColumn3.HeaderText = "NIP"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "namaKar"
        Me.DataGridViewTextBoxColumn4.HeaderText = "namaKar"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "tgl_masuk"
        Me.DataGridViewTextBoxColumn5.HeaderText = "tgl_masuk"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "jabatan"
        Me.DataGridViewTextBoxColumn6.HeaderText = "jabatan"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "gajiPokok"
        Me.DataGridViewTextBoxColumn7.HeaderText = "gajiPokok"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "biayaLembur"
        Me.DataGridViewTextBoxColumn8.HeaderText = "biayaLembur"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "totalLembur"
        Me.DataGridViewTextBoxColumn9.HeaderText = "totalLembur"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "bonus"
        Me.DataGridViewTextBoxColumn10.HeaderText = "bonus"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Asuransi"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Asuransi"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "gajiBersih"
        Me.DataGridViewTextBoxColumn12.HeaderText = "gajiBersih"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'No_slipTextBox
        '
        Me.No_slipTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "no_slip", True))
        Me.No_slipTextBox.Location = New System.Drawing.Point(103, 312)
        Me.No_slipTextBox.Name = "No_slipTextBox"
        Me.No_slipTextBox.Size = New System.Drawing.Size(100, 20)
        Me.No_slipTextBox.TabIndex = 3
        '
        'Tgl_gajianDateTimePicker
        '
        Me.Tgl_gajianDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TransaksiBindingSource, "tgl_gajian", True))
        Me.Tgl_gajianDateTimePicker.Location = New System.Drawing.Point(103, 339)
        Me.Tgl_gajianDateTimePicker.Name = "Tgl_gajianDateTimePicker"
        Me.Tgl_gajianDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.Tgl_gajianDateTimePicker.TabIndex = 5
        '
        'NIPTextBox
        '
        Me.NIPTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "NIP", True))
        Me.NIPTextBox.Location = New System.Drawing.Point(103, 365)
        Me.NIPTextBox.Name = "NIPTextBox"
        Me.NIPTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NIPTextBox.TabIndex = 7
        '
        'NamaKarTextBox
        '
        Me.NamaKarTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "namaKar", True))
        Me.NamaKarTextBox.Location = New System.Drawing.Point(103, 391)
        Me.NamaKarTextBox.Name = "NamaKarTextBox"
        Me.NamaKarTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NamaKarTextBox.TabIndex = 9
        '
        'Tgl_masukDateTimePicker
        '
        Me.Tgl_masukDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TransaksiBindingSource, "tgl_masuk", True))
        Me.Tgl_masukDateTimePicker.Location = New System.Drawing.Point(103, 417)
        Me.Tgl_masukDateTimePicker.Name = "Tgl_masukDateTimePicker"
        Me.Tgl_masukDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.Tgl_masukDateTimePicker.TabIndex = 11
        '
        'JabatanTextBox
        '
        Me.JabatanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "jabatan", True))
        Me.JabatanTextBox.Location = New System.Drawing.Point(414, 315)
        Me.JabatanTextBox.Name = "JabatanTextBox"
        Me.JabatanTextBox.Size = New System.Drawing.Size(100, 20)
        Me.JabatanTextBox.TabIndex = 13
        '
        'GajiPokokTextBox
        '
        Me.GajiPokokTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "gajiPokok", True))
        Me.GajiPokokTextBox.Location = New System.Drawing.Point(414, 342)
        Me.GajiPokokTextBox.Name = "GajiPokokTextBox"
        Me.GajiPokokTextBox.Size = New System.Drawing.Size(100, 20)
        Me.GajiPokokTextBox.TabIndex = 15
        '
        'BiayaLemburTextBox
        '
        Me.BiayaLemburTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "biayaLembur", True))
        Me.BiayaLemburTextBox.Location = New System.Drawing.Point(414, 368)
        Me.BiayaLemburTextBox.Name = "BiayaLemburTextBox"
        Me.BiayaLemburTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BiayaLemburTextBox.TabIndex = 17
        '
        'TotalLemburTextBox
        '
        Me.TotalLemburTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "totalLembur", True))
        Me.TotalLemburTextBox.Location = New System.Drawing.Point(414, 394)
        Me.TotalLemburTextBox.Name = "TotalLemburTextBox"
        Me.TotalLemburTextBox.Size = New System.Drawing.Size(100, 20)
        Me.TotalLemburTextBox.TabIndex = 19
        '
        'BonusTextBox
        '
        Me.BonusTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "bonus", True))
        Me.BonusTextBox.Location = New System.Drawing.Point(414, 417)
        Me.BonusTextBox.Name = "BonusTextBox"
        Me.BonusTextBox.Size = New System.Drawing.Size(100, 20)
        Me.BonusTextBox.TabIndex = 21
        '
        'GajiBersihTextBox
        '
        Me.GajiBersihTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "gajiBersih", True))
        Me.GajiBersihTextBox.Location = New System.Drawing.Point(615, 346)
        Me.GajiBersihTextBox.Name = "GajiBersihTextBox"
        Me.GajiBersihTextBox.Size = New System.Drawing.Size(100, 20)
        Me.GajiBersihTextBox.TabIndex = 23
        '
        'AsuransiTextBox
        '
        Me.AsuransiTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TransaksiBindingSource, "Asuransi", True))
        Me.AsuransiTextBox.Location = New System.Drawing.Point(615, 315)
        Me.AsuransiTextBox.Name = "AsuransiTextBox"
        Me.AsuransiTextBox.Size = New System.Drawing.Size(100, 20)
        Me.AsuransiTextBox.TabIndex = 25
        '
        'btnExit
        '
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnExit.Location = New System.Drawing.Point(791, 417)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(82, 40)
        Me.btnExit.TabIndex = 26
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'form_LaporanEntriGaji
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(885, 469)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(AsuransiLabel)
        Me.Controls.Add(Me.AsuransiTextBox)
        Me.Controls.Add(GajiBersihLabel)
        Me.Controls.Add(Me.GajiBersihTextBox)
        Me.Controls.Add(BonusLabel)
        Me.Controls.Add(Me.BonusTextBox)
        Me.Controls.Add(TotalLemburLabel)
        Me.Controls.Add(Me.TotalLemburTextBox)
        Me.Controls.Add(BiayaLemburLabel)
        Me.Controls.Add(Me.BiayaLemburTextBox)
        Me.Controls.Add(GajiPokokLabel)
        Me.Controls.Add(Me.GajiPokokTextBox)
        Me.Controls.Add(JabatanLabel)
        Me.Controls.Add(Me.JabatanTextBox)
        Me.Controls.Add(Tgl_masukLabel)
        Me.Controls.Add(Me.Tgl_masukDateTimePicker)
        Me.Controls.Add(NamaKarLabel)
        Me.Controls.Add(Me.NamaKarTextBox)
        Me.Controls.Add(NIPLabel)
        Me.Controls.Add(Me.NIPTextBox)
        Me.Controls.Add(Tgl_gajianLabel)
        Me.Controls.Add(Me.Tgl_gajianDateTimePicker)
        Me.Controls.Add(No_slipLabel)
        Me.Controls.Add(Me.No_slipTextBox)
        Me.Controls.Add(Me.TransaksiDataGridView)
        Me.Controls.Add(Me.TransaksiBindingNavigator)
        Me.Name = "form_LaporanEntriGaji"
        Me.Text = "Form1"
        CType(Me.Db_penggajianDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TransaksiBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TransaksiBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TransaksiBindingNavigator.ResumeLayout(False)
        Me.TransaksiBindingNavigator.PerformLayout()
        CType(Me.TransaksiDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Db_penggajianDataSet As db_penggajianDataSet
    Friend WithEvents TransaksiBindingSource As BindingSource
    Friend WithEvents TransaksiTableAdapter As db_penggajianDataSetTableAdapters.transaksiTableAdapter
    Friend WithEvents TableAdapterManager As db_penggajianDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TransaksiBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TransaksiBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents TransaksiDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents No_slipTextBox As TextBox
    Friend WithEvents Tgl_gajianDateTimePicker As DateTimePicker
    Friend WithEvents NIPTextBox As TextBox
    Friend WithEvents NamaKarTextBox As TextBox
    Friend WithEvents Tgl_masukDateTimePicker As DateTimePicker
    Friend WithEvents JabatanTextBox As TextBox
    Friend WithEvents GajiPokokTextBox As TextBox
    Friend WithEvents BiayaLemburTextBox As TextBox
    Friend WithEvents TotalLemburTextBox As TextBox
    Friend WithEvents BonusTextBox As TextBox
    Friend WithEvents GajiBersihTextBox As TextBox
    Friend WithEvents AsuransiTextBox As TextBox
    Friend WithEvents btnExit As Button
End Class
