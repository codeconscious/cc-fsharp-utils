namespace CCFSharpUtils

open FSharpPlus.Data

/// Functions pertaining to applicative validations in F#+.
[<RequireQualifiedAccess>]
module Validation =

    /// Converts an F#+ Validation to a Result.
    let toResult
        (customError: (string seq -> 'b))
        (v: Validation<string NonEmptyList, 'a>)
        : Result<'a, 'b> =

        match v with
        | Success x ->
            Ok x
        | Failure errors ->
            errors
            |> NonEmptyList.toList
            |> customError
            |> Error

    /// Converts an F#+ Validation to an Option. Due to the nature of Options,
    /// error messages are dropped.
    let toOption : Validation<'a,'b> -> 'b option =
        function
        | Success x -> Some x
        | Failure _ -> None
