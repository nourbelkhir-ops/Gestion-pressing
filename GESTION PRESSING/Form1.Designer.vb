<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New ComponentModel.Container()
        gbvetement = New GroupBox()
        RadioButton3 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        gbtype = New GroupBox()
        RadioButton4 = New RadioButton()
        RadioButton5 = New RadioButton()
        RadioButton6 = New RadioButton()
        GroupBox3 = New GroupBox()
        cbdefroissage = New CheckBox()
        cbantitache = New CheckBox()
        btnajouter = New Button()
        btnannuler = New Button()
        numrarticles = New DomainUpDown()
        dgvArticles = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        label1 = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        gbvetement.SuspendLayout()
        gbtype.SuspendLayout()
        GroupBox3.SuspendLayout()
        CType(dgvArticles, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' gbvetement
        ' 
        gbvetement.Controls.Add(RadioButton3)
        gbvetement.Controls.Add(RadioButton2)
        gbvetement.Controls.Add(RadioButton1)
        gbvetement.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        gbvetement.ForeColor = Color.BlueViolet
        gbvetement.Location = New Point(12, 34)
        gbvetement.Name = "gbvetement"
        gbvetement.Size = New Size(250, 204)
        gbvetement.TabIndex = 0
        gbvetement.TabStop = False
        gbvetement.Text = "Choix de vetement"
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.ForeColor = Color.Black
        RadioButton3.Location = New Point(20, 153)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(122, 35)
        RadioButton3.TabIndex = 4
        RadioButton3.TabStop = True
        RadioButton3.Text = "chemise"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.ForeColor = Color.Black
        RadioButton2.Location = New Point(20, 95)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(141, 35)
        RadioButton2.TabIndex = 3
        RadioButton2.TabStop = True
        RadioButton2.Text = "pantallon"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.ForeColor = Color.Black
        RadioButton1.Location = New Point(20, 37)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(83, 35)
        RadioButton1.TabIndex = 2
        RadioButton1.TabStop = True
        RadioButton1.Text = "robe"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' gbtype
        ' 
        gbtype.Controls.Add(RadioButton4)
        gbtype.Controls.Add(RadioButton5)
        gbtype.Controls.Add(RadioButton6)
        gbtype.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        gbtype.ForeColor = Color.BlueViolet
        gbtype.Location = New Point(313, 74)
        gbtype.Name = "gbtype"
        gbtype.Size = New Size(250, 210)
        gbtype.TabIndex = 0
        gbtype.TabStop = False
        gbtype.Text = "Type de nettoyage"
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.ForeColor = Color.Black
        RadioButton4.Location = New Point(22, 37)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(195, 35)
        RadioButton4.TabIndex = 5
        RadioButton4.TabStop = True
        RadioButton4.Text = "nettoage a dec"
        RadioButton4.UseVisualStyleBackColor = True
        ' 
        ' RadioButton5
        ' 
        RadioButton5.AutoSize = True
        RadioButton5.ForeColor = Color.Black
        RadioButton5.Location = New Point(31, 157)
        RadioButton5.Name = "RadioButton5"
        RadioButton5.Size = New Size(144, 35)
        RadioButton5.TabIndex = 6
        RadioButton5.TabStop = True
        RadioButton5.Text = "repassage"
        RadioButton5.UseVisualStyleBackColor = True
        ' 
        ' RadioButton6
        ' 
        RadioButton6.AutoSize = True
        RadioButton6.ForeColor = Color.Black
        RadioButton6.Location = New Point(31, 96)
        RadioButton6.Name = "RadioButton6"
        RadioButton6.Size = New Size(108, 35)
        RadioButton6.TabIndex = 7
        RadioButton6.TabStop = True
        RadioButton6.Text = "lavage"
        RadioButton6.UseVisualStyleBackColor = True
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(cbdefroissage)
        GroupBox3.Controls.Add(cbantitache)
        GroupBox3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox3.ForeColor = Color.BlueViolet
        GroupBox3.Location = New Point(24, 276)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(250, 125)
        GroupBox3.TabIndex = 0
        GroupBox3.TabStop = False
        GroupBox3.Text = "Supplement"
        ' 
        ' cbdefroissage
        ' 
        cbdefroissage.AutoSize = True
        cbdefroissage.ForeColor = Color.Black
        cbdefroissage.Location = New Point(8, 34)
        cbdefroissage.Name = "cbdefroissage"
        cbdefroissage.Size = New Size(160, 35)
        cbdefroissage.TabIndex = 5
        cbdefroissage.Text = "défroissage"
        cbdefroissage.UseVisualStyleBackColor = True
        ' 
        ' cbantitache
        ' 
        cbantitache.AutoSize = True
        cbantitache.ForeColor = Color.Black
        cbantitache.Location = New Point(8, 84)
        cbantitache.Name = "cbantitache"
        cbantitache.Size = New Size(150, 35)
        cbantitache.TabIndex = 6
        cbantitache.Text = "anti_tache"
        cbantitache.UseVisualStyleBackColor = True
        ' 
        ' btnajouter
        ' 
        btnajouter.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnajouter.Location = New Point(528, 362)
        btnajouter.Name = "btnajouter"
        btnajouter.Size = New Size(108, 44)
        btnajouter.TabIndex = 0
        btnajouter.Text = "Ajouter"
        btnajouter.UseVisualStyleBackColor = True
        ' 
        ' btnannuler
        ' 
        btnannuler.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnannuler.Location = New Point(743, 360)
        btnannuler.Name = "btnannuler"
        btnannuler.Size = New Size(119, 46)
        btnannuler.TabIndex = 1
        btnannuler.Text = "Annuler"
        btnannuler.UseVisualStyleBackColor = True
        ' 
        ' numrarticles
        ' 
        numrarticles.Location = New Point(965, 276)
        numrarticles.Name = "numrarticles"
        numrarticles.Size = New Size(150, 27)
        numrarticles.TabIndex = 7
        ' 
        ' dgvArticles
        ' 
        dgvArticles.AllowUserToOrderColumns = True
        dgvArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvArticles.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4})
        dgvArticles.Location = New Point(614, 34)
        dgvArticles.Name = "dgvArticles"
        dgvArticles.RowHeadersWidth = 51
        dgvArticles.Size = New Size(530, 188)
        dgvArticles.TabIndex = 8
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "vetements"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "type de nettoyage"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "supplement"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "nombre"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 125
        ' 
        ' label1
        ' 
        label1.AutoSize = True
        label1.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        label1.Location = New Point(712, 276)
        label1.Name = "label1"
        label1.Size = New Size(187, 31)
        label1.TabIndex = 9
        label1.Text = "nombre d'article"
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Thistle
        ClientSize = New Size(1177, 450)
        Controls.Add(label1)
        Controls.Add(dgvArticles)
        Controls.Add(numrarticles)
        Controls.Add(btnajouter)
        Controls.Add(btnannuler)
        Controls.Add(GroupBox3)
        Controls.Add(gbtype)
        Controls.Add(gbvetement)
        Name = "Form1"
        Text = "Form1"
        gbvetement.ResumeLayout(False)
        gbvetement.PerformLayout()
        gbtype.ResumeLayout(False)
        gbtype.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(dgvArticles, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents gbvetement As GroupBox
    Friend WithEvents gbtype As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btnajouter As Button
    Friend WithEvents btnannuler As Button
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents RadioButton6 As RadioButton
    Friend WithEvents cbdefroissage As CheckBox
    Friend WithEvents cbantitache As CheckBox
    Friend WithEvents numrarticles As DomainUpDown
    Friend WithEvents dgvArticles As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents label1 As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
