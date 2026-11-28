namespace CCFSharpUtils.Operators

open CCFSharpUtils

[<AutoOpen>]
module Operators =

    /// Operator for `Result.mapError`.
    let inline (|!!)
        (result: Result<'ok, 'err1>)
        ([<InlineIfLambda>] f: 'err1 -> 'err2)
        : Result<'ok, 'err2> =

        Result.mapError f result

    /// Operator for `Result.tee`.
    let inline (|--)
        (result: Result<'ok, 'err>)
        ([<InlineIfLambda>] sideEffect: 'ok -> unit)
        : Result<'ok, 'err> =

        Result.tee sideEffect result

    /// Operator for `Result.teeError`.
    let inline (|==)
        (result: Result<'ok, 'err>)
        ([<InlineIfLambda>] sideEffect: 'err -> unit)
        : Result<'ok, 'err> =

        Result.teeError sideEffect result

    /// Operator for `Result.teeIf`. The right-hand side is `(predicate, sideEffect)`.
    /// Infix operators take only two operands, so the predicate and side effect are
    /// passed together as a tuple on the right-hand side.
    let inline (|--?)
        (result: Result<'ok, 'err>)
        ((predicate: 'ok -> bool),
         (sideEffect: 'ok -> unit))
        : Result<'ok, 'err> =

        Result.teeIf predicate sideEffect result

    /// Operator for `Result.teeErrorIf`. The right-hand side is `(predicate, sideEffect)`.
    /// Infix operators take only two operands, so the predicate and side effect are
    /// passed together as a tuple on the right-hand side.
    let inline (|==?)
        (result: Result<'ok, 'err>)
        ((predicate: 'err -> bool),
         (sideEffect: 'err -> unit))
        : Result<'ok, 'err> =

        Result.teeErrorIf predicate sideEffect result
