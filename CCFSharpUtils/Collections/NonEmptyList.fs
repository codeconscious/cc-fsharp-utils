namespace CCFSharpUtils.Collections

open CCFSharpUtils
open FSharpPlus.Data
open System

[<RequireQualifiedAccess>]
module NonEmptyList =
    open System.Linq

    let doesNotContain (x: 'a) : 'a nlist -> bool =
        not << NonEmptyList.contains x

    let takeLast (count: int) (lst: 'a nlist) : 'a nlist =
        lst
        |> NonEmptyList.rev
        |> NonEmptyList.truncate count
        |> NonEmptyList.rev

    let hasOne (lst: 'a nlist) : bool =
        lst |> NonEmptyList.length |> Num.isOne

    let hasMultiple (lst: 'a nlist) : bool =
        lst |> NonEmptyList.length |> (<) 1

    let ensureOne (multipleErr: 'a) (lst: 'b nlist) : Result<'b nlist, 'a> =
        if Num.isOne lst.Length
        then Ok lst
        else Error multipleErr

    /// If the non-empty list contains one item, returns it wrapped in Success.
    /// Otherwise, returns the error. Intended to be used with F#+'s Validation.
    let ensureOneV
        (xs: 'a nlist)
        (tooManyErr: 'err)
        : Validation<'err NonEmptyList, 'a> =

        if Num.isOne xs.Length
        then Success (NonEmptyList.head xs)
        else Failure (NonEmptyList.singleton tooManyErr)

    let ensureSize (targetSize: int) (tooSmallErr: 'err) (tooLargeErr: 'err) (lst: 'a nlist): Result<'a nlist, 'err> =
        if Num.isNeg targetSize then
            invalidArg (nameof targetSize) "Target size cannot be negative."
        elif Num.isZero targetSize then
            invalidArg (nameof targetSize) "Target size cannot be zero for a non-empty list."
        else
            match compare' lst.Length targetSize with
            | EQ -> Ok lst
            | LT -> Error tooSmallErr
            | GT -> Error tooLargeErr

    let ensureSizeSafe (targetSize: int) (lst: 'a nlist): Result<'a nlist, string> =
        if Num.isNeg targetSize then
            Error "Target size cannot be negative."
        elif Num.isZero targetSize then
            Error "Target size cannot be zero for a non-empty list."
        else
            match compare' lst.Length targetSize with
            | EQ -> Ok lst
            | LT -> Error "The list is too small."
            | GT -> Error "The list is too large."

    let tryEnsureSize (targetSize: int) (lst: 'a nlist): 'a nlist option =
        if Num.isNeg targetSize || Num.isZero targetSize then
            None
        else
            match compare' lst.Length targetSize with
            | EQ -> Some lst
            | LT | GT -> None

    let tryGetSingle(multipleErr: 'err) (lst: 'a nlist) : Result<'a, 'err> =
        if Num.isOne lst.Length
        then Ok lst[0]
        else Error multipleErr

    /// A contains operation using StringComparison.InvariantCultureIgnoreCase.
    let contains' (text: string) (xs: string nlist) : bool =
        xs |> NonEmptyList.exists (fun x -> String.Equals(x, text, StringComparison.InvariantCultureIgnoreCase))

    /// An any-contains operation using StringComparison.InvariantCultureIgnoreCase.
    let anyContains' (text: string) : string nlist nlist -> bool =
        NonEmptyList.exists (contains' text)

    let distinctIgnoreCase (lst: string nlist) : string nlist =
        Enumerable.Distinct(lst, StringComparer.OrdinalIgnoreCase) |> NonEmptyList.ofSeq

    /// Map over the first collection of each pair in a list of tuples, preserving each pair's second collection.
    let mapFst (f : 'a -> 'b) (xs: ('a nlist * 'c) nlist) : ('b nlist * 'c) nlist =
        xs |> NonEmptyList.map (fun (as_, y) -> NonEmptyList.map f as_, y)

    /// Map over the second collection of each pair in a list of tuples, preserving each pair's first collection.
    let mapSnd (f : 'b -> 'c) (xs: ('a * 'b nlist) nlist) : ('a * 'c nlist) nlist =
        xs |> NonEmptyList.map (fun (x, ys) -> x, NonEmptyList.map f ys)

    // Fisher-Yates shuffle (O(n)).
    let shuffle (rng: Random) (items: 'a nlist) : 'a nlist =
        let arr = NonEmptyList.toArray items
        for i = arr.Length - 1 downto 1 do
            let j = rng.Next(i + 1)
            let temp = arr.[i]
            arr.[i] <- arr.[j]
            arr.[j] <- temp
        arr |> NonEmptyList.ofArray
