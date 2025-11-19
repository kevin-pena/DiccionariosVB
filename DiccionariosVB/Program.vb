Imports System.Collections.Generic
Imports System.Collections.Concurrent
Imports System.Collections.Immutable
Imports System.Collections.ObjectModel

Module Program

    Sub Main()
        Dim op As String

        Do
            Console.Clear()
            Console.WriteLine("MENÚ PRINCIPAL")
            Console.WriteLine("1. SortedDictionary")
            Console.WriteLine("2. ConcurrentDictionary")
            Console.WriteLine("3. ImmutableDictionary")
            Console.WriteLine("4. ReadOnlyDictionary")
            Console.WriteLine("0. Salir")
            Console.Write("Elija: ")
            op = Console.ReadLine()

            Select Case op
                Case "1" : MenuSortedDictionary()
                Case "2" : MenuConcurrentDictionary()
                Case "3" : MenuImmutableDictionary()
                Case "4" : MenuReadOnlyDictionary()
            End Select

        Loop While op <> "0"
    End Sub

    '              SORTED DICTIONARY
    Sub MenuSortedDictionary()
        Dim sorted As New SortedDictionary(Of String, Integer) From {
            {"Zorro", 9},
            {"Gato", 3},
            {"Perro", 7}
        }

        Dim op As String

        Do
            Console.Clear()
            Console.WriteLine("SortedDictionary")
            Console.WriteLine("1. Agregar")
            Console.WriteLine("2. Eliminar")
            Console.WriteLine("3. Buscar por clave (TryGetValue)")
            Console.WriteLine("4. Buscar por valor")
            Console.WriteLine("5. Mostrar todos")
            Console.WriteLine("6. Clear")
            Console.WriteLine("0. Volver")
            Console.Write("Elija: ")
            op = Console.ReadLine()

            Select Case op
                Case "1"
                    Console.Write("Clave: ")
                    Dim k = Console.ReadLine()
                    Console.Write("Valor: ")
                    Dim v = Integer.Parse(Console.ReadLine())
                    sorted(k) = v

                Case "2"
                    Console.Write("Clave a eliminar: ")
                    Dim e = Console.ReadLine()
                    sorted.Remove(e)

                Case "3"
                    Console.Write("Clave: ")
                    Dim b = Console.ReadLine()
                    Dim val As Integer
                    If sorted.TryGetValue(b, val) Then
                        Console.WriteLine("Valor: " & val)
                    Else
                        Console.WriteLine("No existe")
                    End If
                    Console.ReadKey()

                Case "4"
                    Console.Write("Valor: ")
                    Dim valorBuscado = Integer.Parse(Console.ReadLine())
                    Console.WriteLine(If(sorted.ContainsValue(valorBuscado), "Existe", "No existe"))
                    Console.ReadKey()

                Case "5"
                    For Each kv In sorted
                        Console.WriteLine($"{kv.Key} -> {kv.Value}")
                    Next
                    Console.ReadKey()

                Case "6"
                    sorted.Clear()
                    Console.WriteLine("Diccionario limpiado.")
                    Console.ReadKey()

            End Select

        Loop While op <> "0"
    End Sub

    '           CONCURRENT DICTIONARY
    Sub MenuConcurrentDictionary()
        Dim concurrent As New ConcurrentDictionary(Of String, Integer)
        concurrent.TryAdd("Uno", 1)
        concurrent.TryAdd("Dos", 2)

        Dim op As String

        Do
            Console.Clear()
            Console.WriteLine("ConcurrentDictionary")
            Console.WriteLine("1. Agregar (TryAdd)")
            Console.WriteLine("2. Eliminar (TryRemove)")
            Console.WriteLine("3. Buscar (TryGetValue)")
            Console.WriteLine("4. AddOrUpdate")
            Console.WriteLine("5. GetOrAdd")
            Console.WriteLine("6. TryUpdate")
            Console.WriteLine("7. Ver si está vacío (IsEmpty)")
            Console.WriteLine("8. Mostrar todos")
            Console.WriteLine("0. Volver")
            Console.Write("Elija: ")
            op = Console.ReadLine()

            Select Case op
                Case "1"
                    Console.Write("Clave: ")
                    Dim k = Console.ReadLine()
                    Console.Write("Valor: ")
                    Dim v = Integer.Parse(Console.ReadLine())
                    concurrent.TryAdd(k, v)

                Case "2"
                    Console.Write("Clave a eliminar: ")
                    Dim e = Console.ReadLine()
                    Dim removed As Integer
                    concurrent.TryRemove(e, removed)

                Case "3"
                    Console.Write("Clave: ")
                    Dim b = Console.ReadLine()
                    Dim val As Integer
                    If concurrent.TryGetValue(b, val) Then
                        Console.WriteLine("Valor: " & val)
                    Else
                        Console.WriteLine("No existe")
                    End If
                    Console.ReadKey()

                Case "4"
                    Console.Write("Clave: ")
                    Dim au = Console.ReadLine()
                    Dim resultAU = concurrent.AddOrUpdate(au, 1, Function(key, old) old + 1)
                    Console.WriteLine("Nuevo valor: " & resultAU)
                    Console.ReadKey()

                Case "5"
                    Console.Write("Clave: ")
                    Dim goa = Console.ReadLine()
                    Dim resultGOA = concurrent.GetOrAdd(goa, Function(k2) 100)
                    Console.WriteLine("Valor obtenido: " & resultGOA)
                    Console.ReadKey()

                Case "6"
                    Console.Write("Clave: ")
                    Dim tu = Console.ReadLine()

                    Console.Write("Valor actual esperado: ")
                    Dim expected = Integer.Parse(Console.ReadLine())

                    Console.Write("Nuevo valor: ")
                    Dim newVal = Integer.Parse(Console.ReadLine())

                    Dim updated = concurrent.TryUpdate(tu, newVal, expected)
                    Console.WriteLine(If(updated, "Actualizado", "No se pudo actualizar"))
                    Console.ReadKey()

                Case "7"
                    Console.WriteLine(If(concurrent.IsEmpty, "Está vacío", "Tiene elementos"))
                    Console.ReadKey()

                Case "8"
                    For Each kv In concurrent
                        Console.WriteLine($"{kv.Key} -> {kv.Value}")
                    Next
                    Console.ReadKey()

            End Select

        Loop While op <> "0"
    End Sub

    '              IMMUTABLE DICTIONARY
    Sub MenuImmutableDictionary()
        Dim immutable As ImmutableDictionary(Of String, Integer) =
            ImmutableDictionary(Of String, Integer).Empty.
            Add("Rojo", 1).
            Add("Azul", 2)

        Dim op As String

        Do
            Console.Clear()
            Console.WriteLine("ImmutableDictionary")
            Console.WriteLine("1. Add")
            Console.WriteLine("2. Remove")
            Console.WriteLine("3. SetItem")
            Console.WriteLine("4. Clear")
            Console.WriteLine("5. Usar Builder")
            Console.WriteLine("6. AddRange")
            Console.WriteLine("7. RemoveRange")
            Console.WriteLine("8. Mostrar todos")
            Console.WriteLine("0. Volver")
            Console.Write("Elija: ")
            op = Console.ReadLine()

            Select Case op
                Case "1"
                    Console.Write("Clave: ")
                    Dim k = Console.ReadLine()
                    Console.Write("Valor: ")
                    Dim v = Integer.Parse(Console.ReadLine())
                    immutable = immutable.Add(k, v)

                Case "2"
                    Console.Write("Clave a eliminar: ")
                    Dim e = Console.ReadLine()
                    immutable = immutable.Remove(e)

                Case "3"
                    Console.Write("Clave: ")
                    Dim si = Console.ReadLine()
                    Console.Write("Nuevo valor: ")
                    Dim nv = Integer.Parse(Console.ReadLine())
                    immutable = immutable.SetItem(si, nv)

                Case "4"
                    immutable = immutable.Clear()
                    Console.WriteLine("Diccionario vaciado.")
                    Console.ReadKey()

                Case "5"
                    Dim builder = immutable.ToBuilder()
                    builder("Extra") = 999
                    immutable = builder.ToImmutable()
                    Console.WriteLine("Modificado con Builder.")
                    Console.ReadKey()

                Case "6"
                    immutable = immutable.AddRange({
                        New KeyValuePair(Of String, Integer)("X", 10),
                        New KeyValuePair(Of String, Integer)("Y", 20)
                    })

                Case "7"
                    immutable = immutable.RemoveRange({"Rojo", "X"})

                Case "8"
                    For Each kv In immutable
                        Console.WriteLine($"{kv.Key} -> {kv.Value}")
                    Next
                    Console.ReadKey()

            End Select

        Loop While op <> "0"
    End Sub

    '             READONLY DICTIONARY

    Sub MenuReadOnlyDictionary()
        Dim baseDict As New Dictionary(Of String, Integer) From {
        {"Uno", 1},
        {"Dos", 2},
        {"Tres", 3}
    }

        Dim readOnlyDict = New ReadOnlyDictionary(Of String, Integer)(baseDict)

        Dim op As String

        Do
            Console.Clear()
            Console.WriteLine("ReadOnlyDictionary")
            Console.WriteLine("1. Buscar por clave")
            Console.WriteLine("2. Buscar por valor")
            Console.WriteLine("3. Mostrar todos")
            Console.WriteLine("0. Volver")
            Console.Write("Elija: ")
            op = Console.ReadLine()

            Select Case op
                Case "1"
                    Console.Write("Clave: ")
                    Dim k = Console.ReadLine()
                    Dim val As Integer
                    If readOnlyDict.TryGetValue(k, val) Then
                        Console.WriteLine("Valor: " & val)
                    Else
                        Console.WriteLine("No existe")
                    End If
                    Console.ReadKey()

                Case "2"
                    Console.Write("Valor: ")
                    Dim v = Integer.Parse(Console.ReadLine())
                    Console.WriteLine(If(readOnlyDict.Values.Contains(v), "Existe", "No existe"))
                    Console.ReadKey()

                Case "3"
                    For Each kv In readOnlyDict
                        Console.WriteLine($"{kv.Key} -> {kv.Value}")
                    Next
                    Console.ReadKey()

            End Select

        Loop While op <> "0"
    End Sub
End Module