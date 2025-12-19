Imports System.Runtime.InteropServices.JavaScript


Public Class Form1
        Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter.Click
            Dim article As Article
            Dim test As Boolean = False
            For Each ctrl In gbvetement.Controls
                If ctrl.checked Then
                    article.vetement = ctrl.text
                    test = True
                End If
            Next
            If test = False Then
                ErrorProvider1.SetError(gbvetement, "choisir un vetement!!")
                Return
            End If
            test = False
            For Each ctrl In gbtype.Controls
                If ctrl.checked Then
                    article.typenettoyage = ctrl.text
                    test = True
                End If
            Next
            If test = False Then
                ErrorProvider1.SetError(gbvetement, "choisir un type de nettoyage!!")
                Return
            End If
            Dim nb As Integer
        nb = CInt(numrarticles..Value)
        If nb = 0 Then
                ErrorProvider1.SetError(gbtype, "veillez Donner un nombre  > 0  : ")
                Return
            End If
            article.initArticle()
        If cbdefroissage.Checked Then
            article.supplément(0) = True
        End If
        If cbantitache.Checked Then
            article.supplément(1) = True
        End If
        AjouterArticles(article)
            '
            'Init()
            MAJ_DGV()
        End Sub
        Public Sub MAJ_DGV()
            dgvArticles.Rows.Clear()
            For Each i In listeArticles
                Dim chsupp As String = ""
                If i.supplément(0) = True Then
                    chsupp = "défroissage"
                End If
                If i.supplément(1) = True Then
                    chsupp = chsupp & "anti taches"
                End If
                dgvArticles.Rows.Add(i.code, i.vetement, i.typenettoyage, chsupp, i.nombre)
            Next
        End Sub

    End Class


