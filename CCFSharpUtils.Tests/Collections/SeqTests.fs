namespace CCFSharpUtils.Tests.Collections

open Xunit
open CCFSharpUtils.Collections
open System

module SeqTests =

    module TakeLastTests =

        [<Fact>]
        let ``returns last items when enough items in the sequence`` () =
            let s = seq { for i in 1..10 do i }
            let expected = seq { for i in 6..10 do i }
            let actual = s |> Seq.takeLast 5
            Assert.Equal<int seq>(expected, actual)

        [<Fact>]
        let ``returns entire sequence when count exceeds its length`` () =
            let s = seq { for i in 1..10 do i }
            let expected = s
            let actual = s |> Seq.takeLast 1_000
            Assert.Equal<int seq>(expected, actual)

        [<Fact>]
        let ``returns empty sequence when no items in the sequence`` () =
            let s = Seq.empty<int>
            let expected = s
            let actual = s |> Seq.takeLast 1_000
            Assert.Equal<int seq>(expected, actual)

        [<Fact>]
        let ``returns empty collection when count is negative`` () =
            let s = seq { for i in 1..10 do i }
            let expected = Seq.empty<int>
            let actual = s |> Seq.takeLast -5
            Assert.Equal<int seq>(expected, actual)

        [<Fact>]
        let ``throws when sequence is null`` () =
            Assert.Throws<ArgumentNullException>(fun _ -> null |> Seq.takeLast 1 |> ignore)

    module Contains'Tests =

        [<Fact>]
        let ``contains' returns true when exact match exists`` () =
            let input = ["Hello"; "World"; "Test"]
            Assert.True <| Seq.contains' "Hello" input
            Assert.True <| Seq.contains' "World" input
            Assert.True <| Seq.contains' "Test" input

        [<Fact>]
        let ``contains' returns true when exists but case differs`` () =
            let input = ["hello"; "WORLD"; "test"]
            Assert.True <| Seq.contains' "Hello" input
            Assert.True <| Seq.contains' "hello" input
            Assert.True <| Seq.contains' "HELLO" input
            Assert.True <| Seq.contains' "wOrLd" input
            Assert.True <| Seq.contains' "tESt" input
            Assert.True <| Seq.contains' "TEST" input

        [<Fact>]
        let ``contains' returns false when text not in sequence`` () =
            let input = ["Hello"; "World"; "Test"]
            Assert.False <| Seq.contains' "Missing" input

        [<Fact>]
        let ``contains' works with empty sequence`` () =
            Assert.False <| Seq.contains' "Any" []

        [<Fact>]
        let ``contains' handles null or empty strings`` () =
            let input = [String.Empty; null; "Test"]
            Assert.True <| Seq.contains' String.Empty input
            Assert.True <| Seq.contains' null input

        [<Fact>]
        let ``contains' handles Japanese strings`` () =
            let input = ["関数型プログラミング"; "楽しいぞ"]
            Assert.True <| Seq.contains' "関数型プログラミング" input
            Assert.False <| Seq.contains' "いや、楽しくないや" input

    module EnsureOneTests =

        let emptyErr = "empty error"
        let multipleErr = "multiple error"

        [<Fact>]
        let ``returns Error with emptyErr when sequence is empty`` () =
            let result = Seq.empty<int> |> Seq.ensureOne emptyErr multipleErr
            match result with
            | Error e -> Assert.Equal(emptyErr, e)
            | Ok _    -> failwith "Expected Error for empty sequence"

        [<Fact>]
        let ``returns Ok with the original sequence when it has exactly one element`` () =
            let single = seq { yield 100 }
            let result = single |> Seq.ensureOne emptyErr multipleErr
            match result with
            | Ok x    -> Assert.Equal(single |> Seq.toList |> Seq.head,
                                           x |> Seq.toList |> Seq.head)
            | Error e -> failwithf $"Expected Ok but got Error %s{e}"

        [<Fact>]
        let ``returns Error with multipleErr when sequence has more than one element`` () =
            let many = seq { yield 1; yield 2 }
            let result = many |> Seq.ensureOne emptyErr multipleErr
            match result with
            | Error e -> Assert.Equal(multipleErr, e)
            | Ok _    -> failwith "Expected Error for multiple-element sequence"

    module EnsureSizeTests =

        let tooSmallErr = "too small"
        let tooLargeErr = "too large"

        [<Fact>]
        let ``returns Error with tooSmallErr when sequence is smaller than target`` () =
            let target = 3
            let s = seq { 1; 2 }
            match s |> Seq.ensureSize target tooSmallErr tooLargeErr with
            | Error e -> Assert.Equal(tooSmallErr, e)
            | Ok _    -> failwith "Expected Error for sequence smaller than target"

        [<Fact>]
        let ``returns Ok with the original sequence when length equals target`` () =
            let target = 2
            let s = seq { 10; 20 }
            match s |> Seq.ensureSize target tooSmallErr tooLargeErr with
            | Ok s'   -> Assert.Equal<int seq>(s', s)
            | Error e -> failwithf $"Expected Ok but got Error %s{e}"

        [<Fact>]
        let ``returns Error with tooLargeErr when sequence is larger than target`` () =
            let target = 1
            let s = seq { 1; 2; 3 }
            match s |> Seq.ensureSize target tooSmallErr tooLargeErr with
            | Error e -> Assert.Equal(tooLargeErr, e)
            | Ok _    -> failwith "Expected Error for sequence larger than target"

        let ``returns Ok for empty seq when target size is 0`` () =
            let target = 0
            let emptySeq : int seq = seq { }
            match emptySeq |> Seq.ensureSize target tooSmallErr tooLargeErr with
            | Ok seq' -> Assert.Equal<int seq>(seq', emptySeq)
            | Error e -> failwithf $"Expected Ok but got Error %s{e}"

        [<Fact>]
        let ``throws for negative target size`` () =
            let negativeTarget = -1
            let s = seq { 1 }
            Assert.Throws<ArgumentException>(fun () ->
                s
                |> Seq.ensureSize negativeTarget tooSmallErr tooLargeErr
                |> ignore)

    module TryGetSingleTests =

        let emptyErr = "empty error"
        let multipleErr = "multiple error"

        [<Fact>]
        let ``returns Error with emptyErr when sequence is empty`` () =
            let result = Seq.empty<int> |> Seq.tryGetSingle emptyErr multipleErr
            match result with
            | Error e -> Assert.Equal(emptyErr, e)
            | Ok v    -> failwithf $"Expected Error but got Ok %d{v}"

        [<Fact>]
        let ``returns Ok with the single element when sequence has exactly one element`` () =
            let single = seq { yield 99 }
            let result = single |> Seq.tryGetSingle emptyErr multipleErr
            match result with
            | Ok v    -> Assert.Equal(99, v)
            | Error e -> failwithf $"Expected Ok but got Error %s{e}"

        [<Fact>]
        let ``returns Error with multipleErr when sequence has multiple elements`` () =
            let many = seq { yield 1; yield 2; yield 3 }
            let result = many |> Seq.tryGetSingle emptyErr multipleErr
            match result with
            | Error e -> Assert.Equal(multipleErr, e)
            | Ok v    -> failwithf $"Expected Error but got Ok %d{v}"
