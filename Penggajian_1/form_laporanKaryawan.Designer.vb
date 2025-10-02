<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class form_laporanKaryawan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim NIPLabel As System.Windows.Forms.Label
        Dim NamaKarLabel As System.Windows.Forms.Label
        Dim JenkelLabel As System.Windows.Forms.Label
        Dim AlamatLabel As System.Windows.Forms.Label
        Dim No_hpLabel As System.Windows.Forms.Label
        Dim Tgl_lahirLabel As System.Windows.Forms.Label
        Dim AgamaLabel As System.Windows.Forms.Label
        Dim StatusLabel As System.Windows.Forms.Label
        Dim Tgl_masukLabel As System.Windows.Forms.Label
        Dim JabatanLabel As System.Windows.Forms.Label
        Dim GajiPokokLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(form_laporanKaryawan))
        Me.Db_penggajianDataSet = New Penggajian_1.db_penggajianDataSet()
        Me.KaryawanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KaryawanTableAdapter = New Penggajian_1.db_penggajianDataSetTableAdapters.karyawanTableAdapter()
        Me.TableAdapterManager = New Penggajian_1.db_penggajianDataSetTableAdapters.TableAdapterManager()
        Me.KaryawanBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.KaryawanBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.KaryawanDataGridView = New System.Windows.Forms.DataGridView()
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
        Me.NIPTextBox = New System.Windows.Forms.TextBox()
        Me.NamaKarTextBox = New System.Windows.Forms.TextBox()
        Me.JenkelTextBox = New System.Windows.Forms.TextBox()
        Me.AlamatTextBox = New System.Windows.Forms.TextBox()
        Me.No_hpTextBox = New System.Windows.Forms.TextBox()
        Me.Tgl_lahirDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AgamaTextBox = New System.Windows.Forms.TextBox()
        Me.StatusTextBox = New System.Windows.Forms.TextBox()
        Me.Tgl_masukDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.JabatanTextBox = New System.Windows.Forms.TextBox()
        Me.GajiPokokTextBox = New System.Windows.Forms.TextBox()
        Me.btnExit = New System.Windows.Forms.Button()
        NIPLabel = New System.Windows.Forms.Label()
        NamaKarLabel = New System.Windows.Forms.Label()
        JenkelLabel = New System.Windows.Forms.Label()
        AlamatLabel = New System.Windows.Forms.Label()
        No_hpLabel = New System.Windows.Forms.Label()
        Tgl_lahirLabel = New System.Windows.Forms.Label()
        AgamaLabel = New System.Windows.Forms.Label()
        StatusLabel = New System.Windows.Forms.Label()
        Tgl_masukLabel = New System.Windows.Forms.Label()
        JabatanLabel = New System.Windows.Forms.Label()
        GajiPokokLabel = New System.Windows.Forms.Label()
        CType(Me.Db_penggajianDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KaryawanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KaryawanBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.KaryawanBindingNavigator.SuspendLayout()
        CType(Me.KaryawanDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'NIPLabel
        '
        NIPLabel.AutoSize = True
        NIPLabel.Location = New System.Drawing.Point(8, 307)
        NIPLabel.Name = "NIPLabel"
        NIPLabel.Size = New System.Drawing.Size(28, 13)
        NIPLabel.TabIndex = 2
        NIPLabel.Text = "NIP:"
        '
        'NamaKarLabel
        '
        NamaKarLabel.AutoSize = True
        NamaKarLabel.Location = New System.Drawing.Point(8, 333)
        NamaKarLabel.Name = "NamaKarLabel"
        NamaKarLabel.Size = New System.Drawing.Size(54, 13)
        NamaKarLabel.TabIndex = 4
        NamaKarLabel.Text = "Nama Kar"
        '
        'JenkelLabel
        '
        JenkelLabel.AutoSize = True
        JenkelLabel.Location = New System.Drawing.Point(8, 359)
        JenkelLabel.Name = "JenkelLabel"
        JenkelLabel.Size = New System.Drawing.Size(77, 13)
        JenkelLabel.TabIndex = 6
        JenkelLabel.Text = "Jenis Kelamin :"
        '
        'AlamatLabel
        '
        AlamatLabel.AutoSize = True
        AlamatLabel.Location = New System.Drawing.Point(8, 385)
        AlamatLabel.Name = "AlamatLabel"
        AlamatLabel.Size = New System.Drawing.Size(45, 13)
        AlamatLabel.TabIndex = 8
        AlamatLabel.Text = "Alamat :"
        '
        'No_hpLabel
        '
        No_hpLabel.AutoSize = True
        No_hpLabel.Location = New System.Drawing.Point(228, 308)
        No_hpLabel.Name = "No_hpLabel"
        No_hpLabel.Size = New System.Drawing.Size(39, 13)
        No_hpLabel.TabIndex = 10
        No_hpLabel.Text = "No HP"
        '
        'Tgl_lahirLabel
        '
        Tgl_lahirLabel.AutoSize = True
        Tgl_lahirLabel.Location = New System.Drawing.Point(228, 337)
        Tgl_lahirLabel.Name = "Tgl_lahirLabel"
        Tgl_lahirLabel.Size = New System.Drawing.Size(78, 13)
        Tgl_lahirLabel.TabIndex = 12
        Tgl_lahirLabel.Text = "Tanggal Lahir :"
        '
        'AgamaLabel
        '
        AgamaLabel.AutoSize = True
        AgamaLabel.Location = New System.Drawing.Point(228, 363)
        AgamaLabel.Name = "AgamaLabel"
        AgamaLabel.Size = New System.Drawing.Size(46, 13)
        AgamaLabel.TabIndex = 14
        AgamaLabel.Text = "Agama :"
        '
        'StatusLabel
        '
        StatusLabel.AutoSize = True
        StatusLabel.Location = New System.Drawing.Point(228, 389)
        StatusLabel.Name = "StatusLabel"
        StatusLabel.Size = New System.Drawing.Size(43, 13)
        StatusLabel.TabIndex = 16
        StatusLabel.Text = "Status :"
        '
        'Tgl_masukLabel
        '
        Tgl_masukLabel.AutoSize = True
        Tgl_masukLabel.Location = New System.Drawing.Point(537, 304)
        Tgl_masukLabel.Name = "Tgl_masukLabel"
        Tgl_masukLabel.Size = New System.Drawing.Size(87, 13)
        Tgl_masukLabel.TabIndex = 18
        Tgl_masukLabel.Text = "Tanggal Masuk :"
        '
        'JabatanLabel
        '
        JabatanLabel.AutoSize = True
        JabatanLabel.Location = New System.Drawing.Point(538, 333)
        JabatanLabel.Name = "JabatanLabel"
        JabatanLabel.Size = New System.Drawing.Size(51, 13)
        JabatanLabel.TabIndex = 20
        JabatanLabel.Text = "Jabatan :"
        '
        'GajiPokokLabel
        '
        GajiPokokLabel.AutoSize = True
        GajiPokokLabel.Location = New System.Drawing.Point(538, 365)
        GajiPokokLabel.Name = "GajiPokokLabel"
        GajiPokokLabel.Size = New System.Drawing.Size(65, 13)
        GajiPokokLabel.TabIndex = 22
        GajiPokokLabel.Text = "Gaji Pokok :"
        '
        'Db_penggajianDataSet
        '
        Me.Db_penggajianDataSet.DataSetName = "db_penggajianDataSet"
        Me.Db_penggajianDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'KaryawanBindingSource
        '
        Me.KaryawanBindingSource.DataMember = "karyawan"
        Me.KaryawanBindingSource.DataSource = Me.Db_penggajianDataSet
        '
        'KaryawanTableAdapter
        '
        Me.KaryawanTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.hrdTableAdapter = Nothing
        Me.TableAdapterManager.karyawanTableAdapter = Me.KaryawanTableAdapter
        Me.TableAdapterManager.transaksiTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = Penggajian_1.db_penggajianDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'KaryawanBindingNavigator
        '
        Me.KaryawanBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.KaryawanBindingNavigator.BindingSource = Me.KaryawanBindingSource
        Me.KaryawanBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.KaryawanBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.KaryawanBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.KaryawanBindingNavigatorSaveItem})
        Me.KaryawanBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.KaryawanBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.KaryawanBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.KaryawanBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.KaryawanBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.KaryawanBindingNavigator.Name = "KaryawanBindingNavigator"
        Me.KaryawanBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.KaryawanBindingNavigator.Size = New System.Drawing.Size(888, 25)
        Me.KaryawanBindingNavigator.TabIndex = 0
        Me.KaryawanBindingNavigator.Text = "BindingNavigator1"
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
        'KaryawanBindingNavigatorSaveItem
        '
        Me.KaryawanBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.KaryawanBindingNavigatorSaveItem.Image = CType(resources.GetObject("KaryawanBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.KaryawanBindingNavigatorSaveItem.Name = "KaryawanBindingNavigatorSaveItem"
        Me.KaryawanBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.KaryawanBindingNavigatorSaveItem.Text = "Save Data"
        '
        'KaryawanDataGridView
        '
        Me.KaryawanDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KaryawanDataGridView.AutoGenerateColumns = False
        Me.KaryawanDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KaryawanDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11})
        Me.KaryawanDataGridView.DataSource = Me.KaryawanBindingSource
        Me.KaryawanDataGridView.Location = New System.Drawing.Point(12, 28)
        Me.KaryawanDataGridView.Name = "KaryawanDataGridView"
        Me.KaryawanDataGridView.ReadOnly = True
        Me.KaryawanDataGridView.Size = New System.Drawing.Size(864, 257)
        Me.KaryawanDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "NIP"
        Me.DataGridViewTextBoxColumn1.HeaderText = "NIP"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "namaKar"
        Me.DataGridViewTextBoxColumn2.HeaderText = "namaKar"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Jenkel"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Jenkel"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "alamat"
        Me.DataGridViewTextBoxColumn4.HeaderText = "alamat"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "no_hp"
        Me.DataGridViewTextBoxColumn5.HeaderText = "no_hp"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "tgl_lahir"
        Me.DataGridViewTextBoxColumn6.HeaderText = "tgl_lahir"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "agama"
        Me.DataGridViewTextBoxColumn7.HeaderText = "agama"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "status"
        Me.DataGridViewTextBoxColumn8.HeaderText = "status"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "tgl_masuk"
        Me.DataGridViewTextBoxColumn9.HeaderText = "tgl_masuk"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "jabatan"
        Me.DataGridViewTextBoxColumn10.HeaderText = "jabatan"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "gajiPokok"
        Me.DataGridViewTextBoxColumn11.HeaderText = "gajiPokok"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'NIPTextBox
        '
        Me.NIPTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "NIP", True))
        Me.NIPTextBox.Location = New System.Drawing.Point(91, 304)
        Me.NIPTextBox.Name = "NIPTextBox"
        Me.NIPTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NIPTextBox.TabIndex = 3
        '
        'NamaKarTextBox
        '
        Me.NamaKarTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "namaKar", True))
        Me.NamaKarTextBox.Location = New System.Drawing.Point(91, 330)
        Me.NamaKarTextBox.Name = "NamaKarTextBox"
        Me.NamaKarTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NamaKarTextBox.TabIndex = 5
        '
        'JenkelTextBox
        '
        Me.JenkelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "Jenkel", True))
        Me.JenkelTextBox.Location = New System.Drawing.Point(91, 356)
        Me.JenkelTextBox.Name = "JenkelTextBox"
        Me.JenkelTextBox.Size = New System.Drawing.Size(100, 20)
        Me.JenkelTextBox.TabIndex = 7
        '
        'AlamatTextBox
        '
        Me.AlamatTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "alamat", True))
        Me.AlamatTextBox.Location = New System.Drawing.Point(91, 382)
        Me.AlamatTextBox.Name = "AlamatTextBox"
        Me.AlamatTextBox.Size = New System.Drawing.Size(100, 20)
        Me.AlamatTextBox.TabIndex = 9
        '
        'No_hpTextBox
        '
        Me.No_hpTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "no_hp", True))
        Me.No_hpTextBox.Location = New System.Drawing.Point(313, 304)
        Me.No_hpTextBox.Name = "No_hpTextBox"
        Me.No_hpTextBox.Size = New System.Drawing.Size(100, 20)
        Me.No_hpTextBox.TabIndex = 11
        '
        'Tgl_lahirDateTimePicker
        '
        Me.Tgl_lahirDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.KaryawanBindingSource, "tgl_lahir", True))
        Me.Tgl_lahirDateTimePicker.Location = New System.Drawing.Point(312, 333)
        Me.Tgl_lahirDateTimePicker.Name = "Tgl_lahirDateTimePicker"
        Me.Tgl_lahirDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.Tgl_lahirDateTimePicker.TabIndex = 13
        '
        'AgamaTextBox
        '
        Me.AgamaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "agama", True))
        Me.AgamaTextBox.Location = New System.Drawing.Point(312, 359)
        Me.AgamaTextBox.Name = "AgamaTextBox"
        Me.AgamaTextBox.Size = New System.Drawing.Size(100, 20)
        Me.AgamaTextBox.TabIndex = 15
        '
        'StatusTextBox
        '
        Me.StatusTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "status", True))
        Me.StatusTextBox.Location = New System.Drawing.Point(312, 385)
        Me.StatusTextBox.Name = "StatusTextBox"
        Me.StatusTextBox.Size = New System.Drawing.Size(100, 20)
        Me.StatusTextBox.TabIndex = 17
        '
        'Tgl_masukDateTimePicker
        '
        Me.Tgl_masukDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.KaryawanBindingSource, "tgl_masuk", True))
        Me.Tgl_masukDateTimePicker.Location = New System.Drawing.Point(637, 304)
        Me.Tgl_masukDateTimePicker.Name = "Tgl_masukDateTimePicker"
        Me.Tgl_masukDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.Tgl_masukDateTimePicker.TabIndex = 19
        '
        'JabatanTextBox
        '
        Me.JabatanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "jabatan", True))
        Me.JabatanTextBox.Location = New System.Drawing.Point(637, 330)
        Me.JabatanTextBox.Name = "JabatanTextBox"
        Me.JabatanTextBox.Size = New System.Drawing.Size(100, 20)
        Me.JabatanTextBox.TabIndex = 21
        '
        'GajiPokokTextBox
        '
        Me.GajiPokokTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KaryawanBindingSource, "gajiPokok", True))
        Me.GajiPokokTextBox.Location = New System.Drawing.Point(637, 362)
        Me.GajiPokokTextBox.Name = "GajiPokokTextBox"
        Me.GajiPokokTextBox.Size = New System.Drawing.Size(100, 20)
        Me.GajiPokokTextBox.TabIndex = 23
        '
        'btnExit
        '
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnExit.Location = New System.Drawing.Point(796, 401)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(80, 38)
        Me.btnExit.TabIndex = 24
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'form_laporanKaryawan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(888, 451)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(GajiPokokLabel)
        Me.Controls.Add(Me.GajiPokokTextBox)
        Me.Controls.Add(JabatanLabel)
        Me.Controls.Add(Me.JabatanTextBox)
        Me.Controls.Add(Tgl_masukLabel)
        Me.Controls.Add(Me.Tgl_masukDateTimePicker)
        Me.Controls.Add(StatusLabel)
        Me.Controls.Add(Me.StatusTextBox)
        Me.Controls.Add(AgamaLabel)
        Me.Controls.Add(Me.AgamaTextBox)
        Me.Controls.Add(Tgl_lahirLabel)
        Me.Controls.Add(Me.Tgl_lahirDateTimePicker)
        Me.Controls.Add(No_hpLabel)
        Me.Controls.Add(Me.No_hpTextBox)
        Me.Controls.Add(AlamatLabel)
        Me.Controls.Add(Me.AlamatTextBox)
        Me.Controls.Add(JenkelLabel)
        Me.Controls.Add(Me.JenkelTextBox)
        Me.Controls.Add(NamaKarLabel)
        Me.Controls.Add(Me.NamaKarTextBox)
        Me.Controls.Add(NIPLabel)
        Me.Controls.Add(Me.NIPTextBox)
        Me.Controls.Add(Me.KaryawanDataGridView)
        Me.Controls.Add(Me.KaryawanBindingNavigator)
        Me.Name = "form_laporanKaryawan"
        Me.Text = "Laporan Data Karyawan"
        CType(Me.Db_penggajianDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KaryawanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KaryawanBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.KaryawanBindingNavigator.ResumeLayout(False)
        Me.KaryawanBindingNavigator.PerformLayout()
        CType(Me.KaryawanDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Db_penggajianDataSet As db_penggajianDataSet
    Friend WithEvents KaryawanBindingSource As BindingSource
    Friend WithEvents KaryawanTableAdapter As db_penggajianDataSetTableAdapters.karyawanTableAdapter
    Friend WithEvents TableAdapterManager As db_penggajianDataSetTableAdapters.TableAdapterManager
    Friend WithEvents KaryawanBindingNavigator As BindingNavigator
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
    Friend WithEvents KaryawanBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents KaryawanDataGridView As DataGridView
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
    Friend WithEvents NIPTextBox As TextBox
    Friend WithEvents NamaKarTextBox As TextBox
    Friend WithEvents JenkelTextBox As TextBox
    Friend WithEvents AlamatTextBox As TextBox
    Friend WithEvents No_hpTextBox As TextBox
    Friend WithEvents Tgl_lahirDateTimePicker As DateTimePicker
    Friend WithEvents AgamaTextBox As TextBox
    Friend WithEvents StatusTextBox As TextBox
    Friend WithEvents Tgl_masukDateTimePicker As DateTimePicker
    Friend WithEvents JabatanTextBox As TextBox
    Friend WithEvents GajiPokokTextBox As TextBox
    Friend WithEvents btnExit As Button
End Class
