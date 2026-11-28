namespace CCFSharpUtils

open FSharpPlus.Data

/// Functions pertaining to applicative validations.
[<RequireQualifiedAccess>]
module Validation =

    /// Converts a Validation to a Result.
    let validationToResult
        (customError: (string seq -> 'b))
        (v: Validation<string NonEmptyList, 'a>)
        : Result<'a, 'b> =

        match v with
        | Success x ->
            Ok x
        | Failure errs ->
            errs
            |> NonEmptyList.toList
            |> customError
            |> Error
