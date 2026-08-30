Imports System
Imports System.Collections.Generic
Imports System.Linq

Module Module1

    Sub Main()

        Console.WriteLine("MAP, FILTER, REDUCE, AND MEMOIZATION")
        Console.WriteLine("====================================")
        Console.WriteLine()

        ' =========================================
        ' 1. CREATE A LIST OF NUMBERS
        ' =========================================

        Dim nums As List(Of Integer) =
            Enumerable.Range(1, 10).ToList()

        Console.WriteLine("Original numbers:")
        Console.WriteLine(String.Join(", ", nums))
        Console.WriteLine()


        ' =========================================
        ' 2. MAP - SELECT
        ' =========================================

        ' Transform each number into its square
        Dim squares =
            nums.Select(Function(n) n * n).ToList()

        Console.WriteLine("MAP - Squares:")
        Console.WriteLine(String.Join(", ", squares))
        Console.WriteLine()


        ' =========================================
        ' 3. FILTER - WHERE
        ' =========================================

        ' Keep only even numbers
        Dim evens =
            nums.Where(Function(n) n Mod 2 = 0).ToList()

        Console.WriteLine("FILTER - Even numbers:")
        Console.WriteLine(String.Join(", ", evens))
        Console.WriteLine()


        ' =========================================
        ' 4. REDUCE - AGGREGATE
        ' =========================================

        ' Add all numbers together
        Dim total As Integer =
            nums.Aggregate(
                0,
                Function(acc, n) acc + n)

        Console.WriteLine("REDUCE - Total:")
        Console.WriteLine(total)
        Console.WriteLine()


        ' =========================================
        ' 5. MEMOIZED FIBONACCI
        ' =========================================

        Console.WriteLine("MEMOIZATION - Fibonacci:")
        Console.WriteLine()

        Dim fib As Func(Of Long, Long) = Nothing

        fib =
            Memoize(
                Function(n As Long) As Long

                    If n <= 1 Then
                        Return n
                    End If

                    Return fib(n - 1) + fib(n - 2)

                End Function)

        Console.WriteLine("Fibonacci(10) = " & fib(10))
        Console.WriteLine("Fibonacci(20) = " & fib(20))
        Console.WriteLine("Fibonacci(45) = " & fib(45))

        Console.WriteLine()
        Console.WriteLine("Press any key to exit...")
        Console.ReadKey()

    End Sub


    ' =============================================
    ' GENERIC MEMOIZE FUNCTION
    ' =============================================

    Public Function Memoize(Of TIn, TOut)(
        f As Func(Of TIn, TOut)) As Func(Of TIn, TOut)

        Dim cache As New Dictionary(Of TIn, TOut)()

        Return Function(x As TIn) As TOut

                   Dim value As TOut = Nothing

                   ' Check whether the result
                   ' has already been calculated
                   If Not cache.TryGetValue(x, value) Then

                       ' Calculate the result
                       value = f(x)

                       ' Store it for future use
                       cache(x) = value

                   End If

                   Return value

               End Function

    End Function

End Module

