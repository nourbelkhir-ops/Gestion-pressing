Module Vetements

    Public Structure Article
            Dim code As String
            Dim vetement As String
            Dim typenettoyage As String
            Dim nombre As Integer
            Public supplément As List(Of Boolean)
            Public Sub initArticle()
                supplément = New List(Of Boolean)({False, False})
            End Sub
        End Structure
        Public listeArticles As New List(Of Article)
        Public Sub AjouterArticles(A As Article)
            A.code = A.vetement.Substring(1, 2) & "_" & listeArticles.Count
            listeArticles.Add(A)
        End Sub


    End Module


