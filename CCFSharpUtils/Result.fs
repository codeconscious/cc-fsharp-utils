namespace CCFSharpUtils

[<RequireQualifiedAccess>]
module Result =

    /// Runs a side effect on Ok and returns the original result.
    let tee
        (f: 'ok -> unit)
        (result: Result<'ok, 'error>)
        : Result<'ok, 'error> =

        match result with
        | Ok x -> f x
        | Error _ -> ()
        result

    /// Runs a side effect on Error and returns the original result.
    let teeError
        (f: 'error -> unit)
        (result: Result<'ok, 'error>)
        : Result<'ok, 'error> =

        match result with
        | Ok _ -> ()
        | Error e -> f e
        result

    /// Runs a side effect on Ok only when the predicate holds.
    let teeIf
        (predicate: 'ok -> bool)
        (f: 'ok -> unit)
        (result: Result<'ok, 'error>)
        : Result<'ok, 'error> =

        match result with
        | Ok x when predicate x -> f x
        | _ -> ()
        result

    /// Runs a side effect on Error only when the predicate holds.
    let teeErrorIf
        (predicate: 'error -> bool)
        (f: 'error -> unit)
        (result: Result<'ok, 'error>)
        : Result<'ok, 'error> =

        match result with
        | Error e when predicate e -> f e
        | _ -> ()
        result
