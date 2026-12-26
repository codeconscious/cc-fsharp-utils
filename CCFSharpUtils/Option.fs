namespace CCFSharpUtils

open FSharpPlus

[<RequireQualifiedAccess>]
module Option =

    /// Shorthand for Option.map with Option.defaultValue.
    let mapElse (mapping: 'a -> 'b) (defValue: 'b) (opt: 'a option) : 'b =
        opt
        |> Option.map mapping
        |> Option.defaultValue defValue

    /// Returns the value from a `GetTryValue`-style result if the success flag is true;
    /// otherwise returns `defVal`.
    /// The first element of the tuple is the success flag, and the second is the
    /// out-parameter value, which may be meaningless when the flag is false.
    /// `defVal` is evaluated eagerly, so pass a cheap value or precompute it.
    let tryValueOr (defVal: 'a) (x: bool * 'a) =
        x
        |> Option.ofPair
        |> Option.defaultValue defVal

    /// Gives an int wrapped in Some if it is less than zero. Otherwise, None.
    let inline isNeg n : int option =
        if Num.isNeg n then Some n else None

    /// Gives an int wrapped in Some if it is greater than zero. Otherwise, None.
    let inline isPos n : int option =
        if Num.isPos n then Some n else None
