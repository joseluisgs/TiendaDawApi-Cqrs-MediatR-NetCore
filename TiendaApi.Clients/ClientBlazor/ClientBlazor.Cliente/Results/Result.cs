namespace ClientBlazor.Cliente.Results;

/// <summary>
///     Resultado de una operación: un valor <typeparamref name="T"/> o un error
///     <typeparamref name="E"/>, nunca ambos. Union type nativo de C# 15
///     (UD02 §7.5), sin librerías externas.
///     🎓 Espejo exacto de <c>TiendaApi.Api.Results.Result</c>: el cliente WASM
///     no puede referenciar el proyecto servidor, así que cada lado declara su
///     propio union — igual que ya ocurre con <c>DomainError</c>
///     (<c>ClientBlazor.Cliente.Domain.Errors</c>).
///     🎓 <b>Creación</b>: conversión implícita desde cada caso —
///     <c>return datos;</c> o <c>return NetworkErrors.X;</c>.
///     🎓 <b>Consumo</b>: <c>switch</c> expresión con un brazo por tipo; la
///     exhaustividad la comprueba el compilador (CS8509).
/// </summary>
public union Result<T, E>(T, E);
