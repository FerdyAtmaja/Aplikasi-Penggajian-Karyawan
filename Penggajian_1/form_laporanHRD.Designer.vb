<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_laporanHRD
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
        Dim No_hrdLabel As System.Windows.Forms.Label
        Dim NamaHrdLabel As System.Windows.Forms.Label
        Dim TglLhrLabel As System.Windows.Forms.Label
        Dim AgamaHrdLabel As System.Windows.Forms.Label
        Dim StatusHrdLabel As System.Windows.Forms.Label
        Dim Tgl_mskLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(form_laporanHRD))
        Me.Db_penggajianDataSet = New Penggajian_1.db_penggajianDataSet()
        Me.HrdBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.HrdTableAdapter = New Penggajian_1.db_penggajianDataSetTableAdapters.hrdTableAdapter()
        Me.TableAdapterManager = New Penggajian_1.db_penggajianDataSetTableAdapters.TableAdapterManager()
        Me.HrdBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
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
        Me.HrdBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.HrdDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.No_hrdTextBox = New System.Windows.Forms.TextBox()
        Me.NamaHrdTextBox = New System.Windows.Forms.TextBox()
        Me.TglLhrDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AgamaHrdTextBox = New System.Windows.Forms.TextBox()
        Me.StatusHrdTextBox = New System.Windows.Forms.TextBox()
        Me.Tgl_mskDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.btnExit = New System.Windows.Forms.Button()
        No_hrdLabel = New System.Windows.Forms.Label()
        NamaHrdLabel = New System.Windows.Forms.Label()
        TglLhrLabel = New System.Windows.Forms.Label()
        AgamaHrdLabel = New System.Windows.Forms.Label()
        StatusHrdLabel = New System.Windows.Forms.Label()
        Tgl_mskLabel = New System.Windows.Forms.Label()
        CType(Me.Db_penggajianDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HrdBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HrdBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HrdBindingNavigator.SuspendLayout()
        CType(Me.HrdDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'No_hrdLabel
        '
        No_hrdLabel.AutoSize = True
        No_hrdLabel.Location = New System.Drawing.Point(9, 310)
        No_hrdLabel.Name = "No_hrdLabel"
        No_hrdLabel.Size = New System.Drawing.Size(54, 13)
        No_hrdLabel.TabIndex = 2
        No_hrdLabel.Text = "No HRD :"
        '
        'NamaHrdLabel
        '
        NamaHrdLabel.AutoSize = True
        NamaHrdLabel.Location = New System.Drawing.Point(9, 335)
        NamaHrdLabel.Name = "NamaHrdLabel"
        NamaHrdLabel.Size = New System.Drawing.Size(68, 13)
        NamaHrdLabel.TabIndex = 4
        NamaHrdLabel.Text = "Nama HRD :"
        '
        'TglLhrLabel
        '
        TglLhrLabel.AutoSize = True
        TglLhrLabel.Location = New System.Drawing.Point(9, 362)
        TglLhrLabel.Name = "TglLhrLabel"
        TglLhrLabel.Size = New System.Drawing.Size(78, 13)
        TglLhrLabel.TabIndex = 6
        TglLhrLabel.Text = "Tanggal Lahir :"
        '
        'AgamaHrdLabel
        '
        AgamaHrdLabel.AutoSize = True
        AgamaHrdLabel.Location = New System.Drawing.Point(313, 313)
        AgamaHrdLabel.Name = "AgamaHrdLabel"
        AgamaHrdLabel.Size = New System.Drawing.Size(73, 13)
        AgamaHrdLabel.TabIndex = 8
        AgamaHrdLabel.Text = "Agama HRD :"
        '
        'StatusHrdLabel
        '
        StatusHrdLabel.AutoSize = True
        StatusHrdLabel.Location = New System.Drawing.Point(313, 339)
        StatusHrdLabel.Name = "StatusHrdLabel"
        StatusHrdLabel.Size = New System.Drawing.Size(70, 13)
        StatusHrdLabel.TabIndex = 10
        StatusHrdLabel.Text = "Status HRD :"
        '
        'Tgl_mskLabel
        '
        Tgl_mskLabel.AutoSize = True
        Tgl_mskLabel.Location = New System.Drawing.Point(313, 365)
        Tgl_mskLabel.Name = "Tgl_mskLabel"
        Tgl_mskLabel.Size = New System.Drawing.Size(81, 13)
        Tgl_mskLabel.TabIndex = 12
        Tgl_mskLabel.Text = "Tanggal Masuk"
        '
        'Db_penggajianDataSet
        '
        Me.Db_penggajianDataSet.DataSetName = "db_penggajianDataSet"
        Me.Db_penggajianDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'HrdBindingSource
        '
        Me.HrdBindingSource.DataMember = "hrd"
        Me.HrdBindingSource.DataSource = Me.Db_penggajianDataSet
        '
        'HrdTableAdapter
        '
        Me.HrdTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.hrdTableAdapter = Me.HrdTableAdapter
        Me.TableAdapterManager.karyawanTableAdapter = Nothing
        Me.TableAdapterManager.transaksiTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = Penggajian_1.db_penggajianDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'HrdBindingNavigator
        '
        Me.HrdBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.HrdBindingNavigator.BindingSource = Me.HrdBindingSource
        Me.HrdBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.HrdBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.HrdBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.HrdBindingNavigatorSaveItem})
        Me.HrdBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.HrdBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.HrdBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.HrdBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.HrdBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.HrdBindingNavigator.Name = "HrdBindingNavigator"
        Me.HrdBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.HrdBindingNavigator.Size = New System.Drawing.Size(768, 25)
        Me.HrdBindingNavigator.TabIndex = 0
        Me.HrdBindingNavigator.Text = "BindingNavigator1"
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
        'HrdBindingNavigatorSaveItem
        '
        Me.HrdBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.HrdBindingNavigatorSaveItem.Image = CType(resources.GetObject("HrdBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.HrdBindingNavigatorSaveItem.Name = "HrdBindingNavigatorSaveItem"
        Me.HrdBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.HrdBindingNavigatorSaveItem.Text = "Save Data"
        '
        'HrdDataGridView
        '
        Me.HrdDataGridView.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HrdDataGridView.AutoGenerateColumns = False
        Me.HrdDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.HrdDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7})
        Me.HrdDataGridView.DataSource = Me.HrdBindingSource
        Me.HrdDataGridView.Location = New System.Drawing.Point(12, 28)
        Me.HrdDataGridView.Name = "HrdDataGridView"
        Me.HrdDataGridView.ReadOnly = True
        Me.HrdDataGridView.Size = New System.Drawing.Size(743, 257)
        Me.HrdDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "no_hrd"
        Me.DataGridViewTextBoxColumn1.HeaderText = "no_hrd"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "namaHrd"
        Me.DataGridViewTextBoxColumn2.HeaderText = "namaHrd"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "jenkel_hrd"
        Me.DataGridViewTextBoxColumn3.HeaderText = "jenkel_hrd"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "tglLhr"
        Me.DataGridViewTextBoxColumn4.HeaderText = "tglLhr"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "agamaHrd"
        Me.DataGridViewTextBoxColumn5.HeaderText = "agamaHrd"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "statusHrd"
        Me.DataGridViewTextBoxColumn6.HeaderText = "statusHrd"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "tgl_msk"
        Me.DataGridViewTextBoxColumn7.HeaderText = "tgl_msk"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'No_hrdTextBox
        '
        Me.No_hrdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HrdBindingSource, "no_hrd", True))
        Me.No_hrdTextBox.Location = New System.Drawing.Point(96, 306)
        Me.No_hrdTextBox.Name = "No_hrdTextBox"
        Me.No_hrdTextBox.Size = New System.Drawing.Size(100, 20)
        Me.No_hrdTextBox.TabIndex = 3
        '
        'NamaHrdTextBox
        '
        Me.NamaHrdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HrdBindingSource, "namaHrd", True))
        Me.NamaHrdTextBox.Location = New System.Drawing.Point(96, 332)
        Me.NamaHrdTextBox.Name = "NamaHrdTextBox"
        Me.NamaHrdTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NamaHrdTextBox.TabIndex = 5
        '
        'TglLhrDateTimePicker
        '
        Me.TglLhrDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.HrdBindingSource, "tglLhr", True))
        Me.TglLhrDateTimePicker.Location = New System.Drawing.Point(96, 357)
        Me.TglLhrDateTimePicker.Name = "TglLhrDateTimePicker"
        Me.TglLhrDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.TglLhrDateTimePicker.TabIndex = 7
        '
        'AgamaHrdTextBox
        '
        Me.AgamaHrdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HrdBindingSource, "agamaHrd", True))
        Me.AgamaHrdTextBox.Location = New System.Drawing.Point(401, 310)
        Me.AgamaHrdTextBox.Name = "AgamaHrdTextBox"
        Me.AgamaHrdTextBox.Size = New System.Drawing.Size(100, 20)
        Me.AgamaHrdTextBox.TabIndex = 9
        '
        'StatusHrdTextBox
        '
        Me.StatusHrdTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HrdBindingSource, "statusHrd", True))
        Me.StatusHrdTextBox.Location = New System.Drawing.Point(401, 336)
        Me.StatusHrdTextBox.Name = "StatusHrdTextBox"
        Me.StatusHrdTextBox.Size = New System.Drawing.Size(100, 20)
        Me.StatusHrdTextBox.TabIndex = 11
        '
        'Tgl_mskDateTimePicker
        '
        Me.Tgl_mskDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.HrdBindingSource, "tgl_msk", True))
        Me.Tgl_mskDateTimePicker.Location = New System.Drawing.Point(401, 362)
        Me.Tgl_mskDateTimePicker.Name = "Tgl_mskDateTimePicker"
        Me.Tgl_mskDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.Tgl_mskDateTimePicker.TabIndex = 13
        '
        'btnExit
        '
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnExit.Location = New System.Drawing.Point(681, 357)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(74, 41)
        Me.btnExit.TabIndex = 25
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'form_laporanHRD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(768, 410)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Tgl_mskLabel)
        Me.Controls.Add(Me.Tgl_mskDateTimePicker)
        Me.Controls.Add(StatusHrdLabel)
        Me.Controls.Add(Me.StatusHrdTextBox)
        Me.Controls.Add(AgamaHrdLabel)
        Me.Controls.Add(Me.AgamaHrdTextBox)
        Me.Controls.Add(TglLhrLabel)
        Me.Controls.Add(Me.TglLhrDateTimePicker)
        Me.Controls.Add(NamaHrdLabel)
        Me.Controls.Add(Me.NamaHrdTextBox)
        Me.Controls.Add(No_hrdLabel)
        Me.Controls.Add(Me.No_hrdTextBox)
        Me.Controls.Add(Me.HrdDataGridView)
        Me.Controls.Add(Me.HrdBindingNavigator)
        Me.Name = "form_laporanHRD"
        Me.Text = "Laporan Data HRD"
        CType(Me.Db_penggajianDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HrdBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HrdBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HrdBindingNavigator.ResumeLayout(False)
        Me.HrdBindingNavigator.PerformLayout()
        CType(Me.HrdDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Db_penggajianDataSet As db_penggajianDataSet
    Friend WithEvents HrdBindingSource As BindingSource
    Friend WithEvents HrdTableAdapter As db_penggajianDataSetTableAdapters.hrdTableAdapter
    Friend WithEvents TableAdapterManager As db_penggajianDataSetTableAdapters.TableAdapterManager
    Friend WithEvents HrdBindingNavigator As BindingNavigator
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
    Friend WithEvents HrdBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents HrdDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents No_hrdTextBox As TextBox
    Friend WithEvents NamaHrdTextBox As TextBox
    Friend WithEvents TglLhrDateTimePicker As DateTimePicker
    Friend WithEvents AgamaHrdTextBox As TextBox
    Friend WithEvents StatusHrdTextBox As TextBox
    Friend WithEvents Tgl_mskDateTimePicker As DateTimePicker
    Friend WithEvents btnExit As Button
End Class
