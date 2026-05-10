Option Strict On
Module H9Q1
    'Action: Procedure counts the number of even numbers and displays after 3 calls
    'Parameters:
    '   In: Number
    '   Out: Number of even numbers
    'Precondition: Number
    Sub Even(ByVal N As Integer)
        Static EvenNum As Integer = 0
        Static NumCalled As Integer = 0
        NumCalled += 1

        If (N Mod 2 = 0 And N <> 0) Then
            EvenNum += 1
        End If

        If (NumCalled = 3) Then
            Console.WriteLine("There are {0} even numbers", EvenNum)
            Console.WriteLine()
            NumCalled = 0
        End If
    End Sub
    '********************************************************************************************************************
    Sub Main()
        Dim Num As Integer

        Do
            Console.Write("Enter number, 0 to quit - ")
            Num = CInt(Console.ReadLine())
            Even(Num)
        Loop While (Num <> 0)

    End Sub
End Module
